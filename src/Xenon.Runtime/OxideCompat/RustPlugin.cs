using System.Reflection;
using Oxide.Core.Configuration;
using Oxide.Core.Libraries;
using Oxide.Core.Libraries.Covalence;
using Oxide.Game.Rust.Libraries;
using Xenon.Runtime.Plugins;

namespace Oxide.Core.Plugins
{
    public abstract class CSharpPlugin : Plugin
    {
        private Permission? _permission;
        private Lang? _lang;
        private IPlayerManager? _players;
        private DynamicConfigFile? _dynamicConfig;

        protected Permission permission => _permission ??= new Permission(Permissions);
        protected Lang lang => _lang ??= new Lang(Lang);
        protected IPlayerManager players => _players ??= new RustPlayerManager(Permissions);
        protected IServer? server { get; set; }

        protected new DynamicConfigFile Config
        {
            get
            {
                if (_dynamicConfig is null)
                {
                    _dynamicConfig = new DynamicConfigFile(Path.Combine(Interface.Oxide.ConfigDirectory, $"{Name}.json"));
                    _dynamicConfig.Load();
                }
                return _dynamicConfig;
            }
        }

        public override string Title => GetType().GetCustomAttribute<InfoAttribute>()?.Title ?? base.Title;
        public override string Author => GetType().GetCustomAttribute<InfoAttribute>()?.Author ?? base.Author;
        public override string Version => GetType().GetCustomAttribute<InfoAttribute>()?.Version ?? base.Version;
        public override string Description => GetType().GetCustomAttribute<DescriptionAttribute>()?.Description ?? base.Description;

        protected void Puts(string format, params object[] args) =>
            Log(args.Length == 0 ? format : string.Format(format, args));

        protected void PrintWarning(string format, params object[] args) =>
            LogWarning(args.Length == 0 ? format : string.Format(format, args));

        protected void PrintError(string format, params object[] args) =>
            LogError(args.Length == 0 ? format : string.Format(format, args));

        protected void NextTick(Action callback) => RunOnMainThread(callback);

        protected new void SaveConfig() => Config.Save();
        protected void LoadConfig() => Config.Load();
        protected virtual void LoadDefaultConfig() { }
        protected virtual void LoadDefaultMessages() { }

        public override void Init()
        {
            base.Init();
            LoadDefaultConfig();
            LoadDefaultMessages();
        }
    }
}

namespace Oxide.Plugins
{
    public abstract class RustPlugin : Oxide.Core.Plugins.CSharpPlugin
    {
        protected Oxide.Game.Rust.Libraries.Command cmd = new();
        protected Oxide.Game.Rust.Libraries.Rust rust = new();
        protected Oxide.Game.Rust.Libraries.Player Player = new();
        protected Oxide.Game.Rust.Libraries.Server Server = new();

        protected void SendReply(object? player, string format, params object[] args) =>
            PrintToChat(player, format, args);

        protected void PrintToConsole(object? player, string format, params object[] args)
        {
            var msg = args.Length == 0 ? format : string.Format(format, args);
            if (player is IPlayer iplayer)
            {
                iplayer.Command("echo", msg);
                return;
            }
            Player.Command(player, "echo", msg);
        }

        protected void PrintToChat(object? player, string format, params object[] args)
        {
            var msg = args.Length == 0 ? format : string.Format(format, args);
            if (player is IPlayer iplayer)
            {
                iplayer.Message(msg);
                return;
            }
            if (player is not null)
            {
                var chatMethod = player.GetType().GetMethod("ChatMessage", BindingFlags.Public | BindingFlags.Instance);
                if (chatMethod is not null)
                {
                    chatMethod.Invoke(player, new object[] { msg });
                    return;
                }
            }
            Log($"[Chat] {msg}");
        }

        protected void PrintToChat(string format, params object[] args)
        {
            var msg = args.Length == 0 ? format : string.Format(format, args);
            foreach (var p in players.Connected)
                p.Message(msg);
        }
    }

    public abstract class CovalencePlugin : Oxide.Core.Plugins.CSharpPlugin
    {
    }
}
