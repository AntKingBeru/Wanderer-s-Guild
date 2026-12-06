// A class's starting gear, from the equipment itself: per slot, the starter-only item (Armory level 0) the class can use.
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    // NOTE: An item that lists the class by id beats one open to every class; then the cheaper; then the lower id. A two-handed
    // starter weapon leaves the offhand empty.
    public static class StarterGear
    {
        private static readonly EquipmentSlot[] Slots = { EquipmentSlot.Weapon, EquipmentSlot.Offhand, EquipmentSlot.Armor };

        public static List<EquipmentData> For(ClassData classData, IEnumerable<EquipmentData> items)
        {
            List<EquipmentData> gear = new();
            if (classData == null || items == null)
                return gear;

            List<EquipmentData> all = new(items);
            foreach (var slot in Slots)
            {
                EquipmentData best = null;
                foreach (var item in all.Where(item => item != null && !item.IsSoldInArmory && item.Slot == slot && item.CanBeUsedBy(classData))
                             .Where(item => best == null || IsBetter(item, best, classData)))
                {
                    best = item;
                }

                if (best != null)
                    gear.Add(best);
            }

            if (gear.Exists(item => item.TwoHanded))
                gear.RemoveAll(item => item.Slot == EquipmentSlot.Offhand);
            return gear;
        }

        private static bool IsBetter(EquipmentData item, EquipmentData best, ClassData classData)
        {
            var listed = Lists(item, classData);
            if (listed != Lists(best, classData))
                return listed;
            if (item.Price != best.Price)
                return item.Price < best.Price;
            return string.CompareOrdinal(item.Id, best.Id) < 0;
        }

        private static bool Lists(EquipmentData item, ClassData classData) => item.ClassIds.Any(id => string.Equals(id, classData.Id, StringComparison.Ordinal));
    }
}