using System.Diagnostics;
using Xenon.Runtime.Commands;
using Xenon.Runtime.Core;
using Xenon.Runtime.Hooks;
using Xenon.Runtime.Permissions;
using Xenon.Runtime.Security;
using Xenon.Runtime.Storage;

namespace Xenon.Runtime.Plugins;

internal sealed class LoadedPluginEntry
{
    public required PluginInfo Info { get; init; }
    public Plugin? Instance { get; set; }
    public PluginLoadContext? LoadContext { get; set; }
}

public sealed class PluginManager : IDisposable
{
    private readonly string _pluginsDirectory;
    private readonly string _dependenciesDirectory;
    private readonly XenonConfig _config;
    private readonly HookManager _hooks;
    private readonly PermissionManager _permissions;
    private readonly ConfigManager _configs;
    private readonly LangManager _lang;
    private readonly DataManager _data;
    private readonly XenonLogger _logger;
    private readonly CommandRouter _commandRouter;
    private readonly MainThreadDispatcher _mainThread;
    private readonly ScriptSecurityScanner _security;
    private readonly Dictionary<string, LoadedPluginEntry> _plugins = new(StringComparer.OrdinalIgnoreCase);
    private readonly object _lock = new();
    private readonly object _reloadLock = new();

    private FileSystemWatcher? _watcher;
    private FileSystemWatcher? _depWatcher;
    private readonly Dictionary<string, DateTime> _lastReload = new(StringComparer.OrdinalIgnoreCase);
    private static readonly TimeSpan DebounceWindow = TimeSpan.FromMilliseconds(350);

    public bool HotReloadEnabled { get; private set; }

    public PluginManager(
        string pluginsDirectory,
        XenonConfig config,
        HookManager hooks,
        PermissionManager permissions,
        ConfigManager configs,
        LangManager lang,
        ScriptSecurityScanner security,
        MainThreadDispatcher? mainThread = null,
        DataManager? data = null,
        XenonLogger? logger = null,
        CommandRouter? commandRouter = null)
    {
        _pluginsDirectory = pluginsDirectory;
        _dependenciesDirectory = Path.Combine(pluginsDirectory, config.DependenciesFolder);
        _config = config;
        _hooks = hooks;
        _permissions = permissions;
        _configs = configs;
        _lang = lang;
        _security = security;
        _mainThread = mainThread ?? new MainThreadDispatcher();
        _data = data ?? new DataManager(Path.Combine(Path.GetDirectoryName(pluginsDirectory) ?? pluginsDirectory, config.DataFolder));
        _logger = logger ?? new XenonLogger(Path.Combine(Path.GetDirectoryName(pluginsDirectory) ?? pluginsDirectory, "logs"));
        _commandRouter = commandRouter ?? new CommandRouter();

        _configs.OnConfigFileChanged += OnConfigFileChanged;

        Directory.CreateDirectory(_pluginsDirectory);
        Directory.CreateDirectory(_dependenciesDirectory);
        SetHotReload(config.HotReloadEnabled);
    }

