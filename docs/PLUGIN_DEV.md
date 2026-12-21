# Xenon Plugin Developer Guide

Everything you need to write, debug, and optimize plugins for **Xenon (`xen`)**.

---

## 1. Where Plugins Live & Hot-Reloading
- Place `.cs` plugin scripts in `<server_root>/xenon/plugins/`.
- Xenon compiles them **in-process with Roslyn (.NET / `netstandard2.1`)** inside collectible load contexts—no external compiler needed.
- When `HotReloadEnabled` is `true` in `xenon/xenon.json` (default), saving, adding, renaming, or deleting a `.cs` file automatically recompiles and reloads the plugin.
- **Default Global `using`s** (automatically included in every `.cs` script):
  - `System`, `System.Collections.Generic`, `System.Linq`, `System.Threading.Tasks` *(non-sandbox)*
  - `Xenon.Runtime.Plugins`, `Xenon.Runtime.Hooks`, `Xenon.Runtime.Permissions`
  - `Oxide.Core`, `Oxide.Core.Plugins`, `Oxide.Core.Libraries`, `Oxide.Core.Libraries.Covalence`, `Oxide.Plugins`

---

## 2. Plugin Base Classes

### Option A: Xenon Native (`Plugin`)
```csharp
public class MyPlugin : Plugin
{
    public override string Title => "My Plugin";
    public override string Author => "YourName";
    public override string Version => "1.0.0";
    public override string Description => "Short description";

    public override void Init() { }
    public override void Loaded() { }
    public override void Unload() { }
}
```

Use `[PluginInstance]` on a static field or property to auto-populate (and clear on unload) your plugin's singleton instance:
```csharp
public class SomePlugin : Plugin
{
    [PluginInstance]
    private static SomePlugin? _instance;
}
```

### Option B: Oxide / uMod Compatible (`RustPlugin` / `CovalencePlugin`)
```csharp
[Info("My Plugin", "YourName", "1.0.0")]
[Description("Short description")]
public class MyPlugin : RustPlugin
{
    void OnServerInitialized() => Puts("Loaded!");
}
```

---

## 3. Hooks & Return Overrides
- Public methods (or methods marked with `[HookMethod("HookName")]`) matching a hook name are automatically subscribed.
- See **[HOOKS.md](./HOOKS.md)** for all **1,000+ hooks** and **1,500+ visibility modifiers** (or use `UmodHooks.*` constants).
- **Core Lifecycle Hooks**: `OnStartup()`, `OnTick()`, `OnShutdown()`.
- **Canceling / Overriding**: For hooks with `ReturnBehavior != 0` (e.g., `OnEntityTakeDamage`), return a non-null value (such as `true`) to cancel/override default game behavior, or `null` to let it continue:
  ```csharp
  private object? OnEntityTakeDamage(BaseCombatEntity entity, HitInfo info)
  {
      if (entity is BasePlayer player && Permissions.UserHasPermission(player.UserIDString, "myplugin.god"))
          return true; // cancels damage
      return null;
  }
  ```

---

## 4. Configs (`Plugin<TConfig>` & Live Reload)
Define a plain config class (public fields or properties) and inherit from `Plugin<TConfig>`. Xenon automatically creates `xenon/configs/<PluginName>.json` with your defaults, loads `Config` before `Init()`, and hot-reloads it on disk changes (calling `OnConfigReloaded()`):

```csharp
public class PluginConfig
{
    [ConfigRange(0)] // min = 0, max = +Infinity
    public float Multiplier = 3.0f;

    [ConfigRange(1, 100)]
    public int MaxWarns = 3;

    public string WelcomeMessage = "Welcome!";
}

public class MyPlugin : Plugin<PluginConfig>
{
    public override void Init()
    {
        // Config is already loaded and typed
        Log($"Multiplier: {Config.Multiplier}");
    }

    public override void OnConfigReloaded()
    {
        // Called automatically when xenon/configs/MyPlugin.json is edited on disk
        Log($"Reloaded: {Config.WelcomeMessage}");
    }
}
```

Editing `xenon/configs/<PluginName>.json` on disk automatically reloads `Config` on the main thread and calls `OnConfigReloaded()`.

Use **`[ConfigRange(min, max)]`** on any `int`, `long`, `float`, `double`, or `decimal` field/property to automatically clamp out-of-range values on load (with a console warning). Both `min` and `max` are optional (`-Infinity` / `+Infinity`).

---

