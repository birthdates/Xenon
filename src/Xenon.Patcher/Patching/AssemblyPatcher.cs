using System.Security.Cryptography;
using System.Text;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Xenon.Patcher.Manifest;

namespace Xenon.Patcher.Patching;

public sealed class PatchResult
{
    public int VisibilityApplied { get; set; }
    public int HooksApplied { get; set; }
    public List<ChangedFunctionEntry> ChangedFunctions { get; } = new();
    public List<string> Warnings { get; } = new();
}

public static class AssemblyPatcher
{
    private const string EntryPointTypeName = "Xenon.Runtime.Bootstrap.EntryPoint";

    public static PatchResult Apply(PatchManifest manifest)
    {
        var result = new PatchResult();

        var targetDir = Path.GetDirectoryName(manifest.TargetAssembly);
        var resolver = new DefaultAssemblyResolver();
        if (!string.IsNullOrEmpty(targetDir))
            resolver.AddSearchDirectory(targetDir);

        var readerParams = new ReaderParameters
        {
            AssemblyResolver = resolver,
            InMemory = true
        };

        using var targetAsm = AssemblyDefinition.ReadAssembly(manifest.TargetAssembly, readerParams);
        using var runtimeAsm = AssemblyDefinition.ReadAssembly(manifest.RuntimeAssembly, readerParams);

        var entryPointType = runtimeAsm.MainModule.GetType(EntryPointTypeName)
                             ?? throw new InvalidOperationException($"Could not find {EntryPointTypeName} in {manifest.RuntimeAssembly}");
        var hasHookDef = entryPointType.Methods.FirstOrDefault(m => m.Name == "HasHook" && m.IsStatic);
        var hasHookRef = hasHookDef is not null ? targetAsm.MainModule.ImportReference(hasHookDef) : null;

        // 1. Apply visibility patches
        foreach (var vp in manifest.VisibilityPatches)
        {
            var type = FindType(targetAsm.MainModule, vp.TypeName);

            if (type is null)
            {
                result.Warnings.Add($"Visibility target type not found: {vp.TypeName}");
                continue;
            }

            switch (vp.MemberKind.ToLowerInvariant())
            {
                case "type":
                    var makePublic = string.Equals(vp.Accessibility, "Public", StringComparison.OrdinalIgnoreCase);
                    if (type.IsNested)
                        type.IsNestedPublic = makePublic;
                    else
                        type.IsPublic = makePublic;
                    result.VisibilityApplied++;
                    break;

                case "method":
                    var methods = type.Methods.Where(m => m.Name == vp.MemberName).ToArray();
                    if (methods.Length == 0)
                    {
                        result.Warnings.Add($"Method not found: {vp.TypeName}.{vp.MemberName}");
                        continue;
                    }
                    foreach (var m in methods)
                    {
                        SetMethodVisibility(m, vp.Accessibility);
                        result.VisibilityApplied++;
                    }
                    break;

                case "property":
                    var prop = type.Properties.FirstOrDefault(p => p.Name == vp.MemberName);
                    if (prop is null)
                    {
                        result.Warnings.Add($"Property not found: {vp.TypeName}.{vp.MemberName}");
                        continue;
                    }
                    if (prop.GetMethod is not null)
                    {
                        SetMethodVisibility(prop.GetMethod, vp.Accessibility);
                        result.VisibilityApplied++;
                    }
                    if (prop.SetMethod is not null)
                    {
                        SetMethodVisibility(prop.SetMethod, vp.Accessibility);
                        result.VisibilityApplied++;
                    }
                    break;

                case "field":
                    var field = type.Fields.FirstOrDefault(f => f.Name == vp.MemberName);
                    if (field is null)
                    {
                        result.Warnings.Add($"Field not found: {vp.TypeName}.{vp.MemberName}");
                        continue;
                    }
                    SetFieldVisibility(field, vp.Accessibility);
                    result.VisibilityApplied++;
                    break;

                default:
                    result.Warnings.Add($"Unknown member kind '{vp.MemberKind}' for {vp.TypeName}.{vp.MemberName}");
                    break;
            }
        }

        // 2. Apply hook patches (resolve all anchors against original IL per method before inserting,
        //    so earlier hooks never shift InjectionIndex for later hooks in the same method)
        var resolvedHooksByMethod = new Dictionary<MethodDefinition, List<(HookPatch Hook, Instruction Anchor, MethodReference ImportedRef)>>();

        foreach (var hp in manifest.HookPatches)
        {
            var type = FindType(targetAsm.MainModule, hp.TypeName);

            if (type is null)
            {
                result.Warnings.Add($"Hook target type not found: {hp.TypeName}");
                continue;
            }

            var method = type.Methods.FirstOrDefault(m =>
                m.Name == hp.MethodName &&
                m.HasBody &&
                (hp.Parameters is null || m.Parameters.Count == hp.Parameters.Length));
            if (method is null)
            {
                result.Warnings.Add($"Hook target method not found (or has no body): {hp.TypeName}.{hp.MethodName}");
                continue;
            }

            var instructions = method.Body.Instructions;
            if (instructions.Count == 0)
                continue;

            var resolvedIndex = hp.InjectionIndex;

            if (hp.ContextPattern is { Length: > 0 } && TryRelocateByPattern(instructions, hp.ContextPattern, out var patternIndex))
            {
                if (resolvedIndex is int origIdx && origIdx != patternIndex)
                {
                    result.Warnings.Add(
                        $"[AUTO-RELOCATED] '{hp.HookName}' ({hp.TypeName}.{hp.MethodName}): relocated InjectionIndex {origIdx} -> {patternIndex} via pattern match.");
                }
                resolvedIndex = patternIndex;
            }
            else if (hp.ContextPattern is { Length: > 0 })
            {
                result.Warnings.Add(
                    $"Pattern mismatch for '{hp.HookName}' ({hp.TypeName}.{hp.MethodName}): falling back to InjectionIndex {hp.InjectionIndex?.ToString() ?? hp.InjectionPoint}.");
            }

            var runtimeMethodDef = entryPointType.Methods.FirstOrDefault(m => m.Name == hp.RuntimeMethod && m.IsStatic);
            if (runtimeMethodDef is null)
            {
                result.Warnings.Add($"Runtime EntryPoint method not found: {hp.RuntimeMethod}");
                continue;
            }

            var importedRef = targetAsm.MainModule.ImportReference(runtimeMethodDef);
            Instruction anchor;
            if (resolvedIndex is int idx && idx >= 0)
            {
                var clamped = Math.Min(idx, instructions.Count - 1);
                anchor = instructions[clamped];
            }
            else if (string.Equals(hp.InjectionPoint, "Postfix", StringComparison.OrdinalIgnoreCase))
            {
                anchor = instructions.LastOrDefault(i => i.OpCode == OpCodes.Ret) ?? instructions.Last();
            }
            else
            {
                anchor = instructions.First();
            }

            if (!resolvedHooksByMethod.TryGetValue(method, out var list))
            {
                list = new List<(HookPatch, Instruction, MethodReference)>();
                resolvedHooksByMethod[method] = list;
            }
            list.Add((hp, anchor, importedRef));
        }

        // Verify method hashes against original IL before any hook instructions are inserted
        if (manifest.MethodHashes.Count > 0)
        {
            foreach (var (method, entries) in resolvedHooksByMethod)
            {
                var firstHook = entries[0].Hook;
                var key = GetMethodKey(firstHook);
                if (!manifest.MethodHashes.TryGetValue(key, out var oldHash))
                    continue;

                var currentHash = ComputeMsilHash(method);
                if (!string.Equals(oldHash, currentHash, StringComparison.Ordinal))
                {
                    var hookNames = entries.Select(e => e.Hook.HookName).Distinct(StringComparer.Ordinal).ToArray();
                    result.ChangedFunctions.Add(new ChangedFunctionEntry
                    {
                        Signature = key,
                        TypeName = firstHook.TypeName,
                        MethodName = firstHook.MethodName,
                        Hooks = hookNames,
                        OldHash = oldHash,
                        NewHash = currentHash
                    });
                    result.Warnings.Add(
                        $"[HASH-CHANGED] '{key}' was updated since baseline hash (hooks: {string.Join(", ", hookNames)}).");
                }
            }
        }

        foreach (var (method, entries) in resolvedHooksByMethod)
        {
            var il = method.Body.GetILProcessor();
            foreach (var (hp, anchor, importedRef) in entries)
            {
                if (hp.RuntimeMethod == "CallHook")
                {
                    EmitHookCall(targetAsm.MainModule, method, il, anchor, importedRef, hasHookRef, hp);
                }
                else
                {
                    il.InsertBefore(anchor, il.Create(OpCodes.Call, importedRef));
                }
                result.HooksApplied++;
            }

            // Re-optimize short branches (br.s/leave.s) so added IL never overflows 1-byte offsets
            foreach (var instr in method.Body.Instructions)
            {
                if (instr.OpCode == OpCodes.Br_S) instr.OpCode = OpCodes.Br;
                else if (instr.OpCode == OpCodes.Brfalse_S) instr.OpCode = OpCodes.Brfalse;
                else if (instr.OpCode == OpCodes.Brtrue_S) instr.OpCode = OpCodes.Brtrue;
                else if (instr.OpCode == OpCodes.Beq_S) instr.OpCode = OpCodes.Beq;
                else if (instr.OpCode == OpCodes.Bne_Un_S) instr.OpCode = OpCodes.Bne_Un;
                else if (instr.OpCode == OpCodes.Blt_S) instr.OpCode = OpCodes.Blt;
                else if (instr.OpCode == OpCodes.Bgt_S) instr.OpCode = OpCodes.Bgt;
                else if (instr.OpCode == OpCodes.Ble_S) instr.OpCode = OpCodes.Ble;
                else if (instr.OpCode == OpCodes.Bge_S) instr.OpCode = OpCodes.Bge;
                else if (instr.OpCode == OpCodes.Leave_S) instr.OpCode = OpCodes.Leave;
            }
        }

        var backupPath = $"{manifest.TargetAssembly}.bak";
        if (File.Exists(manifest.TargetAssembly) && !File.Exists(backupPath))
        {
            File.Copy(manifest.TargetAssembly, backupPath, overwrite: false);
        }

        var outputDir = Path.GetDirectoryName(manifest.OutputAssembly);
        if (!string.IsNullOrEmpty(outputDir))
            Directory.CreateDirectory(outputDir);

        targetAsm.Write(manifest.OutputAssembly);
        return result;
    }

