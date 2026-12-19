using System.Globalization;
using System.Reflection;
using Xenon.Runtime.Permissions;

namespace Oxide.Core.Libraries.Covalence;

public sealed class RustPlayer : IPlayer
{
    private readonly object _basePlayer;
    private readonly PermissionManager _permissions;

    public RustPlayer(object basePlayer, PermissionManager permissions)
    {
        _basePlayer = basePlayer;
        _permissions = permissions;
    }

    public object Object => _basePlayer;
    public CommandType LastCommand { get; set; }

    public string Name
    {
        get => GetProp<string>("displayName") ?? GetField<string>("_displayName") ?? Id;
        set => SetProp("displayName", value);
    }

    public string Id => GetProp<string>("UserIDString") ?? GetField<ulong>("userID").ToString();
    public string Address => "0.0.0.0";
    public int Ping => 0;
    public CultureInfo Language => CultureInfo.InvariantCulture;
    public bool IsConnected => CallMethod<bool>("IsConnected");
    public bool IsSleeping => CallMethod<bool>("IsSleeping");
    public bool IsServer => false;
    public bool IsAdmin => CallMethod<bool>("IsAdmin") || _permissions.IsUserAdmin(Id);
    public bool IsBanned => false;
    public TimeSpan BanTimeRemaining => TimeSpan.Zero;

    public float Health
    {
        get => GetProp<float>("health");
        set => CallVoid("SetHealth", value);
    }

    public float MaxHealth
    {
        get => CallMethod<float>("MaxHealth");
        set => CallVoid("SetMaxHealth", value);
    }

    public void Ban(string reason, TimeSpan duration = default) => Kick(reason);
    public void Unban() { }
    public void Heal(float amount) => CallVoid("Heal", amount);
    public void Hurt(float amount) => CallVoid("Hurt", amount);
    public void Kick(string reason) => CallVoid("Kick", reason);
    public void Kill() => CallVoid("Kill");
    public void Rename(string name) => Name = name;
    public void Teleport(float x, float y, float z) => CallVoid("Teleport", x, y, z);
    public void Teleport(GenericPosition pos) => Teleport(pos.X, pos.Y, pos.Z);

    public void Position(out float x, out float y, out float z)
    {
        x = 0;
        y = 0;
        z = 0;
    }

    public GenericPosition Position() => new();

    public void Message(string message, string prefix, params object[] args)
    {
        var text = args.Length == 0 ? message : string.Format(message, args);
        Message(string.IsNullOrEmpty(prefix) ? text : $"{prefix} {text}");
    }

    public void Message(string message) => CallVoid("ChatMessage", message);
    public void Reply(string message, string prefix, params object[] args) => Message(message, prefix, args);
    public void Reply(string message) => Message(message);
    public void Command(string command, params object[] args) => CallVoid("SendConsoleCommand", command, args);

    public bool HasPermission(string perm) => _permissions.UserHasPermission(Id, perm);
    public void GrantPermission(string perm) { }
    public void RevokePermission(string perm) { }
    public bool BelongsToGroup(string group) => _permissions.UserHasGroup(Id, group);
    public void AddToGroup(string group) => _permissions.AddUserToGroup(Id, group);
    public void RemoveFromGroup(string group) => _permissions.RemoveUserFromGroup(Id, group);

    private T? GetProp<T>(string name)
    {
        var prop = _basePlayer.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        return prop?.GetValue(_basePlayer) is T val ? val : default;
    }

    private void SetProp(string name, object? value)
    {
        var prop = _basePlayer.GetType().GetProperty(name, BindingFlags.Public | BindingFlags.Instance);
        prop?.SetValue(_basePlayer, value);
    }

    private T? GetField<T>(string name)
    {
        var field = _basePlayer.GetType().GetField(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
        return field?.GetValue(_basePlayer) is T val ? val : default;
    }

    private T? CallMethod<T>(string name, params object[] args)
    {
        var method = _basePlayer.GetType().GetMethod(name, BindingFlags.Public | BindingFlags.Instance);
        return method?.Invoke(_basePlayer, args) is T val ? val : default;
    }

    private void CallVoid(string name, params object[] args)
    {
        var methods = _basePlayer.GetType().GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .Where(m => m.Name == name && m.GetParameters().Length == args.Length);
        methods.FirstOrDefault()?.Invoke(_basePlayer, args);
    }
}

public sealed class RustPlayerManager : IPlayerManager
{
    private readonly PermissionManager _permissions;

    public RustPlayerManager(PermissionManager permissions) => _permissions = permissions;

    public IEnumerable<IPlayer> Connected => GetPlayerList("activePlayerList");
    public IEnumerable<IPlayer> All => Connected.Concat(GetPlayerList("sleepingPlayerList"));

    public IPlayer? FindPlayerById(string id) =>
        All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));

    public IPlayer? FindPlayerByObj(object obj) =>
        obj is null ? null : new RustPlayer(obj, _permissions);

    public IPlayer? FindPlayer(string partialNameOrId)
    {
        var matches = FindPlayers(partialNameOrId).Take(2).ToArray();
        return matches.Length == 1 ? matches[0] : null;
    }

    public IEnumerable<IPlayer> FindPlayers(string partialNameOrId) =>
        All.Where(p =>
            string.Equals(p.Id, partialNameOrId, StringComparison.OrdinalIgnoreCase) ||
            p.Name.Contains(partialNameOrId, StringComparison.OrdinalIgnoreCase));

    private IEnumerable<IPlayer> GetPlayerList(string fieldOrPropName)
    {
        var gameAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase));
        var bpType = gameAsm?.GetType("BasePlayer");
        if (bpType is null) yield break;

        var raw = bpType.GetProperty(fieldOrPropName, BindingFlags.Public | BindingFlags.Static)?.GetValue(null)
                  ?? bpType.GetField(fieldOrPropName, BindingFlags.Public | BindingFlags.Static)?.GetValue(null);

        if (raw is System.Collections.IEnumerable enumerable)
        {
            foreach (var item in enumerable)
            {
                if (item is not null)
                    yield return new RustPlayer(item, _permissions);
            }
        }
    }
}