## 5. Persistent Data (`LoadData<T>` / `SaveData<T>`)
Store mutable runtime data (separate from `configs/`) in `xenon/data/<PluginName>/<file>.json`:
```csharp
var clans = LoadData<Dictionary<string, Clan>>("clans");
clans["XEN"] = new Clan { Tag = "XEN" };
SaveData("clans", clans);
```
*(Oxide's `Interface.Oxide.DataFileSystem.ReadObject<T>(name)` and `WriteObject(name, data)` also work.)*

---

## 6. Localization (`RegisterLang` / `GetMessage`)
```csharp
public override void Init()
{
    RegisterLang(new Dictionary<string, string>
    {
        ["NoPerms"] = "You do not have permission."
    }); // defaults to "en" -> xenon/lang/en/<PluginName>.json

    RegisterLang(new Dictionary<string, string>
    {
        ["NoPerms"] = "No tienes permiso."
    }, "es"); // xenon/lang/es/<PluginName>.json
}
```
Servers set their active language via `"DefaultLanguage"` in `xenon/xenon.json`. Calling `GetMessage("NoPerms")` uses `DefaultLanguage` (or pass a specific code: `GetMessage("NoPerms", "es")`).

---

## 7. Permissions & Admin Noclip
Xenon uses group-based permissions persisted in `xenon/data/permissions.json`:
- Any user in a group with the `"admin"` permission automatically gets Rust's `BasePlayer.PlayerFlags.IsAdmin` flag synced (enabling noclip).
```csharp
Permissions.CreateGroup("vip");
Permissions.GrantGroupPermission("vip", "myplugin.vip");

if (Permissions.UserHasPermission(player.UserIDString, "myplugin.vip"))
{
    // allowed
}
```
Console commands: `xen group <add|remove|list>`, `xen usergroup <add|remove> <userId> <group>`, `xen grant <group> <perm>`, `xen revoke <group> <perm>`.

---

## 8. Timers, WebRequests & Async (`MainThreadDispatcher`)
Both `timer` and `webrequest` are built into `Plugin` and **work even in Sandbox Mode**:
```csharp
// Timers (callbacks run safely on the Rust main thread)
var once = timer.Once(5f, () => Log("5 seconds passed!"));
var loop = timer.Every(60f, () => Log("Minute tick"));
// loop.Destroy();

// HTTP requests
webrequest.Enqueue("https://example.com/api", null, (code, body) =>
{
    Log($"HTTP {code}: {body}");
}, this);
```
Outside Sandbox Mode, you can also use standard `async/await` and hop back to the server thread with:
```csharp
await RunOnMainThreadAsync(() => Log("Back on main thread!"));
```

---

## 9. Chat & Console Commands
Decorate methods with `[ChatCommand("name")]`, `[ConsoleCommand("name")]`, or `[Command("name")]`:
```csharp
[ChatCommand("hello")]
private void CmdHello(BasePlayer player, string command, string[] args)
{
    player.ChatMessage("Hello from Xenon!");
}
```
*(In `RustPlugin`, `SendReply(player, ...)` and `PrintToChat(...)` are also available.)*

---

## 10. External Dependencies (`xenon/plugins/dependencies/`)
- Drop any third-party `.dll` into `xenon/plugins/dependencies/`.
- Non-sandboxed plugins automatically reference all `*.dll` files in `dependencies/` at compile time and load them from memory streams at runtime—so you can hot-replace or delete dependency DLLs without file locks.

---

## 11. Security, Sandbox Mode & Observability Hooks
- **First-Load Risk Scanner**: New/modified scripts using threading, networking, `Process.Start`, `DllImport`/`unsafe`, `Assembly.Load`, or file writes log a `[SECURITY WARNING]` on first load (tracked by SHA-256 in `data/approved_scripts.json`). Set `"RequireExplicitApproval": true` in `xenon.json` to require `xen approve <plugin>`.
- **Sandbox Mode** (`xen sandbox on` or `xen sandbox <plugin>`): Blocks `System.Threading`, `System.Net`, `Process`, `InteropServices`, `Environment.Exit`, and `Assembly.Load` at the Roslyn semantic-model level, and disables `dependencies/`.
- **Observability Hooks**:
  - `OnProfilerSpike(string pluginName, string hookName, double elapsedMs)`
  - `OnCircuitBreakerTripped(string pluginName, string hookName, int consecutiveErrors)`
  - `OnSecurityWarning(string pluginName, IReadOnlyList<string> findings)`

---

## 12. Logging & Profiling
- `Log(...)`, `LogWarning(...)`, and `LogError(...)` write to the server console and rolling daily files in `xenon/logs/xenon-YYYY-MM-DD.log`.
- Run `xen profiler on` then `xen profiler` (or `xen profiler report 10`) to view per-hook `Avg / Low / High (ms)`, `AllocAvg`, `MainThreadDispatcher` timings, and Server TPS.
