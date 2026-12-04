using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Memory;
using CounterStrikeSharp.API.Modules.Memory.DynamicFunctions;

using ReviveSystem.Configs;
using ReviveSystem.Models;
using ReviveSystem.Utils;

namespace ReviveSystem.Managers
{
    public class ReviveManager
    {
        private const string LogCategory = "Revive";
        private static MemoryFunctionVoid<CBasePlayerController, CCSPlayerPawn, bool, bool>? _cBasePlayerControllerSetPawnFunc;
        private readonly PermissionsConfig _config;
        private readonly BasePlugin _plugin;

        public ReviveManager(PermissionsConfig config, BasePlugin plugin)
        {
            _config = config;
            _plugin = plugin;

            _cBasePlayerControllerSetPawnFunc = new MemoryFunctionVoid<CBasePlayerController, CCSPlayerPawn, bool, bool>(
                GameData.GetSignature("CBasePlayerController_SetPawn")
            );
        }

        public bool CanRevive(CCSPlayerController player, PlayerInfo targetPlayer)
        {
            if (IsRestricted(_config.CanReviveOthersFlag) &&
                !PlayerUtils.HasAnyPermission(player, _config.CanReviveOthersFlag))
            {
                Logger.LogDebug(LogCategory, $"{player.PlayerName} lacks any of '{string.Join(", ", _config.CanReviveOthersFlag)}' to revive others");
                player.PrintToChat($"{_plugin.Localizer["prefix"]} {_plugin.Localizer["NoPermissions"]}");
                return false;
            }

            if (IsRestricted(_config.CanBeRevivedFlag))
            {
                var targetPlayerController = Utilities.GetPlayers().FirstOrDefault(p => p.UserId == targetPlayer.UserId);
                if (targetPlayerController == null || !PlayerUtils.HasAnyPermission(targetPlayerController, _config.CanBeRevivedFlag))
                {
                    Logger.LogDebug(LogCategory, $"{targetPlayer.Name} lacks any of '{string.Join(", ", _config.CanBeRevivedFlag)}' or is not connected, cannot be revived");
                    player.PrintToChat($"{_plugin.Localizer["prefix"]} {string.Format(_plugin.Localizer["TargetNoPermissions"], targetPlayer.Name)}");
                    return false;
                }
            }

            if (!player.PawnIsAlive)
            {
                return false;
            }

            return true;
        }

        private static bool IsRestricted(List<string> flags)
        {
            return !flags.TrueForAll(string.IsNullOrWhiteSpace);
        }

        public void RespawnPlayer(CCSPlayerController caller, PlayerInfo targetPlayerInfo)
        {
            var player = Utilities.GetPlayers().FirstOrDefault(p => p.UserId == targetPlayerInfo.UserId);
            if (player == null || player.PlayerPawn?.Value == null || !player.PlayerPawn.IsValid)
            {
                Logger.LogWarning(LogCategory, $"Could not respawn {targetPlayerInfo.Name} (user id {targetPlayerInfo.UserId}): controller or pawn is no longer valid");
                return;
            }

            var playerPawn = player.PlayerPawn.Value;
            _cBasePlayerControllerSetPawnFunc?.Invoke(player, playerPawn, true, false);

            VirtualFunction.CreateVoid<CCSPlayerController>(player.Handle, GameData.GetOffset("CCSPlayerController_Respawn"))(player);

            if (targetPlayerInfo.DiePosition.HasValue)
            {
                var diePosition = targetPlayerInfo.DiePosition.Value;
                playerPawn.Teleport(diePosition.Position, diePosition.Angle);
            }

            targetPlayerInfo.DiePosition = null;
            Logger.LogDebug(LogCategory, $"{caller.PlayerName} revived {targetPlayerInfo.Name}");
        }
    }
}