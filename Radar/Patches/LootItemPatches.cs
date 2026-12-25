using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace Radar.Patches
{
    /// <summary>
    /// Registers loot the game spawns mid-raid: player drops, airdrops, gear from freshly killed bots
    /// and other loose items initialized after the radar's initial scan.
    /// </summary>
    internal class LootItemAddPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(LootItem), "Init", new[]
            {
                typeof(Item),
                typeof(string),
                typeof(GameWorld),
                typeof(bool),
                typeof(Il2CppReferenceArray<MongoID>),
                typeof(string),
                typeof(bool),
            });

        [PatchPostfix]
        private static void Postfix(LootItem __instance)
        {
            Item item = __instance.Item;
            Transform transform = __instance.TrackableTransform;
            if (item == null || transform == null) return;

            string id = __instance.ItemId;
            if (string.IsNullOrEmpty(id)) id = item.Id;

            // The transform has not settled at this point, hence lazyUpdate.
            InRaidRadarManager.LiveRadar?.AddLoot(id, item, transform, true);
        }
    }

    /// <summary>Drops the blip for loot that has been picked up or otherwise removed from the world.</summary>
    internal class LootItemRemovePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            AccessTools.Method(typeof(GameWorld), "DestroyLoot", new[] { typeof(IKillable) });

        [PatchPrefix]
        private static void Prefix(object loot)
        {
            // Prefix, because the item still has to be resolvable while it is being destroyed.
            if (loot is LootItem lootItem)
                InRaidRadarManager.LiveRadar?.RemoveLoot(lootItem.ItemId);
        }
    }
}
