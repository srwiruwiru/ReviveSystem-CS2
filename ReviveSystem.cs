using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Core.Attributes;
using static CounterStrikeSharp.API.Core.Listeners;

using ReviveSystem.Utils;
using ReviveSystem.Configs;
using ReviveSystem.Managers;
using ReviveSystem.Models;
using ReviveSystem.Services;
using ReviveSystem.Services.ReviveProgress;

namespace ReviveSystem
{
    [MinimumApiVersion(381)]
    public partial class ReviveSystemBase : BasePlugin, IPluginConfig<BaseConfig>
    {
        public override string ModuleName => "ReviveSystem";
        public override string ModuleVersion => "0.2.0-beta";
        public override string ModuleAuthor => "luca.uy";
        public override string ModuleDescription => "Allows players to revive one of their teammates per round.";

        private readonly Dictionary<int, DateTime> LastBeaconTimes = new();
        private readonly Dictionary<int, DateTime> LastUpdateTimes = new();
        private const string LogCategory = "Core";
        private const PlayerButtons DefaultReviveButton = PlayerButtons.Use;
        private const string ReviveSoundEvent = "HealthShot.Pickup";
        private ReviveManager? _reviveManager;
        private ReviveProgressService? _reviveProgress;
        private bool _isReviveTickStopped;

        public required BaseConfig Config { get; set; }
        private PlayerButtons ReviveButtonFlag { get; set; } = DefaultReviveButton;

        public override void Load(bool hotReload)
        {
            _reviveProgress = new ReviveProgressService(Localizer, ResolveProgressDisplay(Config.Revive.ProgressDisplay));
            RegisterListener<OnMapStart>(OnMapStart);
            RegisterListener<OnTick>(OnTick);
        }

        public void OnConfigParsed(BaseConfig config)
        {
            Config = config;
            Utils.Logger.Config = config;
            ReviveButtonFlag = ResolveReviveButton(config.Revive.Button);
            _reviveManager = new ReviveManager(config.Permissions, this);
            Utils.Logger.LogDebug(LogCategory, $"Config loaded: button={ReviveButtonFlag}, holdTime={config.Revive.HoldTime}s, range={config.Revive.Range}, maxPerRound={config.Revive.MaxPerRound}");
        }

        private static PlayerButtons ResolveReviveButton(string buttonName)
        {
            if (PlayerUtils.TryParseButton(buttonName, out var button))
            {
                return button;
            }

            Utils.Logger.LogWarning(LogCategory, $"Unknown Revive.Button '{buttonName}', falling back to '{DefaultReviveButton}'");
            return DefaultReviveButton;
        }

        private static ReviveProgressDisplay ResolveProgressDisplay(string displayName)
        {
            if (Enum.TryParse<ReviveProgressDisplay>(displayName, ignoreCase: true, out var display) && Enum.IsDefined(display))
            {
                return display;
            }

            Utils.Logger.LogWarning(LogCategory, $"Unknown Revive.ProgressDisplay '{displayName}', falling back to '{ReviveProgressDisplay.CenterHtml}'");
            return ReviveProgressDisplay.CenterHtml;
        }

        // NOTE: The panel entity dies with the map
        private void OnMapStart(string mapName)
        {
            _reviveProgress?.ForgetLayout();
        }

        private void OnTick()
        {
            if (_isReviveTickStopped)
            {
                return;
            }

            try
            {
                UpdateRevivingPlayers();
                _reviveProgress?.CloseExpired();
            }
            catch (Exception exception)
            {
                StopReviveTick(exception);
            }
        }

        private void StopReviveTick(Exception exception)
        {
            _isReviveTickStopped = true;
            Utils.Logger.LogError(LogCategory, $"Revive tick failed and is stopped until the plugin is reloaded: {exception}");
            _reviveProgress?.Remove();
            // NOTE: Deferred because unhooking from inside a running hook invalidates the engine's callback list
            Server.NextFrame(() => RemoveListener<OnTick>(OnTick));
        }

        private void UpdateRevivingPlayers()
        {
            foreach (var player in Utilities.GetPlayers())
            {
                if (!player.IsValid || player.IsBot || !player.UserId.HasValue ||
                    !PlayerManager.PlayersInfo.ContainsKey(player.UserId.Value))
                {
                    continue;
                }

                if (!player.PawnIsAlive || !PlayerUtils.IsPlayerOnGround(player))
                {
                    continue;
                }

                var playerInfo = PlayerManager.PlayersInfo[player.UserId.Value];

                if (player.Buttons.HasFlag(ReviveButtonFlag))
                {
                    ProcessReviveAction(player, playerInfo);
                }
                else
                {
                    HandleReviveCancellation(player, playerInfo);
                }
            }
        }

        private void ProcessReviveAction(CCSPlayerController player, Models.PlayerInfo playerInfo)
        {
            var targetPlayer = FindTeammateCorpseInRange(player);

            if (targetPlayer == null)
            {
                HandleInvalidTarget(player, playerInfo);
                return;
            }

            if (playerInfo.ReviveCount >= Config.Revive.MaxPerRound)
            {
                HandleReviveLimitReached(player, playerInfo);
                return;
            }

            if (!playerInfo.UseStartTime.HasValue)
            {
                playerInfo.UseStartTime = DateTime.Now;
            }

            HandleReviveProgress(player, playerInfo, targetPlayer);
        }

