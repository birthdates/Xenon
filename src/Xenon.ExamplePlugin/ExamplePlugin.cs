using Xenon.Runtime.Plugins;

namespace Xenon.ExamplePlugin;

public sealed class ExamplePluginConfig
{
    public string WelcomeMessage { get; set; } = "Welcome to the server!";
    public bool LogTicks { get; set; } = false;
}

public sealed class ExamplePlugin : Plugin
{
    public override string Name => "ExamplePlugin";
    public override string Title => "Example Plugin";
    public override string Author => "Xenon";
    public override string Version => "1.0.0";
    public override string Description => "Demonstrates Xenon hooks, config, lang, and group permissions.";

    private ExamplePluginConfig _config = new();
    private int _tickCount;

    public override void Init()
    {
        _config = LoadConfig<ExamplePluginConfig>();
        RegisterLang(new Dictionary<string, string>
        {
            ["Welcome"] = _config.WelcomeMessage,
            ["NoPermission"] = "You do not have permission to use that command."
        });

        Permissions.CreateGroup("vip");
        Permissions.GrantGroupPermission("vip", "example.use");
    }

    public void OnStartup()
    {
        Log(GetMessage("Welcome"));
    }

    public void OnTick()
    {
        _tickCount++;
        if (_config.LogTicks && _tickCount % 600 == 0)
        {
            Log($"Server tick #{_tickCount}");
        }
    }

    public void OnShutdown()
    {
        Log($"Shutting down after {_tickCount} ticks.");
    }
}
