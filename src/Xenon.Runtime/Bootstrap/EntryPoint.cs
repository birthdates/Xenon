using Xenon.Runtime.Core;

namespace Xenon.Runtime.Bootstrap;

/// <summary>
/// Static entry points called directly by IL hooks injected into Rust's Assembly-CSharp.dll.
/// </summary>
public static class EntryPoint
{
    private static XenonCore? _core;

    public static XenonCore Core => _core ??= new XenonCore();

    public static void OnStartup()
    {
        try
        {
            Core.Logger.Info("Xenon", $"Starting up (root: {Core.RootDirectory}, hot-reload: {Core.Config.HotReloadEnabled})");
            Core.Startup();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[Xenon] OnStartup fatal error: {ex}");
            try { Core.Rust.UnityLog($"[Xenon] OnStartup fatal error: {ex}", 2); } catch { }
        }
    }

    public static void OnTick()
    {
        _core?.Tick();
    }

    public static void OnShutdown()
    {
        _core?.Shutdown();
    }

    public static bool HasHook(string hookName)
    {
        if (_core is null) return false;
        if (hookName == "OnPlayerChat" || hookName == "OnServerCommand")
            return true;
        return _core.Hooks.HasHook(hookName);
    }

    public static object? CallHook(string hookName, params object?[] args)
    {
        if (_core is null) return null;

        if (hookName == "OnPlayerChat" && args.Length >= 2 && args[1] is string msg && msg.StartsWith('/'))
        {
            var parts = msg[1..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0 && _core.CommandRouter.DispatchChatCommand(args[0], parts[0], parts.Skip(1).ToArray()))
                return true;
        }
        else if (hookName == "OnServerCommand" && args.Length >= 1 && args[0] is string cmdLine)
        {
            if (cmdLine.StartsWith("xen ", StringComparison.OrdinalIgnoreCase) ||
                cmdLine.Equals("xen", StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine(_core.Commands.Execute(cmdLine));
                return true;
            }
        }

        return _core.Hooks.CallHook(hookName, args);
    }

    public static string ExecuteCommand(string commandLine)
    {
        return Core.Commands.Execute(commandLine);
    }
}
