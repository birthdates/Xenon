using Oxide.Core.Libraries;
using Xenon.Runtime.Commands;
using Xenon.Runtime.Core;
using Xenon.Runtime.Hooks;
using Xenon.Runtime.Permissions;
using Xenon.Runtime.Storage;

namespace Xenon.Runtime.Plugins;

[AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
public sealed class PluginInstanceAttribute : Attribute { }

public enum PluginStatus
{
    Unloaded,
    Compiling,
    Loaded,
    Error
}

public sealed class PluginInfo
{
    public required string Name { get; init; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = "Unknown";
    public string Version { get; set; } = "0.1.0";
    public string Description { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public PluginStatus Status { get; set; } = PluginStatus.Unloaded;
    public string? ErrorMessage { get; set; }
    public TimeSpan LoadTime { get; set; }
}

public abstract class Plugin : Oxide.Core.Plugins.IPlugin
{
    public virtual string Name => GetType().Name;
    public virtual string Title => Name;
    public virtual string Author => "Unknown";
    public virtual string Version => "1.0.0";
    public virtual string Description => string.Empty;

    public bool IsLoaded { get; internal set; }

    public virtual object? CallHook(string hook, params object?[] args) => null;

    private Dictionary<string, object?>? _config;
    private Timers? _timers;
    private WebRequests? _webrequest;

    protected PermissionManager Permissions { get; private set; } = null!;
    protected ConfigManager Configs { get; private set; } = null!;
    protected LangManager Lang { get; private set; } = null!;
    protected DataManager Data { get; private set; } = null!;
    protected XenonLogger? Logger { get; private set; }
    protected MainThreadDispatcher MainThread { get; private set; } = null!;
    protected HookManager? Hooks { get; private set; }
    protected Timers timer => _timers ??= new Timers(MainThread);
    protected WebRequests webrequest => _webrequest ??= new WebRequests(MainThread);
    protected Dictionary<string, object?> Config => _config ??= LoadConfig<Dictionary<string, object?>>();

    internal void AttachServices(
        PermissionManager permissions,
        ConfigManager configs,
        LangManager lang,
        MainThreadDispatcher? mainThread = null,
        DataManager? data = null,
        XenonLogger? logger = null,
        HookManager? hooks = null)
    {
        Permissions = permissions;
        Configs = configs;
        Lang = lang;
        MainThread = mainThread ?? new MainThreadDispatcher();
        Data = data ?? new DataManager(Path.Combine(AppContext.BaseDirectory, "xenon", "data"));
        Logger = logger;
        Hooks = hooks;
    }

    protected bool Subscribe(string hookName) => Hooks?.Subscribe(this, hookName) ?? false;
    protected bool Unsubscribe(string hookName) => Hooks?.Unsubscribe(this, hookName) ?? false;

    protected void RunOnMainThread(Action action) => MainThread.Enqueue(action);
    protected Task RunOnMainThreadAsync(Action action) => MainThread.RunAsync(action);
    protected Task<T> RunOnMainThreadAsync<T>(Func<T> func) => MainThread.RunAsync(func);

    internal virtual void InitializeConfig() { }

    public virtual void Init() { }
    public virtual void Loaded() { }
    public virtual void Unload() { }
    public virtual void OnConfigReloaded() { }

    internal void ReloadConfigInternal()
    {
        _config = null;
        InitializeConfig();
        OnConfigReloaded();
    }

    protected T LoadConfig<T>() where T : class, new() => Configs.LoadConfig<T>(Name);
    protected void SaveConfig<T>(T config) where T : class => Configs.SaveConfig(Name, config);
    protected void SaveConfig() => Configs.SaveConfig(Name, Config);

    protected T GetConfig<T>(string key, T defaultValue) =>
        Config.TryGetValue(key, out var raw) ? ConfigManager.DeserializeValue(raw, defaultValue) : defaultValue;

    protected T LoadData<T>(string fileName) where T : new() => Data.LoadData<T>(Name, fileName);
    protected void SaveData<T>(string fileName, T data) => Data.SaveData(Name, fileName, data);

    protected void RegisterLang(Dictionary<string, string> messages, string language = "en") =>
        Lang.RegisterMessages(Name, messages, language);

    protected string GetMessage(string key, string? language = null) =>
        Lang.GetMessage(Name, key, language);

    public virtual void Log(string message)
    {
        if (Logger is not null) Logger.Info(Name, message);
        else Console.WriteLine($"[Xenon] [{Name}] {message}");
    }

    public virtual void LogWarning(string message)
    {
        if (Logger is not null) Logger.Warn(Name, message);
        else Console.WriteLine($"[Xenon] [{Name}] [WARN] {message}");
    }

    public virtual void LogError(string message)
    {
        if (Logger is not null) Logger.Error(Name, message);
        else Console.Error.WriteLine($"[Xenon] [{Name}] [ERROR] {message}");
    }
}

public abstract class Plugin<TConfig> : Plugin where TConfig : class, new()
{
    public new TConfig Config { get; private set; } = new();

    internal override void InitializeConfig()
    {
        Config = LoadConfig<TConfig>();
    }

    protected new void SaveConfig() => SaveConfig(Config);
}
