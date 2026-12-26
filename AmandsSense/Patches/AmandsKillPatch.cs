using AmandsSense.Components;
using AmandsSense.Models;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace AmandsSense.Patches
{
    public class AmandsKillPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(Player), nameof(Player.OnBeenKilledByAggressor));
        }

        [PatchPostfix]
        public static void PatchPostFix(ref Player __instance, IPlayer aggressor, DamageInfo damageInfo, EBodyPart bodyPart, EDamageType lethalDamageType)
        {
            AmandsSenseClass.DeadPlayers.Add(new SenseDeadPlayer(__instance, aggressor));
        }
    }
}