    public static bool RestoreBackup(string targetAssemblyPath)
    {
        var backupPath = $"{targetAssemblyPath}.bak";
        if (!File.Exists(backupPath))
            return false;

        File.Copy(backupPath, targetAssemblyPath, overwrite: true);
        return true;
    }

    public static HookPatch AddHookWithHash(string manifestPath, HookPatch hook)
    {
        var manifest = PatchManifest.Load(manifestPath);
        var targetDir = Path.GetDirectoryName(manifest.TargetAssembly);
        var resolver = new DefaultAssemblyResolver();
        if (!string.IsNullOrEmpty(targetDir))
            resolver.AddSearchDirectory(targetDir);

        using var targetAsm = AssemblyDefinition.ReadAssembly(manifest.TargetAssembly, new ReaderParameters
        {
            AssemblyResolver = resolver,
            InMemory = true
        });

        var type = FindType(targetAsm.MainModule, hook.TypeName)
                   ?? throw new InvalidOperationException($"Type not found: {hook.TypeName}");

        var method = type.Methods.FirstOrDefault(m =>
                         m.Name == hook.MethodName &&
                         m.HasBody &&
                         (hook.Parameters is null || m.Parameters.Count == hook.Parameters.Length))
                     ?? throw new InvalidOperationException($"Method not found: {hook.TypeName}.{hook.MethodName}");

        if (hook.InjectionIndex is int idx && idx >= 0 && idx < method.Body.Instructions.Count)
        {
            hook.ContextPattern = CaptureContextPattern(method.Body.Instructions, idx);
        }
        else if (string.Equals(hook.InjectionPoint, "Postfix", StringComparison.OrdinalIgnoreCase))
        {
            var retIdx = method.Body.Instructions.Count - 1;
            if (retIdx >= 0)
                hook.ContextPattern = CaptureContextPattern(method.Body.Instructions, retIdx);
        }
        else if (method.Body.Instructions.Count > 0)
        {
            hook.ContextPattern = CaptureContextPattern(method.Body.Instructions, 0);
        }
        manifest.HookPatches.Add(hook);
        manifest.Save(manifestPath);
        return hook;
    }

