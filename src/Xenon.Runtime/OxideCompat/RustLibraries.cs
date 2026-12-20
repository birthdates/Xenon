using System.Reflection;
using Xenon.Runtime.Commands;
using Xenon.Runtime.Plugins;

namespace Oxide.Game.Rust.Libraries;

public sealed class Command
{
    internal static CommandRouter? Router { get; set; }

    public void AddChatCommand(string command, Plugin plugin, string callback) =>
        Router?.RegisterChatCommand(command, plugin, callback);

    public void AddConsoleCommand(string command, Plugin plugin, string callback) =>
        Router?.RegisterConsoleCommand(command, plugin, callback);
}

public sealed class Player
{
    public void Message(object? player, string? message, string? prefix = null, ulong userId = 0, params object[] args)
    {
        if (player is null || message is null) return;
        var text = args.Length == 0 ? message : string.Format(message, args);
        var full = string.IsNullOrEmpty(prefix) ? text : $"{prefix}: {text}";
        player.GetType().GetMethod("ChatMessage", BindingFlags.Public | BindingFlags.Instance)?.Invoke(player, new object[] { full });
    }

    public void Reply(object? player, string? message, string? prefix = null, ulong userId = 0, params object[] args) =>
        Message(player, message, prefix, userId, args);

    public void Command(object? player, string command, params object[] args)
    {
        if (player is null) return;
        player.GetType().GetMethod("SendConsoleCommand", BindingFlags.Public | BindingFlags.Instance)
            ?.Invoke(player, new object[] { command, args });
    }
}

public sealed class Server
{
    public void Broadcast(string? message, string? prefix = null, ulong userId = 0, params object[] args)
    {
        if (message is null) return;
        var text = args.Length == 0 ? message : string.Format(message, args);
        var full = string.IsNullOrEmpty(prefix) ? text : $"{prefix}: {text}";

        var gameAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase));
        var chatType = gameAsm?.GetType("ConVar.Chat");
        var broadcast = chatType?.GetMethod("Broadcast", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(string), typeof(string), typeof(string), typeof(ulong) }, null);
        if (broadcast is not null)
        {
            broadcast.Invoke(null, new object[] { full, prefix ?? "SERVER", "#eee", userId });
            return;
        }
        Console.WriteLine($"[Xenon] [Broadcast] {full}");
    }

    public void Command(string command, params object[] args)
    {
        var gameAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase));
        var consoleType = gameAsm?.GetType("ConsoleSystem");
        var runMethod = consoleType?.GetMethods(BindingFlags.Public | BindingFlags.Static)
            .FirstOrDefault(m => m.Name == "Run");
        if (runMethod is null) return;

        var full = args.Length == 0 ? command : $"{command} {string.Join(" ", args)}";
        var optionType = consoleType!.GetNestedType("Option", BindingFlags.Public | BindingFlags.NonPublic);
        var serverOpt = optionType?.GetProperty("Server", BindingFlags.Public | BindingFlags.Static)?.GetValue(null);
        if (serverOpt is not null && runMethod.GetParameters().Length >= 2)
        {
            runMethod.Invoke(null, new[] { serverOpt, full, Array.Empty<object>() });
        }
    }
}

public sealed class Rust
{
    internal readonly Player Player = new();
    internal readonly Server Server = new();

    public BindingFlags PrivateBindingFlag() =>
        BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static | BindingFlags.Instance;

    public string QuoteSafe(string str) => $"\"{str.Replace("\"", "\\\"")}\"";

    public void BroadcastChat(string name, string? message = null, string userId = "0") =>
        Server.Broadcast(message, name, ulong.TryParse(userId, out var id) ? id : 0UL);

    public void SendChatMessage(object? player, string name, string? message = null, string userId = "0") =>
        Player.Message(player, message, name, ulong.TryParse(userId, out var id) ? id : 0UL);

    public void RunClientCommand(object? player, string command, params object[] args) =>
        Player.Command(player, command, args);

    public void RunServerCommand(string command, params object[] args) =>
        Server.Command(command, args);
}
