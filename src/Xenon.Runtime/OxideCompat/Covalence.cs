using System.Globalization;

namespace Oxide.Core.Libraries.Covalence;

public enum CommandType
{
    Chat,
    Console
}

public interface IPlayer
{
    object Object { get; }
    CommandType LastCommand { get; set; }

    string Name { get; set; }
    string Id { get; }
    string Address { get; }
    int Ping { get; }
    CultureInfo Language { get; }
    bool IsConnected { get; }
    bool IsSleeping { get; }
    bool IsServer { get; }

    bool IsAdmin { get; }
    bool IsBanned { get; }
    void Ban(string reason, TimeSpan duration = default);
    TimeSpan BanTimeRemaining { get; }

    void Heal(float amount);
    float Health { get; set; }
    void Hurt(float amount);
    void Kick(string reason);
    void Kill();
    float MaxHealth { get; set; }
    void Rename(string name);
    void Teleport(float x, float y, float z);
    void Teleport(GenericPosition pos);
    void Unban();

    void Position(out float x, out float y, out float z);
    GenericPosition Position();

    void Message(string message, string prefix, params object[] args);
    void Message(string message);
    void Reply(string message, string prefix, params object[] args);
    void Reply(string message);
    void Command(string command, params object[] args);

    bool HasPermission(string perm);
    void GrantPermission(string perm);
    void RevokePermission(string perm);
    bool BelongsToGroup(string group);
    void AddToGroup(string group);
    void RemoveFromGroup(string group);
}

public class GenericPosition
{
    public float X, Y, Z;

    public GenericPosition() { }

    public GenericPosition(float x, float y, float z)
    {
        X = x;
        Y = y;
        Z = z;
    }

    public override bool Equals(object? obj)
    {
        if (obj is not GenericPosition pos) return false;
        return X.Equals(pos.X) && Y.Equals(pos.Y) && Z.Equals(pos.Z);
    }

    public static bool operator ==(GenericPosition? a, GenericPosition? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return a.X.Equals(b.X) && a.Y.Equals(b.Y) && a.Z.Equals(b.Z);
    }

    public static bool operator !=(GenericPosition? a, GenericPosition? b) => !(a == b);
    public static GenericPosition operator +(GenericPosition a, GenericPosition b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
    public static GenericPosition operator -(GenericPosition a, GenericPosition b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
    public static GenericPosition operator *(float mult, GenericPosition a) => new(a.X * mult, a.Y * mult, a.Z * mult);
    public static GenericPosition operator *(GenericPosition a, float mult) => new(a.X * mult, a.Y * mult, a.Z * mult);
    public static GenericPosition operator /(GenericPosition a, float div) => new(a.X / div, a.Y / div, a.Z / div);

    public override int GetHashCode() => X.GetHashCode() ^ (Y.GetHashCode() << 2) ^ (Z.GetHashCode() >> 2);
    public override string ToString() => $"({X}, {Y}, {Z})";
}

public interface IPlayerManager
{
    IEnumerable<IPlayer> All { get; }
    IEnumerable<IPlayer> Connected { get; }
    IPlayer? FindPlayerById(string id);
    IPlayer? FindPlayerByObj(object obj);
    IPlayer? FindPlayer(string partialNameOrId);
    IEnumerable<IPlayer> FindPlayers(string partialNameOrId);
}

public interface IServer
{
    string Name { get; set; }
    System.Net.IPAddress Address { get; }
    System.Net.IPAddress LocalAddress { get; }
    ushort Port { get; }
    string Version { get; }
    string Protocol { get; }
    CultureInfo Language { get; }
    int Players { get; }
    int MaxPlayers { get; set; }
    DateTime Time { get; set; }
    void Broadcast(string message, string prefix, params object[] args);
    void Broadcast(string message);
    void Command(string command, params object[] args);
    void Save();
}