    public static (int Populated, int Missing) PopulatePatterns(string manifestPath, string? targetAssemblyOverride = null)
    {
        var manifest = PatchManifest.Load(manifestPath);
        var targetPath = targetAssemblyOverride ?? manifest.TargetAssembly;
        var targetDir = Path.GetDirectoryName(targetPath);
        var resolver = new DefaultAssemblyResolver();
        if (!string.IsNullOrEmpty(targetDir))
            resolver.AddSearchDirectory(targetDir);

        using var targetAsm = AssemblyDefinition.ReadAssembly(targetPath, new ReaderParameters
        {
            AssemblyResolver = resolver,
            InMemory = true
        });

        var populated = 0;
        var missing = 0;

        foreach (var hp in manifest.HookPatches)
        {
            var type = FindType(targetAsm.MainModule, hp.TypeName);
            var method = type?.Methods.FirstOrDefault(m =>
                m.Name == hp.MethodName &&
                m.HasBody &&
                (hp.Parameters is null || m.Parameters.Count == hp.Parameters.Length));

            if (method is null || method.Body.Instructions.Count == 0)
            {
                missing++;
                continue;
            }

            var instructions = method.Body.Instructions;
            var anchorIdx = hp.InjectionIndex is int i && i >= 0
                ? Math.Min(i, instructions.Count - 1)
                : string.Equals(hp.InjectionPoint, "Postfix", StringComparison.OrdinalIgnoreCase)
                    ? Math.Max(0, instructions.Count - 1)
                    : 0;

            hp.ContextPattern = CaptureContextPattern(instructions, anchorIdx);
            populated++;
        }

        manifest.Save(manifestPath);
        return (populated, missing);
    }

