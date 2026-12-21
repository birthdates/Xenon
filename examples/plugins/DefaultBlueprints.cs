// Drop into <server_root>/xenon/plugins/DefaultBlueprints.cs
// Automatically unlocks configured default blueprints (or all blueprints) when players connect.

public class DefaultBlueprints : Plugin
{
    public override string Title => "Default Blueprints";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Unlocks configured default blueprints for players on connect.";

    [PluginInstance]
    private static DefaultBlueprints? _instance = null;

    private bool _unlockAll = false;
    private List<string> _shortnames = new();

    public override void Init()
    {
        Config["UnlockAll"] ??= false;
        Config["Blueprints"] ??= new List<string>
        {
            "furnace",
            "box.wooden.large",
            "sleepingbag",
            "bow.hunting",
            "crossbow",
            "hatchet",
            "pickaxe"
        };
        SaveConfig();
        ApplyConfig();
    }

    public override void Loaded()
    {
        foreach (var player in BasePlayer.activePlayerList)
            UnlockForPlayer(player);
    }

    public override void OnConfigReloaded() => ApplyConfig();

    public void OnPlayerConnected(BasePlayer player) => UnlockForPlayer(player);

    private void ApplyConfig()
    {
        _unlockAll = GetConfig("UnlockAll", false);
        _shortnames = GetConfig("Blueprints", new List<string>());
    }

    private void UnlockForPlayer(BasePlayer player)
    {
        if (player == null || player.blueprints == null) return;

        if (_unlockAll)
        {
            player.blueprints.UnlockAll();
            return;
        }

        foreach (var shortname in _shortnames)
        {
            var def = ItemManager.FindItemDefinition(shortname);
            if (def != null && !player.blueprints.HasUnlocked(def))
                player.blueprints.Unlock(def);
        }
    }
}
