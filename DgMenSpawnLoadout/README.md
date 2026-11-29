# DgMen Spawn Loadout

CounterStrikeSharp plugin for CS2, based on [Spawn-Loadout-GoldKingZ](https://github.com/oqyh/cs2-Spawn-Loadout-GoldKingZ) by Gold KingZ (upstream version 1.0.8).

The plugin gives configured weapons to players on spawn. It supports:
- Separate CT and T loadouts
- Map-specific settings and map-name prefixes, with `ANY` as a fallback
- Admin/VIP permission flags per loadout
- Grenade refill timers
- Optional health and armor values
- Optional weapon stripping, knife removal, buy-menu restrictions and ground-weapon cleanup
- Per-round / round-number restrictions and configurable spawn delay
- In-game reload commands

## Build

Requires the .NET 10 SDK and CounterStrikeSharp on the server.

```bash
dotnet restore
dotnet build -c Release
```

The project targets .NET 10 and CounterStrikeSharp.API 1.0.369.

## Install

Copy the contents of `bin/Release/addons/counterstrikesharp/plugins/DgMenSpawnLoadout/` to:

`game/csgo/addons/counterstrikesharp/plugins/DgMenSpawnLoadout/`

The project includes default configuration, weapons settings, language strings and gamedata. On first load the plugin creates/updates its config and can refresh the gamedata signature file when `AutoUpdateSignatures` is enabled.

## Configuration

- `config/config.json` — reload permissions, reload chat commands and utility options.
- `config/Weapons_Settings.json` — map and team loadouts.
- `gamedata/Spawn_Loadout_gamedata.json` — platform signatures used by the weapon-giving function.

The default weapons settings are the upstream author's example. Review and adjust them for your server before enabling the plugin.

Reload commands default to `!loadouts`, `!relaodloadouts`, `!restartloadouts`, `!loadout`, `!relaodloadout` and `!restartloadout`. Access defaults to `@css/root,@css/admin`.

## Notes

This plugin is kept as a separate project from `DgMenHealthReward`. The plugin folder paths have been changed to use its own `ModuleDirectory`, so its configuration and gamedata stay inside `DgMenSpawnLoadout`.
