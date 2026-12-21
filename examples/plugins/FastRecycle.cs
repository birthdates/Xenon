// Drop into <server_root>/xenon/plugins/FastRecycle.cs

public class FastRecycleConfig
{
    [ConfigRange(0.1)]
    public float RecycleIntervalSeconds = 1.0f;
}

public class FastRecycle : Plugin<FastRecycleConfig>
{
    public override string Title => "Fast Recycle";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable recycler tick interval (default 5s -> 1s).";

    [PluginInstance]
    private static FastRecycle? _instance = null;

    public object? OnRecyclerToggle(Recycler recycler, BasePlayer player)
    {
        if (recycler == null || recycler.IsOn())
            return null;

        var interval = Config.RecycleIntervalSeconds;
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
