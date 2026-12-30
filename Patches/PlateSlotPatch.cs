using EFT.InventoryLogic;
using HarmonyLib;

namespace LMSP.Patches
{
    [HarmonyPatch(typeof(InventoryExtension), nameof(InventoryExtension.IsItemEquipped))]
    internal static class PlateSlotPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(Item item, ref bool __result)
        {
            if (item is CompoundItem compoundItem)
            {
                foreach (var slot in compoundItem.AllSlots)
                {
                    if (slot is ArmorSlot)
                    {
                        __result = false; // return false so that the armor slot acts as if its unequipped (like in stash)
                        return false;
                    }
                }
            }
            return true; // continue original logic for anything that is not an armor slot
        }
    }
}
