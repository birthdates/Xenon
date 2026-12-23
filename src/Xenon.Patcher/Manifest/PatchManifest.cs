using System.Text.Json;

namespace Xenon.Patcher.Manifest;

public sealed class VisibilityPatch
{
    public required string TypeName { get; set; }
    public string MemberKind { get; set; } = "Method"; // "Type" | "Method" | "Field"
    public string MemberName { get; set; } = string.Empty;
    public string Accessibility { get; set; } = "Public"; // "Public" | "Internal" | "Protected"
}

public sealed class HookPatch
{
    public required string HookName { get; set; }
    public required string TypeName { get; set; }
    public required string MethodName { get; set; }
    public string[]? Parameters { get; set; }
    public string InjectionPoint { get; set; } = "Prefix"; // "Prefix" | "Postfix" | "Index"
    public int? InjectionIndex { get; set; }
    public int ReturnBehavior { get; set; }
    public int ArgumentBehavior { get; set; }
    public string? ArgumentString { get; set; }
    public string[]? ContextPattern { get; set; }
    public string RuntimeMethod { get; set; } = "CallHook"; // "OnStartup" | "OnTick" | "OnShutdown" | "CallHook"
    public string Category { get; set; } = "General";
}

public sealed class ChangedFunctionEntry
{
    public required string Signature { get; set; }
    public required string TypeName { get; set; }
    public required string MethodName { get; set; }
    public string[] Hooks { get; set; } = Array.Empty<string>();
    public required string OldHash { get; set; }
    public required string NewHash { get; set; }
}

public sealed class PatchManifest
{
    public string TargetAssembly { get; set; } = "RustDedicated_Data/Managed/Assembly-CSharp.dll";
    public string OutputAssembly { get; set; } = "RustDedicated_Data/Managed/Assembly-CSharp.patched.dll";
    public string RuntimeAssembly { get; set; } = "Xenon.Runtime.dll";
    public Dictionary<string, string> MethodHashes { get; set; } = new();
    public List<VisibilityPatch> VisibilityPatches { get; set; } = new();
    public List<HookPatch> HookPatches { get; set; } = new();

    public static PatchManifest CreateDefault() => new()
    {
        HookPatches = new List<HookPatch>
        {
            new()
            {
                HookName = "OnStartup",
                TypeName = "ServerMgr",
                MethodName = "OpenConnection",
                InjectionPoint = "Postfix",
                RuntimeMethod = "OnStartup"
            },
            new()
            {
                HookName = "OnTick",
                TypeName = "ServerMgr",
                MethodName = "Update",
                InjectionPoint = "Prefix",
                RuntimeMethod = "OnTick"
            },
            new()
            {
                HookName = "OnShutdown",
                TypeName = "ServerMgr",
                MethodName = "Shutdown",
                InjectionPoint = "Prefix",
                RuntimeMethod = "OnShutdown"
            }
        }
    };

    public static PatchManifest Load(string path)
    {
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<PatchManifest>(json, JsonOptions)
               ?? throw new InvalidDataException($"Invalid manifest: {path}");
    }

    public void Save(string path)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };
}
