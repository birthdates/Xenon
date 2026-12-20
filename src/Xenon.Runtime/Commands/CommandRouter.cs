using System.Collections.Concurrent;
using System.Reflection;
using Oxide.Plugins;
using Xenon.Runtime.Plugins;

namespace Xenon.Runtime.Commands;

internal sealed class RegisteredCommand
{
    public required Plugin Plugin { get; init; }
    public required MethodInfo Method { get; init; }
    public required int ParamCount { get; init; }
}

public sealed class CommandRouter
{
    private readonly ConcurrentDictionary<string, RegisteredCommand> _chatCommands = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<string, RegisteredCommand> _consoleCommands = new(StringComparer.OrdinalIgnoreCase);

    public void RegisterPlugin(Plugin plugin)
    {
        var methods = plugin.GetType().GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        foreach (var method in methods)
        {
            var entry = new RegisteredCommand
            {
                Plugin = plugin,
                Method = method,
                ParamCount = method.GetParameters().Length
            };

            foreach (var attr in method.GetCustomAttributes<ChatCommandAttribute>())
            {
                _chatCommands[attr.Command] = entry;
            }

            foreach (var attr in method.GetCustomAttributes<ConsoleCommandAttribute>())
            {
                _consoleCommands[attr.Command] = entry;
            }

            foreach (var attr in method.GetCustomAttributes<CommandAttribute>())
            {
                foreach (var cmd in attr.Commands)
                {
                    _chatCommands[cmd] = entry;
                    _consoleCommands[cmd] = entry;
                }
            }
        }
    }

    public void UnregisterPlugin(Plugin plugin)
    {
        foreach (var kvp in _chatCommands)
        {
            if (ReferenceEquals(kvp.Value.Plugin, plugin))
                _chatCommands.TryRemove(kvp.Key, out _);
        }

        foreach (var kvp in _consoleCommands)
        {
            if (ReferenceEquals(kvp.Value.Plugin, plugin))
                _consoleCommands.TryRemove(kvp.Key, out _);
        }
    }

    public void RegisterChatCommand(string command, Plugin plugin, string methodName)
    {
        var method = plugin.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (method is null) return;
        _chatCommands[command] = new RegisteredCommand
        {
            Plugin = plugin,
            Method = method,
            ParamCount = method.GetParameters().Length
        };
    }

    public void RegisterConsoleCommand(string command, Plugin plugin, string methodName)
    {
        var method = plugin.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (method is null) return;
        _consoleCommands[command] = new RegisteredCommand
        {
            Plugin = plugin,
            Method = method,
            ParamCount = method.GetParameters().Length
        };
    }

    public bool DispatchChatCommand(object? player, string command, string[] args) =>
        _chatCommands.TryGetValue(command, out var entry) && Invoke(entry, player, command, args);

    public bool DispatchConsoleCommand(object? arg, string command, string[] args) =>
        _consoleCommands.TryGetValue(command, out var entry) && Invoke(entry, arg, command, args);

    private static bool Invoke(RegisteredCommand entry, object? sender, string command, string[] args)
    {
        if (!entry.Plugin.IsLoaded)
            return false;

        try
        {
            object?[] invokeArgs = entry.ParamCount switch
            {
                0 => Array.Empty<object?>(),
                1 => new[] { sender },
                2 => new[] { sender, command },
                _ => new object?[] { sender, command, args }
            };
            entry.Method.Invoke(entry.Plugin, invokeArgs);
            return true;
        }
        catch (Exception ex)
        {
            var inner = ex is TargetInvocationException tie && tie.InnerException is not null ? tie.InnerException : ex;
            entry.Plugin.LogError($"Command '{command}' error: {inner.Message}");
            return false;
        }
    }
}
