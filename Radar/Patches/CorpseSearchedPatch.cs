using EFT;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Patching;
using System.Reflection;

namespace Radar.Patches
{
    /// <summary>
    /// Marks the dead-player blip as searched as soon as the body is searched - the moment the loot
    /// window opens - rather than once its first item is taken, so the grey corpse X clears
    /// immediately and searched bodies can be told apart from untouched ones.
    /// </summary>
    internal class CorpseSearchedPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod() =>
            typeof(EftGamePlayerOwner).GetMethod(
                nameof(EftGamePlayerOwner.ShowInventoryScreenLoot),
                BindingFlags.Public | BindingFlags.Instance)!;

        [PatchPostfix]
        private static void Postfix(CompoundItem loot)
        {
            if (loot == null) return;

            IItemOwner owner = loot.Owner;
            if (owner == null) return;

            CorpseItemController? corpseController = owner.TryCast<CorpseItemController>();
            if (corpseController != null)
                InRaidRadarManager.LiveRadar?.MarkCorpseSearched(corpseController.KilledProfileID);
        }
    }
}
