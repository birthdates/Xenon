// Drop into <server_root>/xenon/plugins/FastRecycle.cs
// Speeds up Rust recyclers by adjusting their RecycleThink interval when toggled on.

public class FastRecycle : Plugin
{
    public override string Title => "Fast Recycle";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable recycler tick interval (default 5s -> 1s).";

    [PluginInstance]
    private static FastRecycle? _instance = null;

    private float _recycleSeconds = 1.0f;

    public override void Init()
    {
        Config["RecycleIntervalSeconds"] ??= 1.0f;
        SaveConfig();
        _recycleSeconds = Math.Max(0.1f, GetConfig("RecycleIntervalSeconds", 1.0f));
    }

    public override void OnConfigReloaded()
    {
        _recycleSeconds = Math.Max(0.1f, GetConfig("RecycleIntervalSeconds", 1.0f));
    }

    public object? OnRecyclerToggle(Recycler recycler, BasePlayer player)
    {
        if (recycler == null || recycler.IsOn())
            return null;

        var interval = _recycleSeconds;
        timer.Once(0.1f, () =>
        {
            if (recycler == null || recycler.IsDestroyed || !recycler.IsOn())
                return;

            recycler.CancelInvoke(recycler.RecycleThink);
            recycler.InvokeRepeating(recycler.RecycleThink, interval, interval);
        });

        return null;
    }
}
