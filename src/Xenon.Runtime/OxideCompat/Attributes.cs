namespace Oxide.Core.Plugins
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class InfoAttribute : Attribute
    {
        public string Title { get; }
        public string Author { get; }
        public string Version { get; }

        public InfoAttribute(string title, string author, string version)
        {
            Title = title;
            Author = author;
            Version = version;
        }

        public InfoAttribute(string title, string author, double version)
            : this(title, author, version.ToString("0.0.0")) { }
    }

    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DescriptionAttribute : Attribute
    {
        public string Description { get; }

        public DescriptionAttribute(string description)
        {
            Description = description;
        }
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class HookMethodAttribute : Attribute
    {
        public string? Name { get; }
        public HookMethodAttribute(string? name = null) => Name = name;
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class PluginReferenceAttribute : Attribute
    {
        public string? Name { get; }
        public PluginReferenceAttribute(string? name = null) => Name = name;
    }
}

namespace Oxide.Plugins
{
    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ChatCommandAttribute : Attribute
    {
        public string Command { get; }
        public ChatCommandAttribute(string command) => Command = command;
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class ConsoleCommandAttribute : Attribute
    {
        public string Command { get; }
        public ConsoleCommandAttribute(string command) => Command = command;
    }

    [AttributeUsage(AttributeTargets.Method)]
    public sealed class CommandAttribute : Attribute
    {
        public string[] Commands { get; }
        public CommandAttribute(params string[] commands) => Commands = commands;
    }
}
