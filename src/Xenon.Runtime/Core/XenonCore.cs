using Xenon.Runtime.Commands;
using Xenon.Runtime.Hooks;
using Xenon.Runtime.Permissions;
using Xenon.Runtime.Plugins;
using Xenon.Runtime.Rust;
using Xenon.Runtime.Security;
using Xenon.Runtime.Storage;

namespace Xenon.Runtime.Core;

public sealed class XenonCore : IDisposable
{
    public string RootDirectory { get; }
    public string ConfigPath { get; }
    public XenonConfig Config { get; }
    public HookManager Hooks { get; }
    public PermissionManager Permissions { get; }
    public ConfigManager Configs { get; }
    public LangManager Lang { get; }
    public DataManager Data { get; }
    public XenonLogger Logger { get; }
    public CommandRouter CommandRouter { get; }
    public MainThreadDispatcher MainThread { get; }
    public ScriptSecurityScanner Security { get; }
    public RustAdapter Rust { get; }
    public PluginManager Plugins { get; }
    public XenCommandHandler Commands { get; }

    public bool IsInitialized { get; private set; }

    private readonly int _onTickHookId;
    private readonly Queue<(long SecondBucket, int Ticks)> _tpsHistory = new();
    private readonly object _tpsLock = new();
    private long _currentSecond = -1;
    private int _currentSecondTicks;

    public XenonCore(string? rootDirectory = null)
    {
        RootDirectory = rootDirectory ?? Path.Combine(AppContext.BaseDirectory, "xenon");
        Directory.CreateDirectory(RootDirectory);
        Oxide.Core.Interface.Oxide.RootDirectory = RootDirectory;

        ConfigPath = Path.Combine(RootDirectory, "xenon.json");
        Config = XenonConfig.LoadOrCreate(ConfigPath);

        Hooks = new HookManager { ProfilingEnabled = Config.ProfilerEnabled };
        _onTickHookId = Hooks.GetOrAssignHookId("OnTick");
        Oxide.Core.Interface.Oxide.Hooks = Hooks;
        Permissions = new PermissionManager(Path.Combine(RootDirectory, Config.DataFolder));
        Configs = new ConfigManager(Path.Combine(RootDirectory, Config.ConfigsFolder));
        var dataDir = Path.Combine(RootDirectory, Config.DataFolder);
        Lang = new LangManager(Path.Combine(RootDirectory, Config.LangFolder))
        {
            DefaultLanguage = Config.DefaultLanguage
        };
        Data = new DataManager(dataDir);
        Logger = new XenonLogger(Path.Combine(RootDirectory, "logs"));
        CommandRouter = new CommandRouter();
        Oxide.Game.Rust.Libraries.Command.Router = CommandRouter;
        MainThread = new MainThreadDispatcher { ProfilingEnabled = Config.ProfilerEnabled };
        Security = new ScriptSecurityScanner(dataDir);
        Rust = new RustAdapter();
        Logger.UnityLogSink = (msg, lvl) => Rust.UnityLog(msg, lvl);
        Permissions.OnAdminStatusChanged = (userId, isAdmin) =>
        {
            if (Rust.SetPlayerAdminFlag(userId, isAdmin))
                Logger.Info("Xenon", $"Updated Rust IsAdmin={isAdmin} for {userId}.");
        };
        Plugins = new PluginManager(
            Path.Combine(RootDirectory, Config.PluginsFolder),
            Config,
            Hooks,
            Permissions,
            Configs,
            Lang,
            Security,
            MainThread,
            Data,
            Logger,
            CommandRouter);

        Commands = new XenCommandHandler(this);
    }

    public void Startup()
    {
        if (IsInitialized) return;
        IsInitialized = true;

        Console.WriteLine($"[Xenon] Starting up (root: {RootDirectory}, hot-reload: {Config.HotReloadEnabled})");
        Plugins.LoadAll();
        Hooks.CallHookFast("OnStartup");
    }

    public void Tick()
    {
        if (!IsInitialized) return;
        if (Config.ProfilerEnabled)
            RecordServerTick();
        MainThread.Drain();
        Hooks.CallHookFastById(_onTickHookId);
    }

    public void SetProfiler(bool enabled)
    {
        Config.ProfilerEnabled = enabled;
        Hooks.ProfilingEnabled = enabled;
        MainThread.ProfilingEnabled = enabled;
        SaveConfig();
    }

    public (double AvgTps, int LowTps, int HighTps, int SampleSeconds) GetTpsSummary(int minutes)
    {
        var nowSec = System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
        var cutoff = nowSec - Math.Max(1, minutes) * 60L;

        lock (_tpsLock)
        {
            var samples = _tpsHistory.Where(s => s.SecondBucket >= cutoff).Select(s => s.Ticks).ToArray();
            if (samples.Length == 0)
                return (0, 0, 0, 0);

            return (samples.Average(), samples.Min(), samples.Max(), samples.Length);
        }
    }

    private void RecordServerTick()
    {
        var sec = System.Diagnostics.Stopwatch.GetTimestamp() / System.Diagnostics.Stopwatch.Frequency;
        lock (_tpsLock)
        {
            if (_currentSecond == -1)
                _currentSecond = sec;

            if (sec != _currentSecond)
            {
                _tpsHistory.Enqueue((_currentSecond, _currentSecondTicks));
                _currentSecond = sec;
                _currentSecondTicks = 0;

                var pruneBefore = sec - 3600;
                while (_tpsHistory.Count > 0 && _tpsHistory.Peek().SecondBucket < pruneBefore)
                    _tpsHistory.Dequeue();
            }

            _currentSecondTicks++;
        }
    }

    public void Shutdown()
    {
        if (!IsInitialized) return;
        Hooks.CallHookFast("OnShutdown");
        Plugins.UnloadAll();
        BackgroundFileWriter.Flush();
        IsInitialized = false;
        Console.WriteLine("[Xenon] Shutdown complete.");
    }

    public void SaveConfig() => Config.Save(ConfigPath);

    public void Dispose()
    {
        Shutdown();
        Plugins.Dispose();
        Configs.Dispose();
    }
}
