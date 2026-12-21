// Drop into <server_root>/xenon/plugins/FastCraft.cs
// Multiplies crafting times globally and supports instant crafting via permission.

public class FastCraft : Plugin
{
    public override string Title => "Fast Craft";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Configurable crafting speed multiplier and instant-craft permission.";

    [PluginInstance]
    private static FastCraft? _instance = null;

    private readonly Dictionary<int, float> _originalTimes = new();
    private float _craftTimeMultiplier = 0.25f;

    public override void Init()
    {
        Config["CraftTimeMultiplier"] ??= 0.25f; // 0.25 = 4x faster, 0.0 = instant
        SaveConfig();
        _craftTimeMultiplier = Math.Max(0f, GetConfig("CraftTimeMultiplier", 0.25f));

        Permissions.CreateGroup("vip");
        Permissions.GrantGroupPermission("vip", "fastcraft.instant");
    }

    public void OnStartup() => ApplyBlueprintTimes();

    public override void OnConfigReloaded()
    {
        _craftTimeMultiplier = Math.Max(0f, GetConfig("CraftTimeMultiplier", 0.25f));
        ApplyBlueprintTimes();
    }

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
        foreach (var bp in ItemManager.bpList)
        {
            var id = bp.targetItem.itemid;
            if (!_originalTimes.ContainsKey(id))
                _originalTimes[id] = bp.time;

            bp.time = _originalTimes[id] * _craftTimeMultiplier;
        }
        Log($"Applied craft time multiplier {_craftTimeMultiplier}x to {ItemManager.bpList.Count} blueprints.");
    }
}
