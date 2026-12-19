namespace Oxide.Core.Plugins;

public interface IPlugin
{
    string Name { get; }
    string Title { get; }
    string Description { get; }
    string Author { get; }
    string Version { get; }
    bool IsLoaded { get; }
    object? CallHook(string hook, params object?[] args);
}
