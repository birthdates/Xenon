using Xenon.Patcher.Inspection;
using Xenon.Patcher.Manifest;
using Xenon.Patcher.Patching;

if (args.Length == 0)
{
    PrintUsage();
    return 1;
}

var command = args[0].ToLowerInvariant();

switch (command)
{
    case "init-manifest":
        var manifestPath = args.Length >= 2 ? args[1] : "xenon.patches.json";
        PatchManifest.CreateDefault().Save(manifestPath);
        Console.WriteLine($"Created default patch manifest at: {manifestPath}");
        return 0;

    case "inspect":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher inspect <dllPath> [--search <term>]");
            return 1;
        }
        string? search = null;
        for (var i = 2; i < args.Length - 1; i++)
        {
            if (args[i] == "--search")
                search = args[i + 1];
        }
        Console.WriteLine(AssemblyInspector.InspectJson(args[1], search));
        return 0;

    case "decompile":
        if (args.Length < 4)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher decompile <dllPath> <typeName> <methodName>");
            return 1;
        }
        Console.WriteLine(AssemblyInspector.DecompileMethodJson(args[1], args[2], args[3]));
        return 0;

    case "generate-docs":
        if (args.Length < 3)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher generate-docs <manifestPath> <outMarkdownPath> [targetDllPath]");
            return 1;
        }
        AssemblyInspector.GenerateDocsMarkdown(args[1], args[2], args.Length >= 4 ? args[3] : null);
        Console.WriteLine($"Generated documentation at {args[2]}");
        return 0;

    case "add-hook":
        if (args.Length < 5)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher add-hook <manifestPath> <hookName> <typeName> <methodName> [--index <n>] [--point Prefix|Postfix|Index] [--category <cat>]");
            return 1;
        }
        var addManifestPath = args[1];
        var newHook = new HookPatch
        {
            HookName = args[2],
            TypeName = args[3],
            MethodName = args[4]
        };
        for (var i = 5; i < args.Length - 1; i++)
        {
            switch (args[i])
            {
                case "--index" when int.TryParse(args[i + 1], out var idx):
                    newHook.InjectionIndex = idx;
                    newHook.InjectionPoint = "Index";
                    i++;
                    break;
                case "--point":
                    newHook.InjectionPoint = args[i + 1];
                    i++;
                    break;
                case "--category":
                    newHook.Category = args[i + 1];
                    i++;
                    break;
            }
        }
        var added = AssemblyPatcher.AddHookWithHash(addManifestPath, newHook);
        Console.WriteLine($"Added hook '{added.HookName}' -> {added.TypeName}.{added.MethodName} (Pattern: [{string.Join(", ", added.ContextPattern ?? Array.Empty<string>())}])");
        return 0;

    case "populate-patterns":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher populate-patterns <manifestPath> [targetDllPath]");
            return 1;
        }
        var targetOverride = args.Length >= 3 ? args[2] : null;
        var (populated, missing) = AssemblyPatcher.PopulatePatterns(args[1], targetOverride);
        Console.WriteLine($"Populated ContextPattern for {populated} hook(s) ({missing} target method(s) not found).");
        return 0;

    case "restore":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher restore <targetDllPath>");
            return 1;
        }
        return AssemblyPatcher.RestoreBackup(args[1])
            ? LogAndReturn($"Restored backup from {args[1]}.bak -> {args[1]}", 0)
            : LogAndReturn($"No backup found at {args[1]}.bak", 1);

    case "patch":
        if (args.Length < 2)
        {
            Console.Error.WriteLine("Usage: Xenon.Patcher patch <manifestPath>");
            return 1;
        }
        var manifest = PatchManifest.Load(args[1]);
        var res = AssemblyPatcher.Apply(manifest);
        Console.WriteLine($"Patch complete: {res.VisibilityApplied} visibility change(s), {res.HooksApplied} hook(s) injected.");
        Console.WriteLine($"Output: {manifest.OutputAssembly}");
        foreach (var w in res.Warnings)
            Console.WriteLine($"  [WARN] {w}");
        return 0;

    default:
        PrintUsage();
        return 1;
}

static int LogAndReturn(string msg, int code)
{
    Console.WriteLine(msg);
    return code;
}

static void PrintUsage()
{
    Console.WriteLine("""
        Xenon.Patcher (Mono.Cecil IL patcher)
        Usage:
          init-manifest [path]                                Create a default xenon.patches.json
          inspect <dllPath> [--search term]                   Output types/methods/fields as JSON
          add-hook <manifest> <hook> <type> <method> [opts]   Add hook & auto-compute MsilHash
          patch <manifestPath>                                Apply visibility & hook patches from manifest
        """);
}
