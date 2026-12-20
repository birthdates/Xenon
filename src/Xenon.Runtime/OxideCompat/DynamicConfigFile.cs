using System.Text.Json;

namespace Oxide.Core
{
    /// <summary>
    /// Oxide-compatible Dictionary that returns default(TValue) on missing keys instead of throwing.
    /// </summary>
    public class Hash<TKey, TValue> : Dictionary<TKey, TValue> where TKey : notnull
    {
        public new TValue? this[TKey key]
        {
            get => TryGetValue(key, out var val) ? val : default;
            set => base[key] = value!;
        }
    }
}

namespace Oxide.Core.Configuration
{
    public class DynamicConfigFile : Dictionary<string, object?>
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            IncludeFields = true
        };

        public string Filename { get; }

        public DynamicConfigFile(string filename)
        {
            Filename = filename;
        }

        public bool Exists(string? filename = null) => File.Exists(filename ?? Filename);

        public void Load(string? filename = null)
        {
            var path = filename ?? Filename;
            if (!File.Exists(path)) return;
            var loaded = JsonSerializer.Deserialize<Dictionary<string, object?>>(File.ReadAllText(path), JsonOptions);
            Clear();
            if (loaded is not null)
            {
                foreach (var (k, v) in loaded)
                    this[k] = v;
            }
        }

        public void Save(string? filename = null)
        {
            var path = filename ?? Filename;
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(path, JsonSerializer.Serialize<Dictionary<string, object?>>(this, JsonOptions));
        }

        public T ReadObject<T>(string? filename = null) where T : new()
        {
            var path = filename ?? Filename;
            if (!File.Exists(path))
            {
                var created = new T();
                WriteObject(created, false, path);
                return created;
            }
            return JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions) ?? new T();
        }

        public void WriteObject<T>(T config, bool sync = false, string? filename = null)
        {
            var path = filename ?? Filename;
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(path, JsonSerializer.Serialize(config, JsonOptions));
        }

        public object? Get(params string[] path)
        {
            object? current = this;
            foreach (var key in path)
            {
                if (current is Dictionary<string, object?> dict && dict.TryGetValue(key, out var next))
                    current = next;
                else
                    return null;
            }
            return current;
        }

        public void Set(params object[] pathAndValue)
        {
            if (pathAndValue.Length < 2) return;
            Dictionary<string, object?> current = this;
            for (var i = 0; i < pathAndValue.Length - 2; i++)
            {
                var k = pathAndValue[i]?.ToString() ?? string.Empty;
                if (!current.TryGetValue(k, out var next) || next is not Dictionary<string, object?> sub)
                {
                    sub = new Dictionary<string, object?>();
                    current[k] = sub;
                }
                current = sub;
            }
            var finalKey = pathAndValue[pathAndValue.Length - 2]?.ToString() ?? string.Empty;
            current[finalKey] = pathAndValue[pathAndValue.Length - 1];
        }
    }
}