    public static string[] CaptureContextPattern(Mono.Collections.Generic.Collection<Instruction> instructions, int startIndex, int length = 5)
    {
        var count = Math.Min(length, instructions.Count - startIndex);
        var pattern = new string[count];
        for (var i = 0; i < count; i++)
        {
            pattern[i] = instructions[startIndex + i].OpCode.Code.ToString();
        }
        return pattern;
    }

    public static bool TryRelocateByPattern(Mono.Collections.Generic.Collection<Instruction> instructions, string[] pattern, out int index)
    {
        index = -1;
        // Require at least 3 opcodes so generic 1-opcode patterns like ["Ret"] never match an early return
        if (pattern.Length < 3 || instructions.Count < pattern.Length)
            return false;

        for (var i = 0; i <= instructions.Count - pattern.Length; i++)
        {
            var matched = true;
            for (var j = 0; j < pattern.Length; j++)
            {
                if (!string.Equals(instructions[i + j].OpCode.Code.ToString(), pattern[j], StringComparison.Ordinal))
                {
                    matched = false;
                    break;
                }
            }

            if (matched)
            {
                index = i;
                return true;
            }
        }

        return false;
    }

    public static string GetMethodKey(HookPatch hp)
    {
        var paramsStr = hp.Parameters is { Length: > 0 } ? string.Join(",", hp.Parameters) : string.Empty;
        return $"{hp.TypeName}.{hp.MethodName}({paramsStr})";
    }

