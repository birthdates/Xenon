using System.Collections.Concurrent;
using System.Text.Json;
using Xenon.Runtime.Storage;

namespace Xenon.Runtime.Permissions;

public sealed class PermissionData
{
    public Dictionary<string, HashSet<string>> Groups { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public Dictionary<string, HashSet<string>> UserGroups { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}

public sealed class PermissionManager
{
    public const string AdminPermission = "admin";

    private readonly string _filePath;
    private readonly PermissionData _data;
    private readonly object _lock = new();
    private readonly ConcurrentDictionary<string, bool> _permCache = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Callback invoked whenever a user's effective "admin" status changes.
    /// Wire this to Rust's server player admin flag so members of groups with "admin" can noclip.
    /// </summary>
    public Action<string, bool>? OnAdminStatusChanged { get; set; }

    public PermissionManager(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "permissions.json");
        _data = Load();

        // Ensure default groups exist
        CreateGroup("default");
        CreateGroup("admin");
        GrantGroupPermission("admin", AdminPermission);
    }

    public bool CreateGroup(string group)
    {
        lock (_lock)
        {
            if (_data.Groups.ContainsKey(group))
                return false;

            _data.Groups[group] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Save();
            return true;
        }
    }

    public bool RemoveGroup(string group)
    {
        List<string> affectedUsers;
        lock (_lock)
        {
            if (!_data.Groups.Remove(group))
                return false;

            affectedUsers = new List<string>();
            foreach (var (userId, groups) in _data.UserGroups)
            {
                if (groups.Remove(group))
                    affectedUsers.Add(userId);
            }
            Save();
        }

        foreach (var userId in affectedUsers)
            SyncAdminFlag(userId);

        return true;
    }

    public bool GroupExists(string group)
    {
        lock (_lock)
        {
            return _data.Groups.ContainsKey(group);
        }
    }

    public bool GrantGroupPermission(string group, string permission)
    {
        List<string> affectedUsers;
        lock (_lock)
        {
            if (!_data.Groups.TryGetValue(group, out var perms))
                return false;

            if (!perms.Add(permission))
                return false;

            Save();
            affectedUsers = string.Equals(permission, AdminPermission, StringComparison.OrdinalIgnoreCase)
                ? _data.UserGroups.Where(u => u.Value.Contains(group)).Select(u => u.Key).ToList()
                : new List<string>();
        }

        foreach (var userId in affectedUsers)
            SyncAdminFlag(userId);

        return true;
    }

    public bool RevokeGroupPermission(string group, string permission)
    {
        List<string> affectedUsers;
        lock (_lock)
        {
            if (!_data.Groups.TryGetValue(group, out var perms))
                return false;

            if (!perms.Remove(permission))
                return false;

            Save();
            affectedUsers = string.Equals(permission, AdminPermission, StringComparison.OrdinalIgnoreCase)
                ? _data.UserGroups.Where(u => u.Value.Contains(group)).Select(u => u.Key).ToList()
                : new List<string>();
        }

        foreach (var userId in affectedUsers)
            SyncAdminFlag(userId);

        return true;
    }

    public bool AddUserToGroup(string userId, string group)
    {
        lock (_lock)
        {
            if (!_data.Groups.ContainsKey(group))
                return false;

            if (!_data.UserGroups.TryGetValue(userId, out var groups))
            {
                groups = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                _data.UserGroups[userId] = groups;
            }

            if (!groups.Add(group))
                return false;

            Save();
        }

        SyncAdminFlag(userId);
        return true;
    }

    public bool RemoveUserFromGroup(string userId, string group)
    {
        lock (_lock)
        {
            if (!_data.UserGroups.TryGetValue(userId, out var groups) || !groups.Remove(group))
                return false;

            Save();
        }

        SyncAdminFlag(userId);
        return true;
    }

    public bool UserHasGroup(string userId, string group)
    {
        lock (_lock)
        {
            return _data.UserGroups.TryGetValue(userId, out var groups) && groups.Contains(group);
        }
    }

    public bool GroupHasPermission(string group, string permission)
    {
        lock (_lock)
        {
            return _data.Groups.TryGetValue(group, out var perms) &&
                   (perms.Contains(permission) || perms.Contains("*"));
        }
    }

    public bool UserHasPermission(string userId, string permission)
    {
        var cacheKey = $"{userId}\0{permission}";
        if (_permCache.TryGetValue(cacheKey, out var cached))
            return cached;

        bool result;
        lock (_lock)
        {
            result = false;
            if (_data.UserGroups.TryGetValue(userId, out var groups))
            {
                foreach (var group in groups)
                {
                    if (_data.Groups.TryGetValue(group, out var perms) &&
                        (perms.Contains(permission) || perms.Contains("*")))
                    {
                        result = true;
                        break;
                    }
                }
            }
        }

        _permCache[cacheKey] = result;
        return result;
    }

    public bool IsUserAdmin(string userId) => UserHasPermission(userId, AdminPermission);

    public IReadOnlyDictionary<string, IReadOnlyCollection<string>> GetAllGroups()
    {
        lock (_lock)
        {
            return _data.Groups.ToDictionary(
                kvp => kvp.Key,
                kvp => (IReadOnlyCollection<string>)kvp.Value.ToArray(),
                StringComparer.OrdinalIgnoreCase);
        }
    }

    public IReadOnlyCollection<string> GetUserGroups(string userId)
    {
        lock (_lock)
        {
            return _data.UserGroups.TryGetValue(userId, out var groups)
                ? groups.ToArray()
                : Array.Empty<string>();
        }
    }

    private void SyncAdminFlag(string userId)
    {
        var isAdmin = IsUserAdmin(userId);
        OnAdminStatusChanged?.Invoke(userId, isAdmin);
    }

    private PermissionData Load()
    {
        if (!File.Exists(_filePath))
            return new PermissionData();

        try
        {
            var json = File.ReadAllText(_filePath);
            var loaded = JsonSerializer.Deserialize<PermissionData>(json, JsonOptions);
            return loaded ?? new PermissionData();
        }
        catch
        {
            return new PermissionData();
        }
    }

    private void Save()
    {
        _permCache.Clear();
        var json = JsonSerializer.Serialize(_data, JsonOptions);
        BackgroundFileWriter.EnqueueWrite(_filePath, json);
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };
}
