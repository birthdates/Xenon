// Drop into <server_root>/xenon/plugins/GatherRates.cs
// Note: References Rust's Assembly-CSharp types (ResourceDispenser, BaseEntity, Item, BasePlayer) at runtime.

public class GatherRates : Plugin
{
    public override string Title => "Gather Rates";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable gather multipliers with VIP permission support.";

    [PluginInstance]
    private static GatherRates? _instance = null;

    private float _defaultRate = 2.0f;
    private float _vipRate = 3.0f;
    private Dictionary<string, float> _overrides = new(StringComparer.OrdinalIgnoreCase);

    public override void Init()
    {
        Config["DefaultMultiplier"] ??= 2.0f;
        Config["VipMultiplier"] ??= 3.0f;
        Config["ResourceOverrides"] ??= new Dictionary<string, float>
        {
            ["wood"] = 2.5f,
            ["stones"] = 2.0f,
            ["metal.ore"] = 2.0f,
            ["sulfur.ore"] = 2.0f
        };
        SaveConfig();
        ApplyConfig();

        Permissions.CreateGroup("vip");
        Permissions.GrantGroupPermission("vip", "gatherrates.vip");
    }

    public override void OnConfigReloaded() => ApplyConfig();

    private void ApplyConfig()
    {
        _defaultRate = GetConfig("DefaultMultiplier", 2.0f);
        _vipRate = GetConfig("VipMultiplier", 3.0f);
        _overrides = GetConfig("ResourceOverrides", new Dictionary<string, float>());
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
            ? _vipRate
            : _defaultRate;

        if (_overrides.TryGetValue(item.info.shortname, out var custom))
            mult = Math.Max(mult, custom);

        item.amount = Math.Max(1, (int)Math.Round(item.amount * mult));
    }
}
