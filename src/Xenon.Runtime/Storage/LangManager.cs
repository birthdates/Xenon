using System.Text.Json;

namespace Xenon.Runtime.Storage;

public sealed class LangManager
{
    private readonly string _langDirectory;
    private readonly Dictionary<string, Dictionary<string, Dictionary<string, string>>> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public string DefaultLanguage { get; set; } = "en";

    public LangManager(string langDirectory)
    {
        _langDirectory = langDirectory;
        Directory.CreateDirectory(_langDirectory);
    }

    public void RegisterMessages(string pluginName, Dictionary<string, string> messages, string language = "en")
    {
        var dir = Path.Combine(_langDirectory, language);
        Directory.CreateDirectory(dir);
        var path = Path.Combine(dir, $"{pluginName}.json");

        Dictionary<string, string> existing = new(StringComparer.Ordinal);
        if (File.Exists(path))
        {
            var json = File.ReadAllText(path);
            existing = JsonSerializer.Deserialize<Dictionary<string, string>>(json) ?? existing;
        }

        var changed = false;
        foreach (var (key, value) in messages)
        {
            if (!existing.ContainsKey(key))
            {
                existing[key] = value;
                changed = true;
            }
        }

        if (changed || !File.Exists(path))
        {
            File.WriteAllText(path, JsonSerializer.Serialize(existing, JsonOptions));
        }

        SetCache(language, pluginName, existing);
    }

    public string GetMessage(string pluginName, string key, string? language = null)
    {
        var lang = language ?? DefaultLanguage;
        var dict = GetOrLoad(lang, pluginName);
        if (dict is not null && dict.TryGetValue(key, out var msg))
            return msg;

        if (!string.Equals(lang, DefaultLanguage, StringComparison.OrdinalIgnoreCase))
        {
            var fallback = GetOrLoad(DefaultLanguage, pluginName);
            if (fallback is not null && fallback.TryGetValue(key, out var fallbackMsg))
                return fallbackMsg;
        }

        return key;
    }

    private Dictionary<string, string>? GetOrLoad(string language, string pluginName)
    {
        if (_cache.TryGetValue(language, out var plugins) && plugins.TryGetValue(pluginName, out var messages))
            return messages;

        var path = Path.Combine(_langDirectory, language, $"{pluginName}.json");
        if (!File.Exists(path))
            return null;

        var loaded = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(path));
        if (loaded is not null)
            SetCache(language, pluginName, loaded);

        return loaded;
    }

    private void SetCache(string language, string pluginName, Dictionary<string, string> messages)
    {
        if (!_cache.TryGetValue(language, out var plugins))
        {
            plugins = new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);
            _cache[language] = plugins;
        }

        plugins[pluginName] = messages;
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };
}
