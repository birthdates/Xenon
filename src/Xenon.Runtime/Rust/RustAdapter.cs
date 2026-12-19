using System.Reflection;

namespace Xenon.Runtime.Rust;

/// <summary>
/// Runtime-safe bindings to Rust's Assembly-CSharp types (BasePlayer, PlayerFlags, etc.)
/// so Xenon.Runtime compiles standalone and binds automatically inside RustDedicated.
/// </summary>
public sealed class RustAdapter
{
    private Type? _basePlayerType;
    private MethodInfo? _findByIdMethod;
    private MethodInfo? _setPlayerFlagMethod;
    private object? _isAdminFlagValue;
    private MethodInfo? _unityDebugLog;
    private MethodInfo? _unityDebugLogWarning;
    private MethodInfo? _unityDebugLogError;
    private bool _resolved;

    public void EnsureResolved()
    {
        if (_resolved) return;
        _resolved = true;

        var unityCore = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "UnityEngine.CoreModule", StringComparison.OrdinalIgnoreCase));
        var debugType = unityCore?.GetType("UnityEngine.Debug");
        if (debugType is not null)
        {
            _unityDebugLog = debugType.GetMethod("Log", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(object) }, null);
            _unityDebugLogWarning = debugType.GetMethod("LogWarning", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(object) }, null);
            _unityDebugLogError = debugType.GetMethod("LogError", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(object) }, null);
        }

        var gameAsm = AppDomain.CurrentDomain.GetAssemblies()
            .FirstOrDefault(a => string.Equals(a.GetName().Name, "Assembly-CSharp", StringComparison.OrdinalIgnoreCase));
        if (gameAsm is null) return;

        _basePlayerType = gameAsm.GetType("BasePlayer");
        if (_basePlayerType is null) return;

        _findByIdMethod = _basePlayerType.GetMethod("FindByID", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(ulong) }, null);
        var flagsType = _basePlayerType.GetNestedType("PlayerFlags", BindingFlags.Public | BindingFlags.NonPublic);
        if (flagsType is not null && flagsType.IsEnum)
        {
            _isAdminFlagValue = Enum.Parse(flagsType, "IsAdmin");
            _setPlayerFlagMethod = _basePlayerType.GetMethod("SetPlayerFlag", BindingFlags.Public | BindingFlags.Instance, null, new[] { flagsType, typeof(bool) }, null);
        }
    }

    public bool SetPlayerAdminFlag(string userId, bool isAdmin)
    {
        EnsureResolved();
        if (_findByIdMethod is null || _setPlayerFlagMethod is null || _isAdminFlagValue is null)
            return false;

        if (!ulong.TryParse(userId, out var steamId))
            return false;

        var player = _findByIdMethod.Invoke(null, new object[] { steamId });
        if (player is null)
            return false;

        _setPlayerFlagMethod.Invoke(player, new[] { _isAdminFlagValue, isAdmin });
        return true;
    }

    public void UnityLog(string message, int level = 0)
    {
        EnsureResolved();
        var method = level switch
        {
            1 => _unityDebugLogWarning ?? _unityDebugLog,
            2 => _unityDebugLogError ?? _unityDebugLog,
            _ => _unityDebugLog
        };
        method?.Invoke(null, new object[] { message });
    }
}
