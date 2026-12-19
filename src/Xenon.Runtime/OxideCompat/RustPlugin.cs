using System.Reflection;
using Oxide.Core.Libraries;
using Oxide.Core.Libraries.Covalence;
using Xenon.Runtime.Plugins;

namespace Oxide.Core.Plugins
{
    public abstract class CSharpPlugin : Plugin
    {
        private Permission? _permission;
        private Lang? _lang;
        private Timers? _timers;
        private WebRequests? _webrequest;
        private IPlayerManager? _players;

        protected Permission permission => _permission ??= new Permission(Permissions);
        protected Lang lang => _lang ??= new Lang(Lang);
        protected Timers timer => _timers ??= new Timers(MainThread);
        protected WebRequests webrequest => _webrequest ??= new WebRequests(MainThread);
        protected IPlayerManager players => _players ??= new RustPlayerManager(Permissions);
        protected IServer? server { get; set; }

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
        protected void SendReply(object? player, string format, params object[] args) =>
            PrintToChat(player, format, args);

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
