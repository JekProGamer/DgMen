using System.Text.Json.Serialization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Config;
using CounterStrikeSharp.API.Modules.Utils;

namespace DgMenHealthReward;

public sealed class DgMenHealthRewardConfig : BasePluginConfig
{
    [JsonPropertyName("HeadshotReward")]
    public int HeadshotReward { get; set; } = 100;

    [JsonPropertyName("BodyKillReward")]
    public int BodyKillReward { get; set; } = 25;
}

public sealed class DgMenHealthReward : BasePlugin, IPluginConfig<DgMenHealthRewardConfig>
{
    public override string ModuleName => "DgMen Health Reward";
    public override string ModuleVersion => "1.1.0";
    public override string ModuleAuthor => "DgMen";
    public override string ModuleDescription => "Configurable health rewards for kills, with a 100 HP cap.";

    public DgMenHealthRewardConfig Config { get; set; } = new();

    public void OnConfigParsed(DgMenHealthRewardConfig config)
    {
        // Rewards are configurable from 0 to 100 HP. Zero disables that reward.
        config.HeadshotReward = Math.Clamp(config.HeadshotReward, 0, 100);
        config.BodyKillReward = Math.Clamp(config.BodyKillReward, 0, 100);
        Config = config;
    }

    public override void Load(bool hotReload)
    {
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeath);
    }

    private HookResult OnPlayerDeath(EventPlayerDeath gameEvent, GameEventInfo info)
    {
        var attacker = gameEvent.Attacker;
        var victim = gameEvent.Userid;

        // Ignore world damage, invalid attackers and suicides.
        if (attacker == null || !attacker.IsValid || victim == null ||
            attacker.UserId == victim.UserId)
        {
            return HookResult.Continue;
        }

        var pawn = attacker.PlayerPawn.Value;
        if (pawn == null || !pawn.IsValid || pawn.Health <= 0)
        {
            return HookResult.Continue;
        }

        var configuredReward = gameEvent.Headshot
            ? Config.HeadshotReward
            : Config.BodyKillReward;

        if (configuredReward <= 0)
        {
            return HookResult.Continue;
        }

        // Keep the existing 100 HP cap and calculate the amount actually granted.
        pawn.MaxHealth = 100;
        var previousHealth = pawn.Health;
        var newHealth = Math.Min(100, previousHealth + configuredReward);
        var grantedHealth = newHealth - previousHealth;

        if (grantedHealth <= 0)
        {
            return HookResult.Continue;
        }

        pawn.Health = newHealth;

        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iMaxHealth");

        // PrintToChat sends this notification only to the player who received HP.
        var reason = gameEvent.Headshot ? "за убийство в голову" : "за убийство в тело";
        attacker.PrintToChat($"{ChatColors.Default}[{ChatColors.Gold}Rez{ChatColors.Red}Top{ChatColors.Default}] {ChatColors.Yellow}❤️ {ChatColors.Green}+{grantedHealth} HP {ChatColors.Default}{reason}!");

        return HookResult.Continue;
    }
}
