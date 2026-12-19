using System.Text.Json;

namespace Xenon.Runtime.Storage;

public sealed class DataManager
{
    private readonly string _dataDirectory;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        IncludeFields = true
    };

    public DataManager(string dataDirectory)
    {
        _dataDirectory = dataDirectory;
        Directory.CreateDirectory(_dataDirectory);
    }

    public T LoadData<T>(string pluginName, string fileName) where T : new()
    {
        var path = GetPath(pluginName, fileName);
        if (!File.Exists(path))
        {
            var created = new T();
            SaveData(pluginName, fileName, created);
            return created;
        }

        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<T>(json, JsonOptions) ?? new T();
    }

    public void SaveData<T>(string pluginName, string fileName, T data)
    {
        var path = GetPath(pluginName, fileName);
        var dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
            Directory.CreateDirectory(dir);

        File.WriteAllText(path, JsonSerializer.Serialize(data, JsonOptions));
    }

    private string GetPath(string pluginName, string fileName)
    {
        var safeName = fileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase)
            ? fileName
            : $"{fileName}.json";
        return Path.Combine(_dataDirectory, pluginName, safeName);
    }
}
