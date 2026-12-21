using System.Reflection;
using System.Text.Json;

namespace Xenon.Runtime.Storage;

/// <summary>
/// Clamps a numeric config field or property to [Min, Max] when loaded from JSON.
/// </summary>
[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class ConfigRangeAttribute : Attribute
{
    public double Min { get; }
    public double Max { get; }

    public ConfigRangeAttribute(double min = double.NegativeInfinity, double max = double.PositiveInfinity)
    {
        Min = min;
        Max = max;
    }
}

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
        var loaded = JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
        ApplyConfigRanges(loaded, pluginName);
        return loaded;
    }

    internal static void ApplyConfigRanges<T>(T config, string pluginName) where T : class
    {
        var type = config.GetType();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        foreach (var field in type.GetFields(flags))
        {
            var range = field.GetCustomAttribute<ConfigRangeAttribute>();
            if (range is null) continue;
            if (TryClamp(field.GetValue(config), field.FieldType, range, out var clamped))
            {
                Console.WriteLine($"[Xenon] [{pluginName}] Config '{field.Name}' clamped to [{range.Min}, {range.Max}] -> {clamped}");
                field.SetValue(config, clamped);
            }
        }

        foreach (var prop in type.GetProperties(flags))
        {
            if (!prop.CanRead || !prop.CanWrite) continue;
            var range = prop.GetCustomAttribute<ConfigRangeAttribute>();
            if (range is null) continue;
            if (TryClamp(prop.GetValue(config), prop.PropertyType, range, out var clamped))
            {
                Console.WriteLine($"[Xenon] [{pluginName}] Config '{prop.Name}' clamped to [{range.Min}, {range.Max}] -> {clamped}");
                prop.SetValue(config, clamped);
            }
        }
    }

    private static bool TryClamp(object? raw, Type targetType, ConfigRangeAttribute range, out object? result)
    {
        result = null;
        if (raw is null) return false;

        double val;
        switch (raw)
        {
            case float f: val = f; break;
            case double d: val = d; break;
            case int i: val = i; break;
            case long l: val = l; break;
            case decimal m: val = (double)m; break;
            default: return false;
        }

        var clamped = val;
        if (clamped < range.Min) clamped = range.Min;
        if (clamped > range.Max) clamped = range.Max;
        if (clamped.Equals(val)) return false;

        result = targetType == typeof(float) ? (object)(float)clamped :
                 targetType == typeof(double) ? clamped :
                 targetType == typeof(int) ? (int)Math.Round(clamped) :
                 targetType == typeof(long) ? (long)Math.Round(clamped) :
                 targetType == typeof(decimal) ? (decimal)clamped :
                 raw;
        return true;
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
