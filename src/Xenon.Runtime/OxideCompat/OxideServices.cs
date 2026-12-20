using Xenon.Runtime.Core;
using Xenon.Runtime.Permissions;
using Xenon.Runtime.Plugins;
using Xenon.Runtime.Storage;

namespace Oxide.Core.Libraries
{
    public sealed class Permission
{
    private readonly PermissionManager _inner;

    public Permission(PermissionManager inner) => _inner = inner;

    public void RegisterPermission(string name, Plugin owner)
    {
        // Xenon uses group-based permissions; registration is a no-op compatibility hook
    }

    public bool UserHasPermission(string id, string perm) => _inner.UserHasPermission(id, perm);
    public bool GroupHasPermission(string name, string perm) => _inner.GroupHasPermission(name, perm);
    public bool CreateGroup(string group, string title = "", int rank = 0) => _inner.CreateGroup(group);
    public bool RemoveGroup(string group) => _inner.RemoveGroup(group);
    public bool GroupExists(string group) => _inner.GroupExists(group);
    public void GrantGroupPermission(string name, string perm, Plugin? owner = null) => _inner.GrantGroupPermission(name, perm);
    public void RevokeGroupPermission(string name, string perm) => _inner.RevokeGroupPermission(name, perm);
    public void AddUserGroup(string id, string name) => _inner.AddUserToGroup(id, name);
    public void RemoveUserGroup(string id, string name) => _inner.RemoveUserFromGroup(id, name);
    public bool UserHasGroup(string id, string name) => _inner.UserHasGroup(id, name);
    public string[] GetUserGroups(string id) => _inner.GetUserGroups(id).ToArray();
}

public sealed class Lang
{
    private readonly LangManager _inner;

    public Lang(LangManager inner) => _inner = inner;

    public void RegisterMessages(Dictionary<string, string> messages, Plugin plugin, string lang = "en") =>
        _inner.RegisterMessages(plugin.Name, messages, lang);

    public string GetMessage(string key, Plugin plugin, string? userId = null) =>
        _inner.GetMessage(plugin.Name, key);
}

public sealed class Timer
{
    private readonly CancellationTokenSource _cts = new();

    internal Timer(TimeSpan delay, int repetitions, Action callback, MainThreadDispatcher dispatcher)
    {
        _ = RunAsync(delay, repetitions, callback, dispatcher, _cts.Token);
    }

    private static async Task RunAsync(
        TimeSpan delay,
        int repetitions,
        Action callback,
        MainThreadDispatcher dispatcher,
        CancellationToken ct)
    {
        var count = 0;
        while (!ct.IsCancellationRequested && (repetitions <= 0 || count < repetitions))
        {
            try
            {
                await Task.Delay(delay, ct);
            }
            catch (OperationCanceledException)
            {
                break;
            }

            if (ct.IsCancellationRequested) break;
            count++;
            dispatcher.Enqueue(callback);
        }
    }

    public void Destroy() => _cts.Cancel();
    public bool Destroyed => _cts.IsCancellationRequested;
}

public sealed class Timers
{
    private readonly MainThreadDispatcher _dispatcher;

    public Timers(MainThreadDispatcher dispatcher) => _dispatcher = dispatcher;

    public Timer Once(float seconds, Action callback) =>
        new(TimeSpan.FromSeconds(Math.Max(0.001f, seconds)), 1, callback, _dispatcher);

    public Timer Repeat(float seconds, int repetitions, Action callback) =>
        new(TimeSpan.FromSeconds(Math.Max(0.001f, seconds)), repetitions, callback, _dispatcher);

    public Timer Every(float seconds, Action callback) =>
        new(TimeSpan.FromSeconds(Math.Max(0.001f, seconds)), 0, callback, _dispatcher);
}

public sealed class WebRequests
{
    private static readonly HttpClient Http = new();
    private readonly MainThreadDispatcher _dispatcher;

    public WebRequests(MainThreadDispatcher dispatcher) => _dispatcher = dispatcher;

