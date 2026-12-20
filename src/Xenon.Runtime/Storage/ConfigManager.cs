using System.Text.Json;

namespace Xenon.Runtime.Storage;

public sealed class ConfigManager : IDisposable
{
    private readonly string _configsDirectory;
    private readonly FileSystemWatcher _watcher;
    private readonly Dictionary<string, DateTime> _lastEvent = new(StringComparer.OrdinalIgnoreCase);

    public event Action<string>? OnConfigFileChanged;

    public ConfigManager(string configsDirectory)
    {
        _configsDirectory = configsDirectory;
        Directory.CreateDirectory(_configsDirectory);

        _watcher = new FileSystemWatcher(_configsDirectory, "*.json")
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
            EnableRaisingEvents = true
        };
        _watcher.Changed += HandleWatcherEvent;
    }

    public T LoadConfig<T>(string pluginName) where T : class, new()
    {
        var path = GetConfigPath(pluginName);
        if (!File.Exists(path))
        {
            var defaultConfig = new T();
            SaveConfig(pluginName, defaultConfig);
            return defaultConfig;
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
    }

    public void SaveConfig<T>(string pluginName, T config) where T : class
    {
        var path = GetConfigPath(pluginName);
        var json = JsonSerializer.Serialize(config, JsonOptions);
        BackgroundFileWriter.EnqueueWrite(path, json);
    }

    public static T DeserializeValue<T>(object? value, T defaultValue)
    {
        if (value is T typed)
            return typed;

        if (value is JsonElement elem)
        {
            var deserialized = elem.Deserialize<T>(JsonOptions);
            return deserialized is not null ? deserialized : defaultValue;
        }

        return defaultValue;
    }

    private void HandleWatcherEvent(object sender, FileSystemEventArgs e)
    {
        var now = DateTime.UtcNow;
        lock (_lastEvent)
        {
            if (_lastEvent.TryGetValue(e.FullPath, out var prev) && (now - prev).TotalMilliseconds < 350)
                return;
            _lastEvent[e.FullPath] = now;
        }

        var pluginName = Path.GetFileNameWithoutExtension(e.FullPath);
        OnConfigFileChanged?.Invoke(pluginName);
    }

    private string GetConfigPath(string pluginName) =>
        Path.Combine(_configsDirectory, $"{pluginName}.json");

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public void Dispose() => _watcher.Dispose();
}
