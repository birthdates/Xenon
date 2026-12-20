<p align="center">
  <img src="./banner.jpeg" alt="Xenon Banner" width="100%" />
</p>

<h1 align="center">Xenon (<code>xen</code>)</h1>

<p align="center">
  <strong>A fast, modern, Oxide-compatible modding runtime &amp; IL patcher for Rust Dedicated Server.</strong><br/>
  Built on .NET 10, Roslyn, Mono.Cecil, and a Tauri v2 desktop GUI.
</p>

---

## Why Xenon Instead of Oxide / uMod?

Xenon keeps full **Oxide/uMod plugin compatibility** while fixing the biggest pain points of legacy Rust modding frameworks:

| Feature | Oxide / uMod | Xenon (`xen`) |
| :--- | :--- | :--- |
| **Hook Dispatch** | Reflection + `object[]` boxing on every call | **Lock-free copy-on-write arrays, flat `int` hook IDs, `HasHook` IL guard, &amp; compiled delegates** + `Subscribe`/`Unsubscribe` |
| **Disk I/O** | Synchronous writes on main thread | **Dedicated `BackgroundFileWriter` thread** with batched log appends &amp; shutdown flush |
| **Rust Game Updates** | Fixed `InjectionIndex` + `MSILHash` breaks on update | **IL `ContextPattern` auto-relocation** automatically finds shifted hook offsets after updates |
| **Plugin Compilation** | External compiler process | **In-process Roslyn (.NET 10)** with collectible `AssemblyLoadContext`s |
| **Hot-Reloading** | `.cs` scripts only | **`.cs` scripts, `configs/*.json`, AND `plugins/dependencies/*.dll`** (memory-stream loaded, never file-locked) |
| **Security** | None out of the box | **First-load risky API scanner** + **Roslyn semantic Sandbox Mode** |
| **Performance Visibility** | Basic total plugin time | **Toggleable Profiler (`xen profiler`)**: per-hook `Avg / Low / High (ms)`, `AllocAvg`, Scheduler timings, &amp; **Server TPS** |
| **Fault Tolerance** | Repeated exceptions spam console/lag ticks | **Automatic Circuit Breaker** trips misbehaving hooks after consecutive errors |
| **Patcher Tooling** | Legacy WinForms Patcher | **Cross-platform Tauri v2 GUI** with Inspector, Wipe-Day Re-Patch, Live RCON, &amp; Auto-Update *(coming soon)* |

---

## Key Features

### 1. Oxide / uMod Backwards Compatibility
Drop existing Oxide `.cs` plugins right into `xenon/plugins/`:
- **Base Classes &amp; Interfaces**: `RustPlugin`, `CovalencePlugin`, `CSharpPlugin`, `IPlugin`, `IPlayer`, `IPlayerManager`, `IServer`, `GenericPosition`, `CommandType`
- **Attributes**: `[Info]`, `[Description]`, `[HookMethod]`, `[PluginReference]`, `[ChatCommand]`, `[ConsoleCommand]`, `[Command]`
- **Services &amp; Helpers**: `permission`, `lang`, `timer` (`Once`, `Every`, `Repeat`), `webrequest` (`Enqueue`), `cmd`, `rust`, `Player`, `Server`, `DynamicConfigFile`, `Hash<K,V>`, `Interface.Oxide.DataFileSystem` (`ReadObject<T>`, `WriteObject<T>`), `Interface.CallHook`, `SendReply`, `PrintToChat`, `PrintToConsole`, `Puts`, `PrintWarning`, `PrintError`, `NextTick`, `Subscribe`, `Unsubscribe`
- **Complete Hook &amp; Visibility Catalog**: Includes `1,000+` `Assembly-CSharp.dll` hooks and `1,500+` visibility modifiers (from `Oxide.Rust` + modern Rust systems like `IndustrialCrafter`, `ClanManager`, `RidableHorse`, `Tugboat`, etc.). See **[docs/HOOKS.md](./docs/HOOKS.md)** for the full reference and **[docs/PLUGIN_DEV.md](./docs/PLUGIN_DEV.md)** for the full Plugin Developer Guide.

