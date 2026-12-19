using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Utils;

using ReviveSystem.Utils;

namespace ReviveSystem.Services
{
    public static class SoundService
    {
        public static void PlaySoundAroundPlayer(CCSPlayerController player, string soundEventName, float range)
        {
            if (!player.IsValid) return;

            var pawn = player.PlayerPawn.Value;
            if (pawn == null || !pawn.IsValid) return;

            pawn.EmitSound(soundEventName, BuildListenersAround(player, pawn.AbsOrigin, range));
        }

        private static RecipientFilter BuildListenersAround(CCSPlayerController source, Vector? origin, float range)
        {
            var listeners = new RecipientFilter { source };

            foreach (var player in Utilities.GetPlayers())
            {
                if (player.Slot == source.Slot || !player.PawnIsAlive) continue;
                if (DistanceUtils.CalculateDistance(player.PlayerPawn.Value?.AbsOrigin, origin) > range) continue;

                listeners.Add(player);
            }

            return listeners;
        }
    }
}
