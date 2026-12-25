using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Radar.Patches
{
    /// <summary>Installs the radar once a raid actually starts.</summary>
    public class GameStartPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(GameWorld), "OnGameStarted");

        [PatchPostfix]
        private static void Postfix(GameWorld __instance)
        {
            RadarPlugin.Log.LogInfo("Game started, loading radar hud");

            // Keep the manager on its own child object so destroying it can never destroy GameWorld.
            var managerObject = new GameObject("TyrianRadarManager");
            managerObject.transform.SetParent(__instance.gameObject.transform);
            managerObject.AddComponent<InRaidRadarManager>();
        }
    }
}
