using System.Text;

namespace Xenon.Runtime.Core;

public sealed class XenCommandHandler
{
    private readonly XenonCore _core;

    public XenCommandHandler(XenonCore core)
    {
        _core = core;
    }

    public string Execute(string commandLine)
    {
        var parts = commandLine.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0)
            return GetHelp();

        // Allow optional leading "xen"
        var index = parts[0].Equals("xen", StringComparison.OrdinalIgnoreCase) ? 1 : 0;
        if (index >= parts.Length)
            return GetHelp();

        var sub = parts[index].ToLowerInvariant();
        var args = parts.Skip(index + 1).ToArray();

        return sub switch
        {
            "plugins" => HandlePlugins(),
            "load" => HandleLoad(args),
            "unload" => HandleUnload(args),
            "reload" => HandleReload(args),
            "hotreload" => HandleHotReload(args),
            "profiler" => HandleProfiler(args),
            "sandbox" => HandleSandbox(args),
            "approve" => HandleApprove(args),
            "hooks" => HandleHooks(),
            "stats" => HandleStats(args),
            "group" => HandleGroup(args),
            "usergroup" => HandleUserGroup(args),
            "grant" => HandleGrant(args),
            "revoke" => HandleRevoke(args),
            _ => GetHelp()
        };
    }

    private string HandlePlugins()
    {
        var list = _core.Plugins.GetPlugins();
        if (list.Count == 0)
            return "[Xenon] No plugins found.";

        var sb = new StringBuilder();
        sb.AppendLine($"Listing {list.Count} plugin(s):");
        foreach (var p in list)
        {
            var metrics = _core.Hooks.GetMetrics(p.Name);
            var totalCalls = metrics.Sum(m => m.CallCount);
            var maxMs = metrics.Count > 0 ? metrics.Max(m => m.MaxMs) : 0;
            var tripped = metrics.Any(m => m.CircuitTripped);
            var statusTag = tripped ? $"{p.Status}/TRIPPED" : p.Status.ToString();
            var line = $"  [{statusTag}] {p.Name} v{p.Version} by {p.Author} (load: {p.LoadTime.TotalMilliseconds:F0}ms, calls: {totalCalls}, max: {maxMs:F2}ms)";
            if (!string.IsNullOrEmpty(p.ErrorMessage))
                line += $"\n      Error: {p.ErrorMessage}";
            sb.AppendLine(line);
        }
        return sb.ToString().TrimEnd();
    }

    private string HandleLoad(string[] args)
    {
        if (args.Length == 0) return "Usage: xen load <pluginName>";
        return _core.Plugins.LoadPlugin(args[0])
            ? $"Loaded plugin '{args[0]}'."
            : $"Failed to load plugin '{args[0]}'.";
    }

    private string HandleUnload(string[] args)
    {
        if (args.Length == 0) return "Usage: xen unload <pluginName>";
        return _core.Plugins.UnloadPlugin(args[0])
            ? $"Unloaded plugin '{args[0]}'."
            : $"Plugin '{args[0]}' is not loaded.";
    }

    private string HandleReload(string[] args)
    {
        if (args.Length == 0) return "Usage: xen reload <pluginName>";
        return _core.Plugins.ReloadPlugin(args[0])
            ? $"Reloaded plugin '{args[0]}'."
            : $"Failed to reload plugin '{args[0]}'.";
    }

    private string HandleHotReload(string[] args)
    {
        if (args.Length == 0)
            return $"Hot-reload is currently {(_core.Plugins.HotReloadEnabled ? "ON" : "OFF")}.";

        var on = args[0].Equals("on", StringComparison.OrdinalIgnoreCase) ||
                 args[0].Equals("true", StringComparison.OrdinalIgnoreCase);
        _core.Config.HotReloadEnabled = on;
        _core.SaveConfig();
        _core.Plugins.SetHotReload(on);
        return $"Hot-reload set to {(on ? "ON" : "OFF")}.";
    }

    private string HandleProfiler(string[] args)
    {
        if (args.Length > 0)
        {
            if (args[0].Equals("on", StringComparison.OrdinalIgnoreCase))
            {
                _core.SetProfiler(true);
                return "[Xenon] Profiler enabled.";
            }
            if (args[0].Equals("off", StringComparison.OrdinalIgnoreCase))
            {
                _core.SetProfiler(false);
                return "[Xenon] Profiler disabled.";
            }
        }

        var minutes = 5;
        if (args.Length >= 2 && args[0].Equals("report", StringComparison.OrdinalIgnoreCase) && int.TryParse(args[1], out var m1))
            minutes = Math.Clamp(m1, 1, 60);
        else if (args.Length >= 1 && int.TryParse(args[0], out var m2))
            minutes = Math.Clamp(m2, 1, 60);

        var sb = new StringBuilder();
        sb.AppendLine($"=== Xenon Profiler (enabled: {(_core.Config.ProfilerEnabled ? "ON" : "OFF")}) ===");
        sb.AppendLine($"{"Plugin",-20} | {"Hook",-28} | {"Calls",8} | {"Avg(ms)",8} | {"Low(ms)",8} | {"High(ms)",8} | {"AllocAvg",9}");
        sb.AppendLine(new string('-', 104));

        var metrics = _core.Hooks.GetMetrics();
        foreach (var m in metrics)
        {
            var pName = m.PluginName.Length > 20 ? m.PluginName[..20] : m.PluginName;
            var hName = m.HookName.Length > 28 ? m.HookName[..28] : m.HookName;
            sb.AppendLine($"{pName,-20} | {hName,-28} | {m.CallCount,8} | {m.AvgMs,8:F3} | {m.MinMs,8:F3} | {m.MaxMs,8:F3} | {m.AvgAllocBytes,8:F0}B");
        }

        sb.AppendLine(new string('-', 104));
        var mt = _core.MainThread;
        sb.AppendLine($"{"Scheduler",-20} | {"MainThreadDispatcher",-28} | {mt.ExecutedCount,8} | {mt.AvgMs,8:F3} | {mt.MinMs,8:F3} | {mt.MaxMs,8:F3} | {"pend:" + mt.PendingCount,9}");

        var (avgTps, lowTps, highTps, samples) = _core.GetTpsSummary(minutes);
        sb.AppendLine($"Server TPS (past {minutes}m, {samples}s sampled): Avg={avgTps:F1} TPS | Low={lowTps} TPS | High={highTps} TPS");
        return sb.ToString().TrimEnd();
    }

    private string HandleSandbox(string[] args)
    {
        if (args.Length == 0)
            return $"Sandbox mode is {(_core.Config.SandboxMode ? "ON" : "OFF")}. Sandboxed plugins: [{string.Join(", ", _core.Config.SandboxedPlugins)}]";

        if (args[0].Equals("on", StringComparison.OrdinalIgnoreCase) || args[0].Equals("off", StringComparison.OrdinalIgnoreCase))
        {
            var on = args[0].Equals("on", StringComparison.OrdinalIgnoreCase);
            _core.Config.SandboxMode = on;
            _core.SaveConfig();
            return $"Global sandbox mode set to {(on ? "ON" : "OFF")}.";
        }

        var pluginName = args[0];
        if (args.Length >= 2 && args[1].Equals("off", StringComparison.OrdinalIgnoreCase))
        {
            _core.Config.SandboxedPlugins.Remove(pluginName);
            _core.SaveConfig();
            return $"Removed '{pluginName}' from sandbox mode. Reload to apply.";
        }

        _core.Config.SandboxedPlugins.Add(pluginName);
        _core.SaveConfig();
        return $"Added '{pluginName}' to sandbox mode. Reload to apply.";
    }

    private string HandleApprove(string[] args)
    {
        if (args.Length == 0) return "Usage: xen approve <pluginName>";
        var name = args[0];
        var path = Path.Combine(_core.RootDirectory, _core.Config.PluginsFolder, $"{name}.cs");
        if (!File.Exists(path))
            return $"Plugin script not found: {path}";

        var scan = Xenon.Runtime.Security.ScriptSecurityScanner.ScanSource(File.ReadAllText(path));
        _core.Security.MarkApproved(name, scan.FileHash);
        return _core.Plugins.LoadPlugin(name)
            ? $"Approved and loaded '{name}'."
            : $"Approved '{name}', but load failed.";
    }

    private string HandleHooks()
    {
        var hooks = _core.Hooks.GetRegisteredHookNames();
        return hooks.Count == 0
            ? "No active hooks registered."
            : $"Active hooks ({hooks.Count}): {string.Join(", ", hooks)}";
    }

    private string HandleStats(string[] args)
    {
        var pluginFilter = args.Length > 0 ? args[0] : null;
        var metrics = _core.Hooks.GetMetrics(pluginFilter).Take(20).ToArray();
        if (metrics.Length == 0)
            return "[Xenon] No hook metrics recorded yet.";

        var sb = new StringBuilder();
        sb.AppendLine($"Hook metrics (top {metrics.Length}):");
        foreach (var m in metrics)
        {
            var tripped = m.CircuitTripped ? " [TRIPPED]" : "";
            sb.AppendLine($"  {m.PluginName}.{m.HookName}: calls={m.CallCount}, avg={m.AvgMs:F3}ms, max={m.MaxMs:F3}ms, allocAvg={m.AvgAllocBytes:F0}B, errs={m.ErrorCount}{tripped}");
        }
        return sb.ToString().TrimEnd();
    }

    private string HandleGroup(string[] args)
    {
        if (args.Length < 1) return "Usage: xen group <add|remove|list> [name]";
        var action = args[0].ToLowerInvariant();
        return action switch
        {
            "list" => string.Join("\n", _core.Permissions.GetAllGroups()
                .Select(g => $"  {g.Key}: [{string.Join(", ", g.Value)}]")),
            "add" when args.Length >= 2 => _core.Permissions.CreateGroup(args[1])
                ? $"Created group '{args[1]}'."
                : $"Group '{args[1]}' already exists.",
            "remove" when args.Length >= 2 => _core.Permissions.RemoveGroup(args[1])
                ? $"Removed group '{args[1]}'."
                : $"Group '{args[1]}' not found.",
            _ => "Usage: xen group <add|remove|list> [name]"
        };
    }

    private string HandleUserGroup(string[] args)
    {
        if (args.Length < 3) return "Usage: xen usergroup <add|remove> <userId> <group>";
        var action = args[0].ToLowerInvariant();
        var userId = args[1];
        var group = args[2];

        return action switch
        {
            "add" => _core.Permissions.AddUserToGroup(userId, group)
                ? $"Added '{userId}' to group '{group}' (admin: {_core.Permissions.IsUserAdmin(userId)})."
                : $"Failed to add '{userId}' to group '{group}'.",
            "remove" => _core.Permissions.RemoveUserFromGroup(userId, group)
                ? $"Removed '{userId}' from group '{group}' (admin: {_core.Permissions.IsUserAdmin(userId)})."
                : $"Failed to remove '{userId}' from group '{group}'.",
            _ => "Usage: xen usergroup <add|remove> <userId> <group>"
        };
    }

    private string HandleGrant(string[] args)
    {
        if (args.Length < 2) return "Usage: xen grant <group> <permission>";
        return _core.Permissions.GrantGroupPermission(args[0], args[1])
            ? $"Granted '{args[1]}' to group '{args[0]}'."
            : $"Failed to grant '{args[1]}' to group '{args[0]}'.";
    }

    private string HandleRevoke(string[] args)
    {
        if (args.Length < 2) return "Usage: xen revoke <group> <permission>";
        return _core.Permissions.RevokeGroupPermission(args[0], args[1])
            ? $"Revoked '{args[1]}' from group '{args[0]}'."
            : $"Failed to revoke '{args[1]}' from group '{args[0]}'.";
    }

    private static string GetHelp() =>
        """
        Xenon (sel) commands:
          xen plugins
          xen load <name>
          xen unload <name>
          xen reload <name>
          xen hotreload [on|off]
          xen profiler [on|off|report [minutes]]
          xen sandbox [on|off|<plugin> [off]]
          xen approve <plugin>
          xen hooks
          xen stats [pluginName]
          xen group <add|remove|list> [name]
          xen usergroup <add|remove> <userId> <group>
          xen grant <group> <permission>
          xen revoke <group> <permission>
        """;
}