### 2. Zero-Boilerplate Configs, Data &amp; Logs
- Every plugin has a built-in `Config` (`Dictionary<string, object?>`) with `IncludeFields = true`, `GetConfig<T>(key, defaultValue)`, and automatic `configs/*.json` hot-reload (`OnConfigReloaded()`).
- Clean per-plugin runtime storage via `LoadData<T>(name)` / `SaveData<T>(name, data)` in `xenon/data/<PluginName>/`.
- Rolling daily log files in `xenon/logs/xenon-YYYY-MM-DD.log`.

### 3. Security &amp; Sandbox Mode
- **First-Load Risk Scanner**: Scans new/modified `.cs` scripts for threading, networking, `Process.Start`, `DllImport`/`unsafe`, `Assembly.Load`, and filesystem writes—warning once and remembering approved SHA-256 hashes in `data/approved_scripts.json` (or gating load with `RequireExplicitApproval`).
- **Roslyn Semantic Sandbox Mode**: Toggle globally or per-plugin (`xen sandbox`) to block `System.Threading`, `System.Net`, `Process`, `InteropServices`, `Environment.Exit`, and `Assembly.Load` at the semantic-model level—even against type aliases.

### 4. Built-in Profiler (`xen profiler`)
Zero overhead when off (`ProfilerEnabled = false`). Turn it on with `xen profiler on` and run `xen profiler` (or `xen profiler report <minutes>`) for a clean breakdown:
```text
=== Xenon Profiler (enabled: ON) ===
Plugin               | Hook                         |    Calls |  Avg(ms) |  Low(ms) | High(ms) |  AllocAvg
--------------------------------------------------------------------------------------------------------
ExamplePlugin        | OnTick                       |    15000 |    0.012 |    0.002 |    0.418 |        0B
BetterLoot           | OnLootSpawn                  |      342 |    0.185 |    0.041 |    1.920 |      320B
--------------------------------------------------------------------------------------------------------
Scheduler            | MainThreadDispatcher         |      412 |    0.064 |    0.008 |    0.950 |    pend:0
Server TPS (past 5m, 300s sampled): Avg=30.0 TPS | Low=28 TPS | High=30 TPS
```

### 5. Group Permissions &amp; Rust Admin Sync
- Group-based permissions (`default`, `admin`, custom groups) persisted in `xenon/data/permissions.json`.
- Any user in a group with `"admin"` automatically syncs Rust's `BasePlayer.PlayerFlags.IsAdmin` flag so they can noclip.

### 6. Xenon Patcher &amp; Tauri GUI (`xenon-gui`)
- **Manifest-Aware Assembly Inspector**: Search types, methods, and fields in `Assembly-CSharp.dll` (up to `3,000` members per view), filter by `All / Methods / Fields`, see patched visibility (`Public ★`) and existing hook locations (`Hook: OnName @idx`).
- **Built-in C# &amp; IL Decompiler**: Click **Decompile** on any method to view syntax-highlighted C# (classes, methods, properties, keywords) and indexed IL instructions (`[0]`, `[1]`, ...) in a resizable split-pane modal.
- **Pattern-Matched Hooks &amp; Visibility**: Add multiple hooks per method (`ContextPattern`) via **`+ Hook`** and modify field visibility (`Public / Private / Protected / Internal`) via the **`+ Modify ▾`** dropdown.
- **Wipe-Day Re-Patch**: Re-sync patterns and patch `Assembly-CSharp.dll` in one click without freezing the UI.
- **Live RCON (`xen`) Tab**: Connect to WebSocket RCON and run `xen plugins`, `xen profiler`, `xen stats`, `xen sandbox`, and more.
- **Auto-Update**: Automated GUI &amp; patch-manifest updater *(planned / coming soon)*.

<p align="center">
  <img src="./gui-preview.jpg" alt="Xenon Patcher GUI Preview" width="90%" />
</p>

#### Inline IL Hooking (Decompiler + Click-to-Hook)
Click **Decompile** on any method to inspect its syntax-highlighted C# alongside indexed IL instructions, then click any `[Index]` line to inject a hook directly at that `InjectionIndex`:

