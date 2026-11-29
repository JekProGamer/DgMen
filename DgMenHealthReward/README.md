# DgMen

Unified CounterStrikeSharp plugin for CS2. This project combines the original DgMen health reward feature with the spawn loadout functionality adapted from [Spawn-Loadout-GoldKingZ](https://github.com/oqyh/cs2-Spawn-Loadout-GoldKingZ) by Gold KingZ.

## Features

### Health rewards
- Headshot kill: configured HP reward (default 100).
- Body kill: configured HP reward (default 25).
- Health is capped at 100 HP.
- World kills, invalid attackers and suicides do not grant health.
- Private notification to the player receiving HP.
- Set either reward to 0 to disable it.

Health reward configuration remains at:
`game/csgo/addons/counterstrikesharp/configs/plugins/DgMenHealthReward/DgMenHealthReward.json`

### Spawn loadouts
- Separate weapon sets for CT and T.
- Map-specific settings and `ANY` fallback.
- VIP/admin flag restrictions for individual loadouts.
- Automatic grenade refills.
- Optional health and armor on spawn.
- Optional stripping, knife removal, buy-menu restrictions and ground weapon cleanup.
- Round restrictions, one-time-per-round loadouts and configurable give delay.
- In-game reload commands: `!loadouts`, `!loadout` and aliases.

Spawn loadout files are stored in the same plugin directory:
- `config/config.json` — reload permissions, chat commands and utility options.
- `config/Weapons_Settings.json` — weapon loadouts by map/team.
- `gamedata/Spawn_Loadout_gamedata.json` — GiveNamedItem2 signatures.
- `lang/en.json` — chat messages.

## Build

Requires .NET 10 SDK.

```bash
dotnet restore
dotnet build -c Release
```

This produces one plugin DLL: `DgMenHealthReward.dll`. There is no separate SpawnLoadout DLL.

## Install

Copy the built DLL and accompanying `config`, `gamedata`, and `lang` folders into:
`game/csgo/addons/counterstrikesharp/plugins/DgMenHealthReward/`

Keep the existing DgMenHealthReward installation folder so the current health-reward configuration remains in place. Restart the server or reload DgMenHealthReward after replacing the files.

The included Weapons_Settings.json is the upstream example configuration; review and customize it for your server before enabling loadouts.
