using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Xenon.Runtime.Plugins;

namespace Xenon.Runtime.Hooks;

[AttributeUsage(AttributeTargets.Method)]
public sealed class HookMethodAttribute : Attribute
{
    public string? Name { get; }

    public HookMethodAttribute(string? name = null)
    {
        Name = name;
    }
}

public sealed class HookMetrics
{
    public required string HookName { get; init; }
    public required string PluginName { get; init; }
    public long CallCount { get; set; }
    public long TotalTicks { get; set; }
    public long MinTicks { get; set; } = long.MaxValue;
    public long MaxTicks { get; set; }
    public long TotalAllocBytes { get; set; }
    public long MaxAllocBytes { get; set; }
    public int ErrorCount { get; set; }
    public int ConsecutiveErrors { get; set; }
    public bool CircuitTripped { get; set; }

    public double AvgMs => CallCount == 0 ? 0 : (TotalTicks * 1000.0 / Stopwatch.Frequency) / CallCount;
    public double MinMs => CallCount == 0 || MinTicks == long.MaxValue ? 0 : MinTicks * 1000.0 / Stopwatch.Frequency;
    public double MaxMs => MaxTicks * 1000.0 / Stopwatch.Frequency;
    public double AvgAllocBytes => CallCount == 0 ? 0 : (double)TotalAllocBytes / CallCount;
}

internal sealed class HookSubscriber
{
    public required Plugin Plugin { get; init; }
    public required string HookName { get; init; }
    public required int ParameterCount { get; init; }
    public Action<Plugin>? ZeroArgVoidInvoker { get; init; }
    public Func<Plugin, object?[], object?>? GeneralInvoker { get; init; }
    public required HookMetrics Metrics { get; init; }
}

public sealed class HookManager
{
    public int MaxConsecutiveErrors { get; set; } = 10;
    public bool ProfilingEnabled { get; set; }
    public double ProfilerSpikeThresholdMs { get; set; } = 10.0;

    // Copy-on-write immutable arrays per hook name for lock-free, zero-allocation hot-path reads
    private readonly ConcurrentDictionary<string, HookSubscriber[]> _hooks = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, int> _hookIds = new(StringComparer.Ordinal);
    private HookSubscriber[][] _hooksById = new HookSubscriber[1024][];
    private int _nextHookId;
    private readonly Dictionary<(Plugin Plugin, string HookName), List<HookSubscriber>> _unsubscribed = new();
    private readonly object _writeLock = new();

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasHook(string hookName) =>
        _hooks.TryGetValue(hookName, out var arr) && arr.Length > 0;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool HasHookId(int hookId)
    {
        var table = Volatile.Read(ref _hooksById);
        return (uint)hookId < (uint)table.Length && table[hookId] is { Length: > 0 };
    }

