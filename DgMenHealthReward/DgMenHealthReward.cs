using System.Text.Json.Serialization;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Config;
using CounterStrikeSharp.API.Modules.Utils;
using Spawn_Loadout_GoldKingZ;
using Spawn_Loadout_GoldKingZ.Config;

namespace DgMenHealthReward;

public sealed class DgMenHealthRewardConfig : BasePluginConfig
{
    [JsonPropertyName("HeadshotReward")]
    public int HeadshotReward { get; set; } = 100;

    [JsonPropertyName("BodyKillReward")]
    public int BodyKillReward { get; set; } = 25;
}

public sealed partial class DgMenHealthReward : BasePlugin, IPluginConfig<DgMenHealthRewardConfig>
{
    public override string ModuleName => "DgMen Health Reward";
    public override string ModuleVersion => "1.2.0";
    public override string ModuleAuthor => "DgMen";
    public override string ModuleDescription => "DgMen: health rewards and configurable spawn loadouts.";

    public static DgMenHealthReward Instance { get; private set; } = null!;
    public Globals g_Main = new();
    private readonly PlayerChat _PlayerChat = new();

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
        Instance = this;
        RegisterEventHandler<EventPlayerDeath>(OnPlayerDeath);

        Configs.Load(ModuleDirectory);
        Configs.Shared.CookiesModule = ModuleDirectory;
        Configs.Shared.StringLocalizer = Localizer;

        _ = Task.Run(async () => await Helper.DownloadMissingFiles());
        Configs.Shared.CustomFunctions = new CustomGameData();

        RegisterEventHandler<EventPlayerSpawn>(OnEventPlayerSpawn, HookMode.Post);
        RegisterEventHandler<EventGrenadeThrown>(OnEventGrenadeThrown, HookMode.Post);
        RegisterEventHandler<EventPlayerDisconnect>(OnPlayerDisconnect);
        RegisterListener<Listeners.OnMapStart>(OnMapStart);
        RegisterListener<Listeners.OnMapEnd>(OnMapEnd);
        RegisterEventHandler<EventRoundStart>(OnEventRoundStart);
        RegisterEventHandler<EventRoundPrestart>(OnEventRoundPrestart, HookMode.Pre);
        AddCommandListener("say", OnPlayerChat, HookMode.Post);
        AddCommandListener("say_team", OnPlayerChatTeam, HookMode.Post);

        if (hotReload)
        {
            Helper.SetValues();
            Helper.ClearMapCommands(g_Main.ForceRemoveServerCommands, g_Main.ForceRemoveClientCommands);
        }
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
    public override void Unload(bool hotReload)
    {
        Helper.ClearVariables();
    }
}
