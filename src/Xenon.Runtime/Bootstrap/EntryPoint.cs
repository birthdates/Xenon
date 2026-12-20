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
        if (hookName.Length is 12 or 15 &&
            (hookName == "OnPlayerChat" || hookName == "OnServerCommand"))
        {
            return true;
        }
        return _core.Hooks.HasHook(hookName);
    }

    public static object? CallHook(string hookName, params object?[] args)
    {
        if (_core is null) return null;

        if (hookName.Length == 12 && hookName == "OnPlayerChat" &&
            args.Length >= 2 && args[1] is string msg && msg.Length > 1 && msg[0] == '/')
        {
            var parts = msg.Substring(1).Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 0)
            {
                string[] cmdArgs;
                if (parts.Length == 1)
                {
                    cmdArgs = Array.Empty<string>();
                }
                else
                {
                    cmdArgs = new string[parts.Length - 1];
                    Array.Copy(parts, 1, cmdArgs, 0, cmdArgs.Length);
                }

                if (_core.CommandRouter.DispatchChatCommand(args[0], parts[0], cmdArgs))
                    return true;
            }
        }
        else if (hookName.Length == 15 && hookName == "OnServerCommand" &&
                 args.Length >= 1 && args[0] is string cmdLine)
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
