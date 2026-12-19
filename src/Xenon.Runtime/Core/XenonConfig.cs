using System.Text.Json;

namespace Xenon.Runtime.Core;

public sealed class XenonConfig
{
    public bool HotReloadEnabled { get; set; } = true;
    public bool ProfilerEnabled { get; set; } = false;
    public bool SandboxMode { get; set; } = false;
    public bool RequireExplicitApproval { get; set; } = false;
    public HashSet<string> SandboxedPlugins { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public string DefaultLanguage { get; set; } = "en";
    public string PluginsFolder { get; set; } = "plugins";
    public string DependenciesFolder { get; set; } = "dependencies";
    public string ConfigsFolder { get; set; } = "configs";
    public string LangFolder { get; set; } = "lang";
    public string DataFolder { get; set; } = "data";

    public static XenonConfig LoadOrCreate(string path)
    {
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        if (!File.Exists(path))
        {
            var cfg = new XenonConfig();
            cfg.Save(path);
            return cfg;
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<XenonConfig>(json, JsonOptions) ?? new XenonConfig();
    }

    public void Save(string path)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };
}
