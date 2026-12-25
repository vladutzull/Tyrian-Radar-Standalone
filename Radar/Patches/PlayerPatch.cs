using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Radar.Patches
{
    /// <summary>
    /// Lights a contact up when it fires, which is what Fire Mode displays instead of live positions.
    /// </summary>
    internal class PlayerOnMakingShotPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(Player), "OnMakingShot", new[] { typeof(IWeapon), typeof(Vector3) });

        [PatchPostfix]
        private static void Postfix(Player __instance, IWeapon weapon, Vector3 force)
        {
            if (__instance == null)
                return;

            InRaidRadarManager.LiveRadar?.UpdateFireTime(__instance.ProfileId);
        }
    }
}
