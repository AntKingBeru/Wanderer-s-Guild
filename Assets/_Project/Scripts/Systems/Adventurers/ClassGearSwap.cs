// Re-equips an adventurer for a new class: unusable items come off (their sell-back value is returned), then the new class's
// starter gear fills empty slots where it fits (two-handed weapons and off-hand items never share the hands).
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class ClassGearSwap
    {
        private static readonly EquipmentSlot[] Slots = { EquipmentSlot.Weapon, EquipmentSlot.Offhand, EquipmentSlot.Armor };

        /// <returns>Total sell-back value of the removed items (the caller pays it).</returns>
        public static int Apply(Adventurer adventurer, ClassData newClass, IReadOnlyDictionary<string, EquipmentData> items,
            float sellBackFraction)
        {
            var refund = 0;
            foreach (var slot in Slots)
            {
                var item = adventurer.Equipment[slot];
                if (!item || item.CanBeUsedBy(newClass))
                    continue;

                refund += (int)(item.Price * sellBackFraction);
                adventurer.Equipment.Set(slot, null);
            }

            // NOTE: Weapon first, so a starter off-hand sees whether the kept weapon is two-handed.
            var starter = StarterGear.For(newClass, adventurer.Rank, items.Values);
            foreach (var slot in Slots)
            {
                var item = starter[(int)slot];
                if (item && !adventurer.Equipment[slot] && adventurer.Equipment.CanHold(slot, item))
                    adventurer.Equipment.Set(slot, item);
            }
            return refund;
        }
    }
}