    public int GetOrAssignHookId(string hookName)
    {
        if (_hookIds.TryGetValue(hookName, out var id))
            return id;

        lock (_writeLock)
        {
            if (_hookIds.TryGetValue(hookName, out id))
                return id;

            id = _nextHookId++;
            if (id >= _hooksById.Length)
            {
                var grown = new HookSubscriber[_hooksById.Length * 2][];
                Array.Copy(_hooksById, grown, _hooksById.Length);
                Volatile.Write(ref _hooksById, grown);
            }
            _hookIds[hookName] = id;
            if (_hooks.TryGetValue(hookName, out var existing))
                _hooksById[id] = existing;
            return id;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void SyncHookIdSlot(string hookName, HookSubscriber[]? subscribers)
    {
        if (_hookIds.TryGetValue(hookName, out var id))
        {
            var table = Volatile.Read(ref _hooksById);
            if ((uint)id < (uint)table.Length)
                table[id] = subscribers ?? Array.Empty<HookSubscriber>();
        }
    }

    public void RegisterPlugin(Plugin plugin)
    {
        var type = plugin.GetType();
        var methods = type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

        lock (_writeLock)
        {
            foreach (var method in methods)
            {
                if (method.DeclaringType == typeof(object) ||
                    method.DeclaringType == typeof(Plugin) ||
                    (method.DeclaringType?.IsGenericType == true && method.DeclaringType.GetGenericTypeDefinition() == typeof(Plugin<>)) ||
                    method.DeclaringType == typeof(Oxide.Core.Plugins.CSharpPlugin) ||
                    method.DeclaringType == typeof(Oxide.Plugins.RustPlugin) ||
                    method.DeclaringType == typeof(Oxide.Plugins.CovalencePlugin))
                    continue;

                var xenonAttr = method.GetCustomAttribute<HookMethodAttribute>();
                var oxideAttr = method.GetCustomAttribute<Oxide.Core.Plugins.HookMethodAttribute>();
                var hookName = xenonAttr?.Name ?? oxideAttr?.Name ?? method.Name;

                if (!method.IsPublic && xenonAttr is null && oxideAttr is null)
                    continue;

                var parameters = method.GetParameters();
                Action<Plugin>? zeroArgVoid = null;
                Func<Plugin, object?[], object?>? general = null;

                if (parameters.Length == 0 && method.ReturnType == typeof(void))
                {
                    zeroArgVoid = CompileZeroArgVoid(type, method);
                }
                else
                {
                    general = CompileGeneralInvoker(type, method, parameters);
                }

                var sub = new HookSubscriber
                {
                    Plugin = plugin,
                    HookName = hookName,
                    ParameterCount = parameters.Length,
                    ZeroArgVoidInvoker = zeroArgVoid,
                    GeneralInvoker = general,
                    Metrics = new HookMetrics
                    {
                        HookName = hookName,
                        PluginName = plugin.Name
                    }
                };

                var existing = _hooks.TryGetValue(hookName, out var arr) ? arr : Array.Empty<HookSubscriber>();
                var next = new HookSubscriber[existing.Length + 1];
                Array.Copy(existing, next, existing.Length);
                next[^1] = sub;
                _hooks[hookName] = next;
                SyncHookIdSlot(hookName, next);
            }
        }
    }

    public void UnregisterPlugin(Plugin plugin)
    {
        lock (_writeLock)
        {
            foreach (var key in _hooks.Keys)
            {
                if (!_hooks.TryGetValue(key, out var arr) || arr.Length == 0)
                    continue;

                var remaining = arr.Where(s => !ReferenceEquals(s.Plugin, plugin)).ToArray();
                if (remaining.Length == 0)
                {
                    _hooks.TryRemove(key, out _);
                    SyncHookIdSlot(key, null);
                }
                else if (remaining.Length != arr.Length)
                {
                    _hooks[key] = remaining;
                    SyncHookIdSlot(key, remaining);
                }
            }

            var toRemove = _unsubscribed.Keys.Where(k => ReferenceEquals(k.Plugin, plugin)).ToArray();
            foreach (var k in toRemove)
                _unsubscribed.Remove(k);
        }
    }

    public bool Unsubscribe(Plugin plugin, string hookName)
    {
        lock (_writeLock)
        {
            if (!_hooks.TryGetValue(hookName, out var arr) || arr.Length == 0)
                return false;

            var matched = new List<HookSubscriber>();
            var remaining = new List<HookSubscriber>(arr.Length);
            for (var i = 0; i < arr.Length; i++)
            {
                if (ReferenceEquals(arr[i].Plugin, plugin))
                    matched.Add(arr[i]);
                else
                    remaining.Add(arr[i]);
            }

            if (matched.Count == 0)
                return false;

            if (remaining.Count == 0)
            {
                _hooks.TryRemove(hookName, out _);
                SyncHookIdSlot(hookName, null);
            }
            else
            {
                var next = remaining.ToArray();
                _hooks[hookName] = next;
                SyncHookIdSlot(hookName, next);
            }

            var key = (plugin, hookName);
            if (!_unsubscribed.TryGetValue(key, out var parked))
            {
                parked = new List<HookSubscriber>(matched.Count);
                _unsubscribed[key] = parked;
            }
            parked.AddRange(matched);
            return true;
        }
    }

    public bool Subscribe(Plugin plugin, string hookName)
    {
        lock (_writeLock)
        {
            var key = (plugin, hookName);
            if (!_unsubscribed.TryGetValue(key, out var parked) || parked.Count == 0)
                return false;

            _unsubscribed.Remove(key);
            var existing = _hooks.TryGetValue(hookName, out var arr) ? arr : Array.Empty<HookSubscriber>();
            var next = new HookSubscriber[existing.Length + parked.Count];
            Array.Copy(existing, next, existing.Length);
            for (var i = 0; i < parked.Count; i++)
                next[existing.Length + i] = parked[i];
            _hooks[hookName] = next;
            SyncHookIdSlot(hookName, next);
            return true;
        }
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public void CallHookFastById(int hookId)
    {
        var table = Volatile.Read(ref _hooksById);
        if ((uint)hookId >= (uint)table.Length)
            return;

        var subscribers = table[hookId];
        if (subscribers is null || subscribers.Length == 0)
            return;

        var profile = ProfilingEnabled;
        for (var i = 0; i < subscribers.Length; i++)
        {
            var sub = subscribers[i];
            if (!sub.Plugin.IsLoaded || sub.Metrics.CircuitTripped)
                continue;

            if (!profile)
            {
                try
                {
                    if (sub.ZeroArgVoidInvoker is not null)
                        sub.ZeroArgVoidInvoker(sub.Plugin);
                    else
                        sub.GeneralInvoker?.Invoke(sub.Plugin, Array.Empty<object?>());

                    sub.Metrics.ConsecutiveErrors = 0;
                }
                catch (Exception ex)
                {
                    RecordError(sub, sub.HookName, ex);
                }
                continue;
            }

#if NETCOREAPP
            var startAlloc = GC.GetAllocatedBytesForCurrentThread();
#endif
            var start = Stopwatch.GetTimestamp();
            try
            {
                if (sub.ZeroArgVoidInvoker is not null)
                    sub.ZeroArgVoidInvoker(sub.Plugin);
                else
                    sub.GeneralInvoker?.Invoke(sub.Plugin, Array.Empty<object?>());

                sub.Metrics.ConsecutiveErrors = 0;
            }
            catch (Exception ex)
            {
                RecordError(sub, sub.HookName, ex);
            }
            finally
            {
#if NETCOREAPP
                var allocDelta = Math.Max(0, GC.GetAllocatedBytesForCurrentThread() - startAlloc);
#else
                var allocDelta = 0L;
#endif
                RecordTiming(sub.Metrics, Stopwatch.GetTimestamp() - start, allocDelta);
            }
        }
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public void CallHookFast(string hookName)
    {
        if (!_hooks.TryGetValue(hookName, out var subscribers) || subscribers.Length == 0)
            return;

        var profile = ProfilingEnabled;
        for (var i = 0; i < subscribers.Length; i++)
        {
            var sub = subscribers[i];
            if (!sub.Plugin.IsLoaded || sub.Metrics.CircuitTripped)
                continue;

            if (!profile)
            {
                try
                {
                    if (sub.ZeroArgVoidInvoker is not null)
                        sub.ZeroArgVoidInvoker(sub.Plugin);
                    else
                        sub.GeneralInvoker?.Invoke(sub.Plugin, Array.Empty<object?>());

                    sub.Metrics.ConsecutiveErrors = 0;
                }
                catch (Exception ex)
                {
                    RecordError(sub, hookName, ex);
                }
                continue;
            }

#if NETCOREAPP
            var startAlloc = GC.GetAllocatedBytesForCurrentThread();
#endif
            var start = Stopwatch.GetTimestamp();
            try
            {
                if (sub.ZeroArgVoidInvoker is not null)
                    sub.ZeroArgVoidInvoker(sub.Plugin);
                else
                    sub.GeneralInvoker?.Invoke(sub.Plugin, Array.Empty<object?>());

                sub.Metrics.ConsecutiveErrors = 0;
            }
            catch (Exception ex)
            {
                RecordError(sub, hookName, ex);
            }
            finally
            {
#if NETCOREAPP
                var allocDelta = Math.Max(0, GC.GetAllocatedBytesForCurrentThread() - startAlloc);
#else
                var allocDelta = 0L;
#endif
                RecordTiming(sub.Metrics, Stopwatch.GetTimestamp() - start, allocDelta);
            }
        }
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public object? CallHook(string hookName, params object?[] args)
    {
        if (!_hooks.TryGetValue(hookName, out var subscribers) || subscribers.Length == 0)
            return null;

        object? returnValue = null;
        var profile = ProfilingEnabled;

        for (var i = 0; i < subscribers.Length; i++)
        {
            var sub = subscribers[i];
            if (!sub.Plugin.IsLoaded || sub.Metrics.CircuitTripped)
                continue;

            if (!profile)
            {
                try
                {
                    var result = sub.ZeroArgVoidInvoker is not null
                        ? InvokeZeroArg(sub)
                        : sub.GeneralInvoker?.Invoke(sub.Plugin, args);

                    sub.Metrics.ConsecutiveErrors = 0;
                    if (result is not null && returnValue is null)
                        returnValue = result;
                }
                catch (Exception ex)
                {
                    RecordError(sub, hookName, ex);
                }
                continue;
            }

#if NETCOREAPP
            var startAlloc = GC.GetAllocatedBytesForCurrentThread();
#endif
            var start = Stopwatch.GetTimestamp();
            try
            {
                var result = sub.ZeroArgVoidInvoker is not null
                    ? InvokeZeroArg(sub)
                    : sub.GeneralInvoker?.Invoke(sub.Plugin, args);

                sub.Metrics.ConsecutiveErrors = 0;
                if (result is not null && returnValue is null)
                    returnValue = result;
            }
            catch (Exception ex)
            {
                RecordError(sub, hookName, ex);
            }
            finally
            {
#if NETCOREAPP
                var allocDelta = Math.Max(0, GC.GetAllocatedBytesForCurrentThread() - startAlloc);
#else
                var allocDelta = 0L;
#endif
                RecordTiming(sub.Metrics, Stopwatch.GetTimestamp() - start, allocDelta);
            }
        }

        return returnValue;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static object? InvokeZeroArg(HookSubscriber sub)
    {
        sub.ZeroArgVoidInvoker!(sub.Plugin);
        return null;
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public object? CallHookById(int hookId, params object?[] args)
    {
        var table = Volatile.Read(ref _hooksById);
        if ((uint)hookId >= (uint)table.Length)
            return null;

        var subscribers = table[hookId];
        if (subscribers is null || subscribers.Length == 0)
            return null;

        return DispatchSubscribers(subscribers, subscribers[0].HookName, args);
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public object? CallHookFast<T1>(string hookName, T1 arg1)
    {
        if (!_hooks.TryGetValue(hookName, out var subscribers) || subscribers.Length == 0)
            return null;

        return DispatchSubscribers(subscribers, hookName, new object?[] { arg1 });
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    public object? CallHookFast<T1, T2>(string hookName, T1 arg1, T2 arg2)
    {
        if (!_hooks.TryGetValue(hookName, out var subscribers) || subscribers.Length == 0)
            return null;

        return DispatchSubscribers(subscribers, hookName, new object?[] { arg1, arg2 });
    }

#if NETCOREAPP
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
#endif
    private object? DispatchSubscribers(HookSubscriber[] subscribers, string hookName, object?[] args)
    {
        object? returnValue = null;
        var profile = ProfilingEnabled;

        for (var i = 0; i < subscribers.Length; i++)
        {
            var sub = subscribers[i];
            if (!sub.Plugin.IsLoaded || sub.Metrics.CircuitTripped)
                continue;

            if (!profile)
            {
                try
                {
                    var result = sub.ZeroArgVoidInvoker is not null
                        ? InvokeZeroArg(sub)
                        : sub.GeneralInvoker?.Invoke(sub.Plugin, args);

                    sub.Metrics.ConsecutiveErrors = 0;
                    if (result is not null && returnValue is null)
                        returnValue = result;
                }
                catch (Exception ex)
                {
                    RecordError(sub, hookName, ex);
                }
                continue;
            }

#if NETCOREAPP
            var startAlloc = GC.GetAllocatedBytesForCurrentThread();
#endif
            var start = Stopwatch.GetTimestamp();
            try
            {
                var result = sub.ZeroArgVoidInvoker is not null
                    ? InvokeZeroArg(sub)
                    : sub.GeneralInvoker?.Invoke(sub.Plugin, args);

                sub.Metrics.ConsecutiveErrors = 0;
                if (result is not null && returnValue is null)
                    returnValue = result;
            }
            catch (Exception ex)
            {
                RecordError(sub, hookName, ex);
            }
            finally
            {
#if NETCOREAPP
                var allocDelta = Math.Max(0, GC.GetAllocatedBytesForCurrentThread() - startAlloc);
#else
                var allocDelta = 0L;
#endif
                RecordTiming(sub.Metrics, Stopwatch.GetTimestamp() - start, allocDelta);
            }
        }

        return returnValue;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public T? CallHook<T>(string hookName, params object?[] args)
    {
        var result = CallHook(hookName, args);
        return result is T typed ? typed : default;
    }

    public IReadOnlyCollection<string> GetRegisteredHookNames() => _hooks.Keys.ToArray();

    public IReadOnlyList<HookMetrics> GetMetrics(string? pluginName = null)
    {
        return _hooks.Values
            .SelectMany(arr => arr)
            .Select(s => s.Metrics)
            .Where(m => pluginName is null || string.Equals(m.PluginName, pluginName, StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(m => m.MaxTicks)
            .ToArray();
    }

    private void RecordError(HookSubscriber sub, string hookName, Exception ex)
    {
        sub.Metrics.ErrorCount++;
        sub.Metrics.ConsecutiveErrors++;
        sub.Plugin.LogError($"Exception in hook '{hookName}': {ex.Message}");

        if (MaxConsecutiveErrors > 0 && sub.Metrics.ConsecutiveErrors >= MaxConsecutiveErrors)
        {
            sub.Metrics.CircuitTripped = true;
            sub.Plugin.LogError($"Circuit breaker tripped for '{hookName}' after {sub.Metrics.ConsecutiveErrors} consecutive errors. Reload plugin to reset.");
            if (!string.Equals(hookName, "OnCircuitBreakerTripped", StringComparison.Ordinal))
                CallHook("OnCircuitBreakerTripped", sub.Plugin.Name, hookName, sub.Metrics.ConsecutiveErrors);
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void RecordTiming(HookMetrics metrics, long elapsedTicks, long allocBytes)
    {
        metrics.CallCount++;
        metrics.TotalTicks += elapsedTicks;
        if (elapsedTicks < metrics.MinTicks)
            metrics.MinTicks = elapsedTicks;
        if (elapsedTicks > metrics.MaxTicks)
            metrics.MaxTicks = elapsedTicks;
        metrics.TotalAllocBytes += allocBytes;
        if (allocBytes > metrics.MaxAllocBytes)
            metrics.MaxAllocBytes = allocBytes;

        if (ProfilerSpikeThresholdMs > 0 && !string.Equals(metrics.HookName, "OnProfilerSpike", StringComparison.Ordinal))
        {
            var ms = elapsedTicks * 1000.0 / Stopwatch.Frequency;
            if (ms >= ProfilerSpikeThresholdMs)
                CallHook("OnProfilerSpike", metrics.PluginName, metrics.HookName, ms);
        }
    }

    private static Action<Plugin> CompileZeroArgVoid(Type pluginType, MethodInfo method)
    {
        var pluginParam = Expression.Parameter(typeof(Plugin), "plugin");
        var castPlugin = Expression.Convert(pluginParam, pluginType);
        var call = Expression.Call(castPlugin, method);
        return Expression.Lambda<Action<Plugin>>(call, pluginParam).Compile();
    }

    private static Func<Plugin, object?[], object?> CompileGeneralInvoker(Type pluginType, MethodInfo method, ParameterInfo[] parameters)
    {
        var pluginParam = Expression.Parameter(typeof(Plugin), "plugin");
        var argsParam = Expression.Parameter(typeof(object?[]), "args");
        var castPlugin = Expression.Convert(pluginParam, pluginType);

        var argExpressions = new Expression[parameters.Length];
        for (var i = 0; i < parameters.Length; i++)
        {
            var pType = parameters[i].ParameterType;
            var indexExpr = Expression.Constant(i);
            var inBounds = Expression.LessThan(indexExpr, Expression.ArrayLength(argsParam));
            var rawArg = Expression.Condition(
                inBounds,
                Expression.ArrayIndex(argsParam, indexExpr),
                Expression.Constant(null, typeof(object)));

            argExpressions[i] = pType.IsValueType
                ? Expression.Condition(
                    Expression.Equal(rawArg, Expression.Constant(null, typeof(object))),
                    Expression.Default(pType),
                    Expression.Convert(rawArg, pType))
                : Expression.Convert(rawArg, pType);
        }

        var call = Expression.Call(castPlugin, method, argExpressions);
        if (method.ReturnType == typeof(void))
        {
            var block = Expression.Block(call, Expression.Constant(null, typeof(object)));
            return Expression.Lambda<Func<Plugin, object?[], object?>>(block, pluginParam, argsParam).Compile();
        }

        var boxed = Expression.Convert(call, typeof(object));
        return Expression.Lambda<Func<Plugin, object?[], object?>>(boxed, pluginParam, argsParam).Compile();
    }
}
