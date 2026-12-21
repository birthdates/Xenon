// Drop into <server_root>/xenon/plugins/GatherRates.cs

public class GatherRatesConfig
{
    [ConfigRange(0)]
    public float DefaultMultiplier = 2.0f;

    [ConfigRange(0)]
    public float VipMultiplier = 3.0f;

    public Dictionary<string, float> ResourceOverrides = new(StringComparer.OrdinalIgnoreCase)
    {
        ["wood"] = 2.5f,
        ["stones"] = 2.0f,
        ["metal.ore"] = 2.0f,
        ["sulfur.ore"] = 2.0f
    };
}

public class GatherRates : Plugin<GatherRatesConfig>
{
    public override string Title => "Gather Rates";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable gather multipliers with VIP permission support.";

    [PluginInstance]
    private static GatherRates? _instance = null;

    public override void Init()
    {
        Permissions.CreateGroup("vip");
        Permissions.GrantGroupPermission("vip", "gatherrates.vip");
    }

    public void OnDispenserGather(ResourceDispenser dispenser, BaseEntity entity, Item item)
    {
        if (item == null || entity is not BasePlayer player) return;
        ApplyMultiplier(player, item);
    }

    public void OnDispenserBonus(ResourceDispenser dispenser, BaseEntity entity, Item item)
    {
        if (item == null || entity is not BasePlayer player) return;
        ApplyMultiplier(player, item);
    }

    private void ApplyMultiplier(BasePlayer player, Item item)
    {
        var mult = Permissions.UserHasPermission(player.UserIDString, "gatherrates.vip")
            ? Config.VipMultiplier
            : Config.DefaultMultiplier;

        if (Config.ResourceOverrides.TryGetValue(item.info.shortname, out var custom))
            mult = Math.Max(mult, custom);

        item.amount = Math.Max(1, (int)Math.Round(item.amount * mult));
    }
}
