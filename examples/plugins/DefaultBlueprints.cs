// Drop into <server_root>/xenon/plugins/DefaultBlueprints.cs

public class DefaultBlueprintsConfig
{
    public bool UnlockAll = false;
    public List<string> Blueprints = new()
    {
        "furnace",
        "box.wooden.large",
        "sleepingbag",
        "bow.hunting",
        "crossbow",
        "hatchet",
        "pickaxe"
    };
}

public class DefaultBlueprints : Plugin<DefaultBlueprintsConfig>
{
    public override string Title => "Default Blueprints";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Unlocks configured default blueprints for players on connect.";

    [PluginInstance]
    private static DefaultBlueprints? _instance = null;

    public override void Loaded()
    {
        foreach (var player in BasePlayer.activePlayerList)
            UnlockForPlayer(player);
    }

    public void OnPlayerConnected(BasePlayer player) => UnlockForPlayer(player);

    private void UnlockForPlayer(BasePlayer player)
    {
        if (player == null || player.blueprints == null) return;

        if (Config.UnlockAll)
        {
            player.blueprints.UnlockAll();
            return;
        }

        foreach (var shortname in Config.Blueprints)
        {
            var def = ItemManager.FindItemDefinition(shortname);
            if (def != null && !player.blueprints.HasUnlocked(def))
                player.blueprints.Unlock(def);
        }
    }
}
