// Drop into <server_root>/xenon/plugins/FastCraft.cs

public class FastCraftConfig
{
    [ConfigRange(0)]
    public float CraftTimeMultiplier = 0.25f; // 0.25 = 4x faster, 0.0 = instant
}

public class FastCraft : Plugin<FastCraftConfig>
{
    public override string Title => "Fast Craft";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable crafting speed multiplier and instant-craft permission.";

    [PluginInstance]
    private static FastCraft? _instance = null;

    private readonly Dictionary<int, float> _originalTimes = new();

    public override void Init()
    {
        Permissions.CreateGroup("vip");
        Permissions.GrantGroupPermission("vip", "fastcraft.instant");
    }

    public void OnStartup() => ApplyBlueprintTimes();

    public override void OnConfigReloaded() => ApplyBlueprintTimes();

    public override void Unload()
    {
        foreach (var bp in ItemManager.bpList)
        {
            if (_originalTimes.TryGetValue(bp.targetItem.itemid, out var orig))
                bp.time = orig;
        }
        _originalTimes.Clear();
    }

    public object? OnItemCraft(ItemCraftTask task)
    {
        if (task?.owner == null) return null;

        if (Permissions.UserHasPermission(task.owner.UserIDString, "fastcraft.instant"))
        {
            task.endTime = 0f;
        }
        return null;
    }

    private void ApplyBlueprintTimes()
    {
        var mult = Config.CraftTimeMultiplier;
        foreach (var bp in ItemManager.bpList)
        {
            var id = bp.targetItem.itemid;
            if (!_originalTimes.ContainsKey(id))
                _originalTimes[id] = bp.time;

            bp.time = _originalTimes[id] * mult;
        }
        Log($"Applied craft time multiplier {mult}x to {ItemManager.bpList.Count} blueprints.");
    }
}