<p align="center">
  <img src="./inline-hooking-preview.jpg" alt="Xenon Inline IL Hooking Preview" width="90%" />
</p>

---

## Project Structure
- `src/Xenon.Runtime/` — Injected runtime (hooks, Roslyn compiler, hot-loader, profiler, permissions, Oxide compat)
- `src/Xenon.Patcher/` — `Mono.Cecil` CLI patcher, IL pattern relocator, and assembly inspector
- `src/Xenon.ExamplePlugin/` — Sample plugin
- `xenon-gui/` — Tauri v2 desktop GUI
- `xenon.patches.json` — Full patch manifest (`1,000+` hooks, `1,500+` visibility modifiers)

---

## Installation (Rust Dedicated Server)

1. Download **`xenon-linux.zip`** *(Linux)* or **`xenon-windows.zip`** *(Windows)* from the [Releases](../../releases) page.
2. *(Recommended)* Back up your existing `RustDedicated_Data/Managed/Assembly-CSharp.dll`.
3. Extract the zip directly into your Rust Dedicated Server root directory (overwriting `RustDedicated_Data/Managed/Assembly-CSharp.dll` and adding `Xenon.Runtime.dll` + its dependencies).
4. Drop your `.cs` plugins (Xenon or Oxide/uMod) into `<server_root>/xenon/plugins/`.
5. Start `RustDedicated` — Xenon will automatically create `xenon/configs/`, `xenon/lang/`, `xenon/data/`, `xenon/logs/`, and `xenon/plugins/dependencies/`.

---

## Writing Your First Xenon Plugin

Create a `.cs` file in `<server_root>/xenon/plugins/WelcomePlugin.cs` (Xenon compiles and hot-loads it automatically—no manual build step needed):

```csharp
public class WelcomePlugin : Plugin
{
    public override string Title => "Welcome Plugin";
    public override string Author => "YourName";
    public override string Version => "1.0.0";

    public override void Init()
    {
        // Built-in Dictionary<string, object?> config (xenon/configs/WelcomePlugin.json)
        Config["ShowOnStartup"] ??= true;
        Config["MaxConnections"] ??= 100;
        SaveConfig();

        // Multi-language messages (xenon/lang/en/WelcomePlugin.json)
        RegisterLang(new Dictionary<string, string>
        {
            ["Welcome"] = "Welcome to the server!",
            ["Ready"] = "WelcomePlugin is ready!"
        });
    }

    public void OnStartup()
    {
        if (GetConfig("ShowOnStartup", true))
        {
            Log(GetMessage("Ready"));
        }
    }

    public void OnPlayerConnected(BasePlayer player)
    {
        Log($"{player.displayName} connected.");
        player.ChatMessage(GetMessage("Welcome"));
    }
}
```

### Verify & Profile Your Plugin
- Run `xen plugins` in the server console (or `Live RCON` tab in `xenon-gui`) to see load status, call counts, and max hook time.
- Run `xen profiler on` followed by `xen profiler` to inspect per-hook `Avg / Low / High (ms)`, allocations, and server TPS.
- Prefer Oxide syntax? Inherit from `RustPlugin` with `[Info("Title", "Author", "1.0.0")]` and use `Puts`, `permission`, `lang`, `timer`, `webrequest`, and `Interface.Oxide.DataFileSystem`—it works out of the box.

---

## Quick Start (Building from Source)

### Build the .NET Runtime &amp; Patcher
```bash
dotnet build -c Release
```

### Patch `Assembly-CSharp.dll`
```bash
dotnet run --project src/Xenon.Patcher -- patch xenon.patches.json
```

### Run the Tauri GUI (Dev)
```bash
cd xenon-gui
npm install
npm run dev
```

### `xen` Commands
```text
xen plugins
xen load <name> | unload <name> | reload <name>
xen hotreload [on|off]
xen profiler [on|off|report [minutes]]
xen stats [pluginName]
xen sandbox [on|off|<plugin> [off]]
xen approve <plugin>
xen hooks
xen group <add|remove|list> [name]
xen usergroup <add|remove> <userId> <group>
xen grant <group> <permission>
xen revoke <group> <permission>
```