        private Models.PlayerInfo? FindTeammateCorpseInRange(CCSPlayerController player)
        {
            foreach (var targetPlayer in PlayerManager.PlayersInfo.Values)
            {
                if (IsCorpseInRange(player, targetPlayer) && IsOnSameTeam(player, targetPlayer))
                {
                    return targetPlayer;
                }
            }

            return null;
        }

        private bool IsEnemyCorpseInRange(CCSPlayerController player)
        {
            foreach (var targetPlayer in PlayerManager.PlayersInfo.Values)
            {
                if (IsCorpseInRange(player, targetPlayer) && !IsOnSameTeam(player, targetPlayer))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsCorpseInRange(CCSPlayerController player, Models.PlayerInfo targetPlayer)
        {
            return targetPlayer.DiePosition.HasValue &&
                player.PlayerPawn?.Value != null &&
                DistanceUtils.CalculateDistance(player.PlayerPawn.Value.AbsOrigin, targetPlayer.DiePosition.Value.Position) <= Config.Revive.Range;
        }

        private static bool IsOnSameTeam(CCSPlayerController player, Models.PlayerInfo targetPlayer)
        {
            if (!targetPlayer.UserId.HasValue)
            {
                return false;
            }

            var targetController = Utilities.GetPlayerFromUserid(targetPlayer.UserId.Value);
            return targetController != null && targetController.IsValid && targetController.TeamNum == player.TeamNum;
        }

        private void HandleInvalidTarget(CCSPlayerController player, Models.PlayerInfo playerInfo)
        {
            var currentTime = DateTime.Now;
            var cooldownTime = TimeSpan.FromSeconds(1);

            if (!playerInfo.LastReviveLimitMessageTime.HasValue ||
                (currentTime - playerInfo.LastReviveLimitMessageTime.Value) >= cooldownTime)
            {
                if (IsEnemyCorpseInRange(player))
                {
                    player.PrintToChat($"{Localizer["prefix"]} {Localizer["DifferentTeam"]}");
                }
                playerInfo.LastReviveLimitMessageTime = currentTime;
            }
            playerInfo.UseStartTime = null;
        }

        private void HandleReviveLimitReached(CCSPlayerController player, Models.PlayerInfo playerInfo)
        {
            var currentTime = DateTime.Now;
            var cooldownTime = TimeSpan.FromSeconds(1);

            if (!playerInfo.LastReviveLimitMessageTime.HasValue ||
                (currentTime - playerInfo.LastReviveLimitMessageTime.Value) >= cooldownTime)
            {
                player.PrintToChat($"{Localizer["prefix"]} {Localizer["ReviveLimitReached"]}");
                playerInfo.LastReviveLimitMessageTime = currentTime;
            }
            playerInfo.UseStartTime = null;
        }

        private void HandleReviveProgress(CCSPlayerController player, Models.PlayerInfo playerInfo, Models.PlayerInfo targetPlayer)
        {
            int playerId = player.UserId!.Value;

            if (!LastBeaconTimes.TryGetValue(playerId, out var lastBeaconTime) ||
                (DateTime.Now - lastBeaconTime).TotalMilliseconds >= 1000)
            {
                BeaconService.DrawBeaconOnPlayer(player, this);
                SoundService.PlaySoundAroundPlayer(player, ReviveSoundEvent, Config.Revive.SoundRange);
                LastBeaconTimes[playerId] = DateTime.Now;
            }

            var pressDuration = (DateTime.Now - playerInfo.UseStartTime!.Value).TotalSeconds;
            if (!LastUpdateTimes.TryGetValue(playerId, out var lastUpdateTime) ||
                (DateTime.Now - lastUpdateTime).TotalMilliseconds >= 40)
            {
                _reviveProgress?.Show(player, targetPlayer.Name, pressDuration / Config.Revive.HoldTime);
                LastUpdateTimes[playerId] = DateTime.Now;
            }

            if (pressDuration >= Config.Revive.HoldTime && _reviveManager!.CanRevive(player, targetPlayer))
            {
                player.PrintToChat($"{Localizer["prefix"]} {string.Format(Localizer["ReviveComplete"], targetPlayer.Name)}");
                _reviveManager.RespawnPlayer(player, targetPlayer);
                playerInfo.UseStartTime = null;
                playerInfo.ReviveCount++;
            }
        }

        private void HandleReviveCancellation(CCSPlayerController player, Models.PlayerInfo playerInfo)
        {
            if (playerInfo.UseStartTime.HasValue)
            {
                if (FindTeammateCorpseInRange(player) != null)
                {
                    player.PrintToChat($"{Localizer["prefix"]} {Localizer["ReviveCancelled"]}");
                }

                playerInfo.UseStartTime = null;
            }
        }

        public override void Unload(bool hotReload)
        {
            RemoveListener<OnTick>(OnTick);
            RemoveListener<OnMapStart>(OnMapStart);
            _reviveProgress?.Remove();
        }
    }
}