    public void SetHotReload(bool enabled)
    {
        HotReloadEnabled = enabled;
        if (enabled && _watcher is null)
        {
            _watcher = new FileSystemWatcher(_pluginsDirectory, "*.cs")
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                EnableRaisingEvents = true
            };
            _watcher.Changed += OnPluginFileChanged;
            _watcher.Created += OnPluginFileChanged;
            _watcher.Deleted += OnPluginFileDeleted;
            _watcher.Renamed += OnPluginFileRenamed;

            _depWatcher = new FileSystemWatcher(_dependenciesDirectory, "*.dll")
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.CreationTime,
                EnableRaisingEvents = true
            };
            _depWatcher.Changed += OnDependencyChanged;
            _depWatcher.Created += OnDependencyChanged;
            _depWatcher.Deleted += OnDependencyChanged;
            _depWatcher.Renamed += OnDependencyChanged;
        }
        else if (!enabled && _watcher is not null)
        {
            _watcher.EnableRaisingEvents = false;
            _watcher.Dispose();
            _watcher = null;

            if (_depWatcher is not null)
            {
                _depWatcher.EnableRaisingEvents = false;
                _depWatcher.Dispose();
                _depWatcher = null;
            }
        }
    }

    public void LoadAll()
    {
        foreach (var file in Directory.GetFiles(_pluginsDirectory, "*.cs"))
        {
            LoadPluginFile(file);
        }
    }

    public bool LoadPlugin(string name)
    {
        var path = Path.Combine(_pluginsDirectory, name.EndsWith(".cs", StringComparison.OrdinalIgnoreCase)
            ? name
            : $"{name}.cs");

        if (!File.Exists(path))
            return false;

        return LoadPluginFile(path);
    }

    public bool LoadPluginFile(string filePath)
    {
        lock (_reloadLock)
        {
            return LoadPluginFileInternal(filePath);
        }
    }

    private bool LoadPluginFileInternal(string filePath)
    {
        var name = Path.GetFileNameWithoutExtension(filePath);
        var sw = Stopwatch.StartNew();

        UnloadPlugin(name);

        var info = new PluginInfo
        {
            Name = name,
            FilePath = filePath,
            Status = PluginStatus.Compiling
        };

        var entry = new LoadedPluginEntry { Info = info };
        lock (_lock)
        {
            _plugins[name] = entry;
        }

        try
        {
            var source = File.ReadAllText(filePath);
            var isSandboxed = _config.SandboxMode || _config.SandboxedPlugins.Contains(name);

            var scan = ScriptSecurityScanner.ScanSource(source);
            if (scan.HasWarnings && !_security.IsApproved(name, scan.FileHash))
            {
                Console.WriteLine($"[Xenon] [SECURITY WARNING] '{name}' uses potentially risky APIs:");
                foreach (var finding in scan.Findings)
                    Console.WriteLine($"  - {finding}");

                _hooks.CallHook("OnSecurityWarning", name, scan.Findings);

                if (_config.RequireExplicitApproval)
                {
                    info.Status = PluginStatus.Error;
                    info.ErrorMessage = $"Pending security approval ({string.Join("; ", scan.Findings)}). Run 'xen approve {name}' to allow.";
                    return false;
                }

                _security.MarkApproved(name, scan.FileHash);
            }

            var compileResult = RoslynCompiler.CompileFile(
                filePath,
                sandboxMode: isSandboxed,
                dependenciesDirectory: isSandboxed ? null : _dependenciesDirectory);

            if (!compileResult.Success || compileResult.AssemblyBytes is null)
            {
                info.Status = PluginStatus.Error;
                info.ErrorMessage = string.Join(Environment.NewLine, compileResult.Diagnostics);
                Console.Error.WriteLine($"[Xenon] Failed to compile '{name}':\n{info.ErrorMessage}");
                return false;
            }

            var loadContext = new PluginLoadContext(name, isSandboxed ? null : _dependenciesDirectory);
            using var ms = new MemoryStream(compileResult.AssemblyBytes);
            var assembly = loadContext.LoadFromStream(ms);

            var pluginType = assembly.GetTypes()
                .FirstOrDefault(t => !t.IsAbstract && typeof(Plugin).IsAssignableFrom(t));

            if (pluginType is null)
            {
                loadContext.Unload();
                info.Status = PluginStatus.Error;
                info.ErrorMessage = "No concrete class inheriting from Xenon.Runtime.Plugins.Plugin was found.";
                return false;
            }

            if (Activator.CreateInstance(pluginType) is not Plugin plugin)
            {
                loadContext.Unload();
                info.Status = PluginStatus.Error;
                info.ErrorMessage = $"Failed to instantiate '{pluginType.FullName}'.";
                return false;
            }

            plugin.AttachServices(_permissions, _configs, _lang, _mainThread, _data, _logger, _hooks);
            SetPluginInstanceMembers(plugin, plugin);
            plugin.InitializeConfig();
            ResolvePluginReferences(plugin);
            plugin.Init();
            plugin.IsLoaded = true;

            _hooks.RegisterPlugin(plugin);
            _commandRouter.RegisterPlugin(plugin);

            sw.Stop();
            info.Title = plugin.Title;
            info.Author = plugin.Author;
            info.Version = plugin.Version;
            info.Description = plugin.Description;
            info.Status = PluginStatus.Loaded;
            info.LoadTime = sw.Elapsed;

            entry.Instance = plugin;
            entry.LoadContext = loadContext;

            plugin.Loaded();
            Console.WriteLine($"[Xenon] Loaded plugin '{info.Title}' v{info.Version} by {info.Author} ({sw.ElapsedMilliseconds}ms)");
            return true;
        }
        catch (Exception ex)
        {
            sw.Stop();
            info.Status = PluginStatus.Error;
            info.ErrorMessage = ex.Message;
            Console.Error.WriteLine($"[Xenon] Error loading plugin '{name}': {ex.Message}");
            return false;
        }
    }

    public bool UnloadPlugin(string name)
    {
        LoadedPluginEntry? entry;
        lock (_lock)
        {
            if (!_plugins.TryGetValue(name, out entry))
                return false;
        }

        if (entry.Instance is not null)
        {
            try
            {
                entry.Instance.IsLoaded = false;
                _hooks.UnregisterPlugin(entry.Instance);
                _commandRouter.UnregisterPlugin(entry.Instance);
                entry.Instance.Unload();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[Xenon] Error unloading plugin '{name}': {ex.Message}");
            }
            finally
            {
                SetPluginInstanceMembers(entry.Instance, null);
            }

            entry.Instance = null;
        }

        entry.LoadContext?.Unload();
        entry.LoadContext = null;
        entry.Info.Status = PluginStatus.Unloaded;
        return true;
    }

    public bool ReloadPlugin(string name)
    {
        UnloadPlugin(name);
        return LoadPlugin(name);
    }

    public void SubscribeToHook(string hook, Plugin plugin) => _hooks.Subscribe(plugin, hook);
    public void UnsubscribeToHook(string hook, Plugin plugin) => _hooks.Unsubscribe(plugin, hook);

    public void UnloadAll()
    {
        string[] names;
        lock (_lock)
        {
            names = _plugins.Keys.ToArray();
        }

        foreach (var name in names)
        {
            UnloadPlugin(name);
        }
    }

    public IReadOnlyList<PluginInfo> GetPlugins()
    {
        lock (_lock)
        {
            return _plugins.Values.Select(e => e.Info).OrderBy(p => p.Name).ToArray();
        }
    }

    public Plugin? GetPlugin(string name)
    {
        lock (_lock)
        {
            return _plugins.TryGetValue(name, out var entry) ? entry.Instance : null;
        }
    }

    private void ResolvePluginReferences(Plugin plugin)
    {
        var fields = plugin.GetType().GetFields(
            System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic);

        foreach (var field in fields)
        {
            var attr = field.GetCustomAttributes(typeof(Oxide.Core.Plugins.PluginReferenceAttribute), true)
                .OfType<Oxide.Core.Plugins.PluginReferenceAttribute>()
                .FirstOrDefault();
            if (attr is null) continue;

            var targetName = attr.Name ?? field.Name;
            var target = GetPlugin(targetName);
            if (target is not null && field.FieldType.IsInstanceOfType(target))
            {
                field.SetValue(plugin, target);
            }
        }
    }

    internal static void SetPluginInstanceMembers(Plugin plugin, Plugin? value)
    {
        var type = plugin.GetType();
        const System.Reflection.BindingFlags flags =
            System.Reflection.BindingFlags.Static |
            System.Reflection.BindingFlags.Public |
            System.Reflection.BindingFlags.NonPublic;

        foreach (var field in type.GetFields(flags))
        {
            if (!field.IsDefined(typeof(PluginInstanceAttribute), inherit: false))
                continue;
            if (field.FieldType.IsAssignableFrom(type))
                field.SetValue(null, value);
        }

        foreach (var prop in type.GetProperties(flags))
        {
            if (!prop.IsDefined(typeof(PluginInstanceAttribute), inherit: false) || !prop.CanWrite)
                continue;
            if (prop.PropertyType.IsAssignableFrom(type))
                prop.SetValue(null, value);
        }
    }

    private void OnPluginFileChanged(object sender, FileSystemEventArgs e)
    {
        if (!HotReloadEnabled) return;

        lock (_lastReload)
        {
            var now = DateTime.UtcNow;
            if (_lastReload.TryGetValue(e.FullPath, out var last) && now - last < DebounceWindow)
                return;
            _lastReload[e.FullPath] = now;
        }

        Console.WriteLine($"[Xenon] Hot-reloading '{Path.GetFileName(e.FullPath)}'...");
        LoadPluginFile(e.FullPath);
    }

    private void OnPluginFileDeleted(object sender, FileSystemEventArgs e)
    {
        if (!HotReloadEnabled) return;
        var name = Path.GetFileNameWithoutExtension(e.FullPath);
        Console.WriteLine($"[Xenon] Plugin file removed, unloading '{name}'...");
        UnloadPlugin(name);
    }

    private void OnPluginFileRenamed(object sender, RenamedEventArgs e)
    {
        if (!HotReloadEnabled) return;
        var oldName = Path.GetFileNameWithoutExtension(e.OldFullPath);
        UnloadPlugin(oldName);
        LoadPluginFile(e.FullPath);
    }

    private void OnDependencyChanged(object sender, FileSystemEventArgs e)
    {
        if (!HotReloadEnabled) return;

        lock (_lastReload)
        {
            var now = DateTime.UtcNow;
            if (_lastReload.TryGetValue(e.FullPath, out var last) && now - last < DebounceWindow)
                return;
            _lastReload[e.FullPath] = now;
        }

        Console.WriteLine($"[Xenon] Dependency '{Path.GetFileName(e.FullPath)}' {e.ChangeType}; reloading non-sandboxed plugins...");

        string[] toReload;
        lock (_lock)
        {
            toReload = _plugins.Values
                .Where(p => !_config.SandboxMode && !_config.SandboxedPlugins.Contains(p.Info.Name))
                .Select(p => p.Info.FilePath)
                .Where(File.Exists)
                .ToArray();
        }

        foreach (var path in toReload)
        {
            UnloadPlugin(Path.GetFileNameWithoutExtension(path));
        }

        GC.Collect();
        GC.WaitForPendingFinalizers();

        foreach (var path in toReload)
        {
            LoadPluginFile(path);
        }
    }

    private void OnConfigFileChanged(string pluginName)
    {
        var plugin = GetPlugin(pluginName);
        if (plugin is null || !plugin.IsLoaded)
            return;

        _mainThread.Enqueue(() =>
        {
            if (plugin.IsLoaded)
            {
                plugin.ReloadConfigInternal();
                plugin.Log("Configuration reloaded from disk.");
            }
        });
    }

    public void Dispose()
    {
        _configs.OnConfigFileChanged -= OnConfigFileChanged;
        SetHotReload(false);
        UnloadAll();
    }
}