    public static (int Populated, int Missing) PopulateMethodHashes(string manifestPath, string? targetAssemblyOverride = null)
    {
        var manifest = PatchManifest.Load(manifestPath);
        var targetPath = targetAssemblyOverride ?? manifest.TargetAssembly;
        var targetDir = Path.GetDirectoryName(targetPath);
        var resolver = new DefaultAssemblyResolver();
        if (!string.IsNullOrEmpty(targetDir))
            resolver.AddSearchDirectory(targetDir);

        using var targetAsm = AssemblyDefinition.ReadAssembly(targetPath, new ReaderParameters
        {
            AssemblyResolver = resolver,
            InMemory = true
        });

        var hashes = new Dictionary<string, string>(StringComparer.Ordinal);
        var missing = 0;

        foreach (var hp in manifest.HookPatches)
        {
            var key = GetMethodKey(hp);
            if (hashes.ContainsKey(key))
                continue;

            var type = FindType(targetAsm.MainModule, hp.TypeName);
            var method = type?.Methods.FirstOrDefault(m =>
                m.Name == hp.MethodName &&
                m.HasBody &&
                (hp.Parameters is null || m.Parameters.Count == hp.Parameters.Length));

            if (method is null || method.Body.Instructions.Count == 0)
            {
                missing++;
                continue;
            }

            hashes[key] = ComputeMsilHash(method);
        }

        manifest.MethodHashes = hashes;
        manifest.Save(manifestPath);
        return (hashes.Count, missing);
    }

