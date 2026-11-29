# DgMen Health Reward

A CounterStrikeSharp plugin for CS2.

## Rules
- Headshot kill: grants the configured amount of HP (default: 100).
- Body kill: grants the configured amount of HP (default: 25).
- Health is capped at 100 HP.
- World kills, invalid attackers and suicides do not grant health.
- A private chat notification is sent only to the player who received HP. The `[RezTop]` prefix uses orange `Rez` and red `Top` with white brackets; the heart is yellow, the restored HP amount is green, and the remaining text is white.
- Setting a reward to 0 disables that reward.

## Configuration

CounterStrikeSharp automatically creates the plugin configuration file on first load:

`game/csgo/addons/counterstrikesharp/configs/plugins/DgMenHealthReward/DgMenHealthReward.json`

Example:

```json
{
  "HeadshotReward": 100,
  "BodyKillReward": 25
}
```

Change either value to an integer from 0 to 100. Save the file and reload the plugin (or restart the server) for the changes to take effect. The 100 HP health cap is unchanged.

## Install
1. Build with the .NET 10 SDK:
   `dotnet restore`
   `dotnet build -c Release`
2. Copy `bin/Release/net10.0/DgMenHealthReward.dll` to:
   `game/csgo/addons/counterstrikesharp/plugins/DgMenHealthReward/`
3. Restart the server or reload the plugin.

## Notes
This repository contains source code. The DLL must be built before installation. Test on your server's installed CounterStrikeSharp version before using it in production.