    public void Enqueue(
        string url,
        string? body,
        Action<int, string> callback,
        Plugin owner,
        string method = "GET",
        Dictionary<string, string>? headers = null,
        float timeout = 0f)
    {
        _ = SendAsync(url, body, callback, method, headers, timeout);
    }

    private async Task SendAsync(
        string url,
        string? body,
        Action<int, string> callback,
        string method,
        Dictionary<string, string>? headers,
        float timeout)
    {
        try
        {
            using var req = new HttpRequestMessage(new HttpMethod(method), url);
            if (!string.IsNullOrEmpty(body) && method != "GET")
                req.Content = new StringContent(body, System.Text.Encoding.UTF8, "application/json");
            if (headers is not null)
            {
                foreach (var (k, v) in headers)
                    req.Headers.TryAddWithoutValidation(k, v);
            }

            using var cts = timeout > 0
                ? new CancellationTokenSource(TimeSpan.FromSeconds(timeout))
                : new CancellationTokenSource(TimeSpan.FromSeconds(30));

            using var resp = await Http.SendAsync(req, cts.Token);
            var text = await resp.Content.ReadAsStringAsync();
            var code = (int)resp.StatusCode;
            _dispatcher.Enqueue(() => callback(code, text));
        }
        catch (Exception ex)
        {
            _dispatcher.Enqueue(() => callback(0, ex.Message));
        }
    }
}
}

namespace Oxide.Core
{
    public sealed class DataFileSystem
    {
        private static readonly System.Text.Json.JsonSerializerOptions JsonOptions = new()
        {
            WriteIndented = true,
            IncludeFields = true
        };

        private readonly Func<string> _dataDirProvider;

        public DataFileSystem(Func<string> dataDirProvider) => _dataDirProvider = dataDirProvider;

        public bool ExistsDatafile(string name) => File.Exists(GetPath(name));

        public T ReadObject<T>(string name) where T : new()
        {
            var path = GetPath(name);
            if (!File.Exists(path))
            {
                var created = new T();
                WriteObject(name, created);
                return created;
            }
            return System.Text.Json.JsonSerializer.Deserialize<T>(File.ReadAllText(path), JsonOptions) ?? new T();
        }

        public void WriteObject<T>(string name, T data, bool sync = false)
        {
            var path = GetPath(name);
            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(path, System.Text.Json.JsonSerializer.Serialize(data, JsonOptions));
        }

        private string GetPath(string name)
        {
            var safe = name.EndsWith(".json", StringComparison.OrdinalIgnoreCase) ? name : $"{name}.json";
            return Path.Combine(_dataDirProvider(), safe);
        }
    }

    public sealed class OxideMod
    {
        internal Xenon.Runtime.Hooks.HookManager? Hooks { get; set; }

        public string RootDirectory { get; internal set; } = string.Empty;
        public string InstanceDirectory => RootDirectory;
        public string PluginDirectory => Path.Combine(RootDirectory, "plugins");
        public string ConfigDirectory => Path.Combine(RootDirectory, "configs");
        public string LangDirectory => Path.Combine(RootDirectory, "lang");
        public string DataDirectory => Path.Combine(RootDirectory, "data");
        public string LogDirectory => Path.Combine(RootDirectory, "logs");
        public DataFileSystem DataFileSystem { get; }

        public OxideMod()
        {
            DataFileSystem = new DataFileSystem(() => DataDirectory);
        }

        public object? CallHook(string hookName, params object?[] args) => Hooks?.CallHook(hookName, args);
    }

    public static class Interface
    {
        public static OxideMod Oxide { get; } = new();

        public static object? CallHook(string hookName, params object?[] args) => Oxide.CallHook(hookName, args);
        public static object? Call(string hookName, params object?[] args) => Oxide.CallHook(hookName, args);
        public static T? Call<T>(string hookName, params object?[] args) =>
            Oxide.CallHook(hookName, args) is T typed ? typed : default;
    }
}
