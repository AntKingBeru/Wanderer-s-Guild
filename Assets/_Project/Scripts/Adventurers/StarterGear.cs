// A class's starting gear, from the equipment itself: per slot, the cheapest starter-only item (armory level 0) of a type the class
// can use and of the adventurer's rank or lower — returned by slot index, ready for AdventurerEquipment.Load.
using System.Collections.Generic;

namespace WanderersGuild
{
    // NOTE: Only items whose own slot it is (no off-hand weapons to start with); cheaper first, then the lower id. A two-handed
    // starter weapon leaves the off-hand empty.
    public static class StarterGear
    {
        public static EquipmentData[] For(ClassData classData, GuildRank rank, IEnumerable<EquipmentData> items)
        {
            var gear = new EquipmentData[AdventurerEquipment.SlotCount];
            if (!classData || items == null)
                return gear;

            foreach (var item in items)
            {
                if (!item || item.IsSoldInArmory || !item.CanBeUsedBy(classData) || !EquipmentRules.RankAllows(rank, item))
                    continue;

                var index = (int)item.Slot;
                if (!gear[index] || IsBetter(item, gear[index]))
                    gear[index] = item;
            }

            var weapon = gear[(int)EquipmentSlot.Weapon];
            if (weapon && weapon.TwoHanded)
                gear[(int)EquipmentSlot.Offhand] = null;
            return gear;
        }

        private static bool IsBetter(EquipmentData item, EquipmentData best) =>
            item.Price != best.Price ? item.Price < best.Price : string.CompareOrdinal(item.Id, best.Id) < 0;
    }
}