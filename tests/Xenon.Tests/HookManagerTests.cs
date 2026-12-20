using Xenon.Runtime.Hooks;
using Xenon.Runtime.Plugins;
using Xunit;

namespace Xenon.Tests;

public sealed class HookManagerTests
{
    private sealed class TestPlugin : Plugin
    {
        public int FastCalls;
        public bool ShouldThrow;

        public void OnTick() => FastCalls++;

        public object? OnDamage(int amount)
        {
            if (ShouldThrow) throw new InvalidOperationException("boom");
            return amount > 50 ? true : null;
        }
    }

    [Fact]
    public void CallHookFast_And_ReturnOverride_Work()
    {
        var hooks = new HookManager { ProfilingEnabled = true };
        var plugin = new TestPlugin { IsLoaded = true };
        hooks.RegisterPlugin(plugin);

        hooks.CallHookFast("OnTick");
        Assert.Equal(1, plugin.FastCalls);

        Assert.Null(hooks.CallHook("OnDamage", 10));
        Assert.Equal(true, hooks.CallHook("OnDamage", 100));

        var metrics = hooks.GetMetrics("TestPlugin");
        Assert.Contains(metrics, m => m.HookName == "OnTick" && m.CallCount == 1);
    }

    [Fact]
    public void CircuitBreaker_Trips_After_ConsecutiveErrors()
    {
        var hooks = new HookManager { MaxConsecutiveErrors = 3 };
        var plugin = new TestPlugin { IsLoaded = true, ShouldThrow = true };
        hooks.RegisterPlugin(plugin);

        for (var i = 0; i < 5; i++)
            hooks.CallHook("OnDamage", 10);

        var metric = hooks.GetMetrics("TestPlugin").Single(m => m.HookName == "OnDamage");
        Assert.True(metric.CircuitTripped);
        Assert.Equal(3, metric.ErrorCount);
    }

    [Fact]
    public void Unsubscribe_And_Subscribe_Toggle_Hook_Execution()
    {
        var hooks = new HookManager();
        var plugin = new TestPlugin { IsLoaded = true };
        hooks.RegisterPlugin(plugin);

        hooks.CallHookFast("OnTick");
        Assert.Equal(1, plugin.FastCalls);

        Assert.True(hooks.Unsubscribe(plugin, "OnTick"));
        hooks.CallHookFast("OnTick");
        Assert.Equal(1, plugin.FastCalls);

        Assert.True(hooks.Subscribe(plugin, "OnTick"));
        hooks.CallHookFast("OnTick");
        Assert.Equal(2, plugin.FastCalls);
    }
}