    public static string ComputeMsilHash(MethodDefinition method)
    {
        var sb = new StringBuilder();
        foreach (var instr in method.Body.Instructions)
        {
            sb.Append(instr.OpCode.Code);
            if (instr.Operand is not null)
            {
                sb.Append(':');
                sb.Append(instr.Operand);
            }
            sb.Append('\n');
        }
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(sb.ToString()));
        return Convert.ToBase64String(bytes);
    }

    private static void EmitHookCall(
        ModuleDefinition module,
        MethodDefinition method,
        ILProcessor il,
        Instruction anchor,
        MethodReference callHookRef,
        MethodReference? hasHookRef,
        HookPatch hp)
    {
        var argSpecs = ResolveArgumentSpecs(method, hp);

        if (hasHookRef is not null)
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldstr, hp.HookName));
            il.InsertBefore(anchor, il.Create(OpCodes.Call, hasHookRef));
            il.InsertBefore(anchor, il.Create(OpCodes.Brfalse, anchor));
        }

        il.InsertBefore(anchor, il.Create(OpCodes.Ldstr, hp.HookName));
        il.InsertBefore(anchor, il.Create(OpCodes.Ldc_I4, argSpecs.Count));
        il.InsertBefore(anchor, il.Create(OpCodes.Newarr, module.TypeSystem.Object));

        for (var i = 0; i < argSpecs.Count; i++)
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Dup));
            il.InsertBefore(anchor, il.Create(OpCodes.Ldc_I4, i));
            EmitLoadArgument(module, method, il, anchor, argSpecs[i]);
            il.InsertBefore(anchor, il.Create(OpCodes.Stelem_Ref));
        }

        il.InsertBefore(anchor, il.Create(OpCodes.Call, callHookRef));

        if (hp.ReturnBehavior == 0)
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Pop));
            return;
        }

        method.Body.InitLocals = true;
        var retLocal = new VariableDefinition(module.TypeSystem.Object);
        method.Body.Variables.Add(retLocal);

        il.InsertBefore(anchor, il.Create(OpCodes.Stloc, retLocal));
        il.InsertBefore(anchor, il.Create(OpCodes.Ldloc, retLocal));
        il.InsertBefore(anchor, il.Create(OpCodes.Brfalse, anchor));

        if (method.ReturnType.MetadataType != MetadataType.Void)
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldloc, retLocal));
            if (method.ReturnType.IsValueType)
                il.InsertBefore(anchor, il.Create(OpCodes.Unbox_Any, method.ReturnType));
            else if (method.ReturnType.FullName != "System.Object")
                il.InsertBefore(anchor, il.Create(OpCodes.Castclass, method.ReturnType));
        }

        if (IsInsideExceptionHandler(method, anchor))
        {
            if (method.ReturnType.MetadataType == MetadataType.Void)
            {
                var lastRet = method.Body.Instructions.LastOrDefault(i => i.OpCode == OpCodes.Ret);
                if (lastRet is null || IsInsideExceptionHandler(method, lastRet))
                {
                    lastRet = il.Create(OpCodes.Ret);
                    il.Append(lastRet);
                }
                il.InsertBefore(anchor, il.Create(OpCodes.Leave, lastRet));
            }
            else
            {
                var exitVal = new VariableDefinition(method.ReturnType);
                method.Body.Variables.Add(exitVal);
                il.InsertBefore(anchor, il.Create(OpCodes.Stloc, exitVal));

                var epilogueLoad = il.Create(OpCodes.Ldloc, exitVal);
                var epilogueRet = il.Create(OpCodes.Ret);
                il.Append(epilogueLoad);
                il.Append(epilogueRet);
                il.InsertBefore(anchor, il.Create(OpCodes.Leave, epilogueLoad));
            }
        }
        else
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ret));
        }
    }

    private static bool IsInsideExceptionHandler(MethodDefinition method, Instruction target)
    {
        if (!method.Body.HasExceptionHandlers)
            return false;

        var instrs = method.Body.Instructions;
        var targetIdx = instrs.IndexOf(target);
        if (targetIdx < 0)
            return false;

        foreach (var eh in method.Body.ExceptionHandlers)
        {
            var tryStart = eh.TryStart is not null ? instrs.IndexOf(eh.TryStart) : -1;
            var tryEnd = eh.TryEnd is not null ? instrs.IndexOf(eh.TryEnd) : instrs.Count;
            if (tryStart >= 0 && targetIdx >= tryStart && targetIdx < tryEnd)
                return true;

            var hStart = eh.HandlerStart is not null ? instrs.IndexOf(eh.HandlerStart) : -1;
            var hEnd = eh.HandlerEnd is not null ? instrs.IndexOf(eh.HandlerEnd) : instrs.Count;
            if (hStart >= 0 && targetIdx >= hStart && targetIdx < hEnd)
                return true;
        }

        return false;
    }

    private static List<string> ResolveArgumentSpecs(MethodDefinition method, HookPatch hp)
    {
        var list = new List<string>();
        switch (hp.ArgumentBehavior)
        {
            case 1:
                if (!method.IsStatic) list.Add("this");
                break;
            case 2:
                for (var i = 0; i < method.Parameters.Count; i++) list.Add($"a{i}");
                break;
            case 3:
                if (!method.IsStatic) list.Add("this");
                for (var i = 0; i < method.Parameters.Count; i++) list.Add($"a{i}");
                break;
            case 4 when !string.IsNullOrWhiteSpace(hp.ArgumentString):
                foreach (var raw in hp.ArgumentString.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
                {
                    var expr = raw.Trim();
                    var arrowIdx = expr.IndexOf("=>", StringComparison.Ordinal);
                    if (arrowIdx >= 0)
                        expr = expr[..arrowIdx].Trim();

                    if (expr == "this"
                        || expr.StartsWith("this.", StringComparison.Ordinal)
                        || IsIndexedRoot(expr, 'a')
                        || IsIndexedRoot(expr, 'l')
                        || string.Equals(expr, "true", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(expr, "false", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(expr, "null", StringComparison.OrdinalIgnoreCase))
                    {
                        list.Add(expr);
                    }
                }
                break;
        }
        return list;
    }

    private static bool IsIndexedRoot(string expr, char prefix)
    {
        var dotIdx = expr.IndexOf('.');
        var root = dotIdx >= 0 ? expr.AsSpan(0, dotIdx) : expr.AsSpan();
        return root.Length > 1 && root[0] == prefix && int.TryParse(root[1..], out _);
    }

    private static void EmitLoadArgument(
        ModuleDefinition module,
        MethodDefinition method,
        ILProcessor il,
        Instruction anchor,
        string spec)
    {
        if (string.Equals(spec, "null", StringComparison.OrdinalIgnoreCase))
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
            return;
        }

        if (string.Equals(spec, "true", StringComparison.OrdinalIgnoreCase))
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldc_I4_1));
            il.InsertBefore(anchor, il.Create(OpCodes.Box, module.TypeSystem.Boolean));
            return;
        }

        if (string.Equals(spec, "false", StringComparison.OrdinalIgnoreCase))
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldc_I4_0));
            il.InsertBefore(anchor, il.Create(OpCodes.Box, module.TypeSystem.Boolean));
            return;
        }

        var parts = spec.Split('.');
        var root = parts[0];
        var hasMembers = parts.Length > 1;

        var pending = new List<Instruction>();
        TypeReference currentType;
        var currentIsAddress = false;

        if (root == "this")
        {
            if (method.IsStatic)
            {
                il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
                return;
            }
            pending.Add(il.Create(OpCodes.Ldarg_0));
            currentType = method.DeclaringType;
            currentIsAddress = currentType.IsValueType;
        }
        else if (root.StartsWith('a') && int.TryParse(root.AsSpan(1), out var pIdx) && pIdx >= 0 && pIdx < method.Parameters.Count)
        {
            var ilArgIndex = method.IsStatic ? pIdx : pIdx + 1;
            var pType = method.Parameters[pIdx].ParameterType;
            if (pType is ByReferenceType byRef)
            {
                pending.Add(il.Create(OpCodes.Ldarg, ilArgIndex));
                currentType = byRef.ElementType;
                currentIsAddress = true;
            }
            else if (hasMembers && pType.IsValueType)
            {
                pending.Add(il.Create(OpCodes.Ldarga, ilArgIndex));
                currentType = pType;
                currentIsAddress = true;
            }
            else
            {
                pending.Add(il.Create(OpCodes.Ldarg, ilArgIndex));
                currentType = pType;
                currentIsAddress = false;
            }
        }
        else if (root.StartsWith('l') && int.TryParse(root.AsSpan(1), out var lIdx) && lIdx >= 0 && lIdx < method.Body.Variables.Count)
        {
            var v = method.Body.Variables[lIdx];
            if (hasMembers && v.VariableType.IsValueType)
            {
                pending.Add(il.Create(OpCodes.Ldloca, v));
                currentType = v.VariableType;
                currentIsAddress = true;
            }
            else
            {
                pending.Add(il.Create(OpCodes.Ldloc, v));
                currentType = v.VariableType;
                currentIsAddress = false;
            }
        }
        else
        {
            il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
            return;
        }

        // Resolve and emit each dotted member segment before mutating the method body
        for (var i = 1; i < parts.Length; i++)
        {
            var segment = parts[i].Trim();
            var isLast = i == parts.Length - 1;
            var isMethodCall = segment.EndsWith("()", StringComparison.Ordinal);
            var memberName = isMethodCall ? segment[..^2] : segment;

            var typeDef = SafeResolve(currentType);
            if (typeDef is null)
            {
                il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
                return;
            }

            if (isMethodCall)
            {
                var targetMethod = FindMethodInHierarchy(typeDef, memberName, 0);
                if (targetMethod is null)
                {
                    il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
                    return;
                }

                var methodRef = module.ImportReference(targetMethod);
                if (targetMethod.IsStatic)
                {
                    pending.Clear();
                    pending.Add(il.Create(OpCodes.Call, methodRef));
                }
                else if (currentType.IsValueType && targetMethod.IsVirtual)
                {
                    if (!currentIsAddress)
                    {
                        il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
                        return;
                    }
                    pending.Add(il.Create(OpCodes.Constrained, module.ImportReference(currentType)));
                    pending.Add(il.Create(OpCodes.Callvirt, methodRef));
                }
                else
                {
                    pending.Add(il.Create(targetMethod.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, methodRef));
                }

                currentType = targetMethod.ReturnType;
                currentIsAddress = false;
                continue;
            }

            var fieldDef = FindFieldInHierarchy(typeDef, memberName);
            if (fieldDef is not null)
            {
                var fieldRef = module.ImportReference(fieldDef);
                var needAddr = !isLast && fieldDef.FieldType.IsValueType;
                if (fieldDef.IsStatic)
                {
                    pending.Clear();
                    pending.Add(il.Create(needAddr ? OpCodes.Ldsflda : OpCodes.Ldsfld, fieldRef));
                }
                else
                {
                    pending.Add(il.Create(needAddr ? OpCodes.Ldflda : OpCodes.Ldfld, fieldRef));
                }

                currentType = fieldDef.FieldType;
                currentIsAddress = needAddr;
                continue;
            }

            var propDef = FindPropertyInHierarchy(typeDef, memberName);
            if (propDef?.GetMethod is not null)
            {
                var getter = propDef.GetMethod;
                var getterRef = module.ImportReference(getter);
                if (getter.IsStatic)
                {
                    pending.Clear();
                    pending.Add(il.Create(OpCodes.Call, getterRef));
                }
                else if (currentType.IsValueType && getter.IsVirtual)
                {
                    if (!currentIsAddress)
                    {
                        il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
                        return;
                    }
                    pending.Add(il.Create(OpCodes.Constrained, module.ImportReference(currentType)));
                    pending.Add(il.Create(OpCodes.Callvirt, getterRef));
                }
                else
                {
                    pending.Add(il.Create(getter.IsVirtual ? OpCodes.Callvirt : OpCodes.Call, getterRef));
                }

                currentType = propDef.PropertyType;
                currentIsAddress = false;
                continue;
            }

            il.InsertBefore(anchor, il.Create(OpCodes.Ldnull));
            return;
        }

        if (currentIsAddress)
        {
            pending.Add(il.Create(OpCodes.Ldobj, module.ImportReference(currentType)));
        }

        if (currentType.IsValueType)
        {
            pending.Add(il.Create(OpCodes.Box, module.ImportReference(currentType)));
        }

        foreach (var instr in pending)
        {
            il.InsertBefore(anchor, instr);
        }
    }

    private static TypeDefinition? SafeResolve(TypeReference typeRef)
    {
        try
        {
            return typeRef.Resolve();
        }
        catch
        {
            return null;
        }
    }

    private static FieldDefinition? FindFieldInHierarchy(TypeDefinition type, string name)
    {
        for (var current = type; current is not null; current = current.BaseType is null ? null : SafeResolve(current.BaseType))
        {
            var field = current.Fields.FirstOrDefault(f => f.Name == name);
            if (field is not null)
                return field;
        }
        return null;
    }

    private static PropertyDefinition? FindPropertyInHierarchy(TypeDefinition type, string name)
    {
        for (var current = type; current is not null; current = current.BaseType is null ? null : SafeResolve(current.BaseType))
        {
            var prop = current.Properties.FirstOrDefault(p => p.Name == name && p.GetMethod is not null);
            if (prop is not null)
                return prop;
        }
        return null;
    }

    private static MethodDefinition? FindMethodInHierarchy(TypeDefinition type, string name, int paramCount)
    {
        for (var current = type; current is not null; current = current.BaseType is null ? null : SafeResolve(current.BaseType))
        {
            var method = current.Methods.FirstOrDefault(m => m.Name == name && m.Parameters.Count == paramCount && m.ReturnType.MetadataType != MetadataType.Void);
            if (method is not null)
                return method;
        }
        return null;
    }

    private static TypeDefinition? FindType(ModuleDefinition module, string typeName)
    {
        var direct = module.Types.FirstOrDefault(t => t.FullName == typeName || t.Name == typeName);
        if (direct is not null) return direct;

        // Handle nested types like "BuildingProximity/ProximityInfo"
        if (typeName.Contains('/'))
        {
            var parts = typeName.Split('/');
            var current = module.Types.FirstOrDefault(t => t.FullName == parts[0] || t.Name == parts[0]);
            for (var i = 1; i < parts.Length && current is not null; i++)
            {
                current = current.NestedTypes.FirstOrDefault(nt => nt.Name == parts[i]);
            }
            return current;
        }

        return null;
    }

    private static void SetMethodVisibility(MethodDefinition m, string accessibility)
    {
        m.IsPublic = false;
        m.IsPrivate = false;
        m.IsFamily = false;
        m.IsAssembly = false;

        switch (accessibility.ToLowerInvariant())
        {
            case "public": m.IsPublic = true; break;
            case "private": m.IsPrivate = true; break;
            case "protected": m.IsFamily = true; break;
            case "internal": m.IsAssembly = true; break;
            default: m.IsPublic = true; break;
        }
    }

    private static void SetFieldVisibility(FieldDefinition f, string accessibility)
    {
        f.IsPublic = false;
        f.IsPrivate = false;
        f.IsFamily = false;
        f.IsAssembly = false;

        switch (accessibility.ToLowerInvariant())
        {
            case "public": f.IsPublic = true; break;
            case "private": f.IsPrivate = true; break;
            case "protected": f.IsFamily = true; break;
            case "internal": f.IsAssembly = true; break;
            default: f.IsPublic = true; break;
        }
    }
}
