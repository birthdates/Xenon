using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Text.Json;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler.TypeSystem;
using Mono.Cecil;

namespace Xenon.Patcher.Inspection;

public sealed record MemberSummary(string Name, string Kind, string Visibility, string Signature);
public sealed record TypeSummary(string FullName, string Visibility, IReadOnlyList<MemberSummary> Members);

public static class AssemblyInspector
{
    public static string InspectJson(string assemblyPath, string? search = null, int maxTypes = 100)
    {
        var readerParams = new ReaderParameters { InMemory = true };
        using var assembly = AssemblyDefinition.ReadAssembly(assemblyPath, readerParams);

        var types = assembly.MainModule.Types
            .Where(t => !t.Name.StartsWith("<", StringComparison.Ordinal))
            .Where(t => string.IsNullOrWhiteSpace(search) ||
                        t.FullName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        t.Methods.Any(m => m.Name.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                        t.Fields.Any(f => f.Name.Contains(search, StringComparison.OrdinalIgnoreCase)))
            .Take(maxTypes)
            .Select(t => new TypeSummary(
                t.FullName,
                t.IsPublic ? "public" : "internal",
                t.Methods.Select(m => new MemberSummary(
                    m.Name,
                    "Method",
                    GetMethodVisibility(m),
                    m.FullName))
                .Concat(t.Fields.Select(f => new MemberSummary(
                    f.Name,
                    "Field",
                    GetFieldVisibility(f),
                    $"{f.FieldType.Name} {f.Name}")))
                .ToArray()))
            .ToArray();

        return JsonSerializer.Serialize(types, new JsonSerializerOptions { WriteIndented = true });
    }

    private static string GetMethodVisibility(MethodDefinition m) =>
        m.IsPublic ? "public" :
        m.IsPrivate ? "private" :
        m.IsFamily ? "protected" :
        m.IsAssembly ? "internal" : "other";

    private static string GetFieldVisibility(FieldDefinition f) =>
        f.IsPublic ? "public" :
        f.IsPrivate ? "private" :
        f.IsFamily ? "protected" :
        f.IsAssembly ? "internal" : "other";

    public static string DecompileMethodJson(string assemblyPath, string typeName, string methodName)
    {
        // 1. C# Decompilation via ICSharpCode.Decompiler
        var settings = new DecompilerSettings(LanguageVersion.Latest)
        {
            ThrowOnAssemblyResolveErrors = false
        };
        var decompiler = new CSharpDecompiler(assemblyPath, settings);
        var fullType = new FullTypeName(typeName.Replace('/', '+'));
        var typeDef = decompiler.TypeSystem.FindType(fullType).GetDefinition();

        var csharpCode = "// Type or method not found for C# decompilation.";
        if (typeDef is not null)
        {
            var methodEntity = typeDef.Methods.FirstOrDefault(m => m.Name == methodName);
            if (methodEntity is not null)
            {
                csharpCode = decompiler.DecompileAsString(methodEntity.MetadataToken);
            }
        }

        // 2. Indexed IL via Mono.Cecil
        var ilSb = new StringBuilder();
        using var asm = AssemblyDefinition.ReadAssembly(assemblyPath, new ReaderParameters { InMemory = true });
        var cecilType = asm.MainModule.Types.FirstOrDefault(t => t.FullName == typeName || t.Name == typeName);
        var cecilMethod = cecilType?.Methods.FirstOrDefault(m => m.Name == methodName && m.HasBody);
        if (cecilMethod is not null)
        {
            var instrs = cecilMethod.Body.Instructions;
            for (var i = 0; i < instrs.Count; i++)
            {
                var instr = instrs[i];
                ilSb.AppendLine($"[{i,4}] IL_{instr.Offset:X4}: {instr.OpCode,-12} {instr.Operand}");
            }
        }

        return JsonSerializer.Serialize(new
        {
            TypeName = typeName,
            MethodName = methodName,
            CSharp = csharpCode,
            IL = ilSb.ToString().TrimEnd()
        }, new JsonSerializerOptions { WriteIndented = true });
    }

    public static void GenerateDocsMarkdown(string manifestPath, string outPath, string? targetAssemblyOverride = null)
    {
        var manifest = Xenon.Patcher.Manifest.PatchManifest.Load(manifestPath);
        var dllPath = targetAssemblyOverride ?? manifest.TargetAssembly;
        using var asm = AssemblyDefinition.ReadAssembly(dllPath, new ReaderParameters { InMemory = true });

        var sb = new StringBuilder();
        sb.AppendLine("# Xenon Hooks & Visibility Modifiers Reference");
        sb.AppendLine();
        sb.AppendLine($"Auto-generated from `{Path.GetFileName(manifestPath)}` against `{Path.GetFileName(dllPath)}`.");
        sb.AppendLine();
        sb.AppendLine($"- **Total Hooks**: {manifest.HookPatches.Count}");
        sb.AppendLine($"- **Total Visibility Modifiers**: {manifest.VisibilityPatches.Count}");
        sb.AppendLine();

        sb.AppendLine("## Hooks by Category");
        sb.AppendLine();

        foreach (var group in manifest.HookPatches.GroupBy(h => string.IsNullOrWhiteSpace(h.Category) ? "General" : h.Category).OrderBy(g => g.Key))
        {
            sb.AppendLine($"### {group.Key} ({group.Count()})");
            sb.AppendLine();
            sb.AppendLine("| Hook | Target | Parameters | Return / Behavior | Injection | Description |");
            sb.AppendLine("| :--- | :--- | :--- | :--- | :--- | :--- |");

            foreach (var h in group.OrderBy(x => x.HookName))
            {
                var type = asm.MainModule.Types.FirstOrDefault(t => t.FullName == h.TypeName || t.Name == h.TypeName);
                var method = type?.Methods.FirstOrDefault(m =>
                    m.Name == h.MethodName &&
                    (h.Parameters is null || m.Parameters.Count == h.Parameters.Length));

                var paramStr = method is not null
                    ? string.Join(", ", method.Parameters.Select(p => $"{p.ParameterType.Name} {p.Name}"))
                    : (h.Parameters is not null ? string.Join(", ", h.Parameters) : "");

                var retStr = h.ReturnBehavior != 0
                    ? "`object` (non-null overrides/cancels)"
                    : (method is not null ? $"`{method.ReturnType.Name}` (void hook)" : "`void`");

                var inj = h.InjectionIndex is int idx ? $"`@{idx}`" : $"`{h.InjectionPoint}`";
                var desc = DescribeHook(h.HookName, h.TypeName, h.MethodName, h.ReturnBehavior != 0);

                sb.AppendLine($"| `{h.HookName}` | `{h.TypeName}.{h.MethodName}` | `{EscapeMd(paramStr)}` | {retStr} | {inj} | {desc} |");
            }
            sb.AppendLine();
        }

        sb.AppendLine("## Visibility Modifiers");
        sb.AppendLine();
        sb.AppendLine("| Type | Kind | Member | Accessibility |");
        sb.AppendLine("| :--- | :--- | :--- | :--- |");
        foreach (var v in manifest.VisibilityPatches.OrderBy(x => x.TypeName).ThenBy(x => x.MemberName))
        {
            var member = string.IsNullOrEmpty(v.MemberName) ? "(type)" : v.MemberName;
            sb.AppendLine($"| `{v.TypeName}` | {v.MemberKind} | `{member}` | `{v.Accessibility}` |");
        }

        var dir = Path.GetDirectoryName(outPath);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(outPath, sb.ToString());
    }

    private static string EscapeMd(string s) => string.IsNullOrEmpty(s) ? "*(none)*" : s.Replace("|", "\\|");

    private static string DescribeHook(string hookName, string typeName, string methodName, bool canCancel)
    {
        var action = canCancel ? "Intercepts/can cancel" : "Notifies when";
        return $"{action} `{typeName}.{methodName}` runs (`{hookName}`).";
    }
}
