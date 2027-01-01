// Shopping rules (pure): how much an item is worth to a class, and the best affordable upgrade for one slot.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class EquipmentRules
    {
        // The item's stats scored like the class's quests: the average of its affinity categories' scores, or the plain
        // average of its stats if it has none.
        public static float Value(EquipmentData item, ClassData classData, QuestSettings quests)
        {
            if (!item)
                return 0f;

            var affinities = classData.CategoryAffinities;
            if (affinities.Count == 0)
                return item.Stats.Average;

            var total = affinities.Sum(category => QuestCalculator.StatScore(item.Stats, quests.Profile(category), quests));
            return total / affinities.Count;
        }
        
        // An adventurer only buys, starts with or is handed items of their own rank or lower. NOTE: The one rank rule — armory
        // racks and stands (build system) will use the same comparison against their own rank.
        public static bool RankAllows(GuildRank holderRank, EquipmentData item) => item && item.Rank <= holderRank;

        // // The best item for this slot that's on sale, usable, of the adventurer's rank or lower, affordable and strictly better
        // is compared with weapon + off-hand); null if none. Ties go to the cheaper item. NOTE: The off-hand takes off-hand items,
        // and one-handed weapons only once the main hand holds a weapon.
        public static EquipmentData BestUpgrade(Adventurer adventurer, EquipmentSlot slot, IReadOnlyList<EquipmentData> stock,
            int budget, QuestSettings quests)
        {
            var gear = adventurer.Equipment;
            var weapon = gear[EquipmentSlot.Weapon];
            if (slot == EquipmentSlot.Offhand && weapon && weapon.TwoHanded)
                return null;

            EquipmentData best = null;
            var bestGain = 0f;
            foreach (var item in stock)
            {
                if (!item.Fits(slot) || item.Price > budget || !item.CanBeUsedBy(adventurer.Class) ||
                    !RankAllows(adventurer.Rank, item))
                    continue;
                if (slot == EquipmentSlot.Offhand && item.Slot == EquipmentSlot.Weapon && !weapon)
                    continue;

                var current = Value(gear[slot], adventurer.Class, quests);
                if (item.TwoHanded)
                    current += Value(gear[EquipmentSlot.Offhand], adventurer.Class, quests);

                var gain = Value(item, adventurer.Class, quests) - current;
                if (gain <= 0.0001f)
                    continue;
                if (best && (gain < bestGain || (Mathf.Approximately(gain, bestGain) && item.Price >= best.Price)))
                    continue;

                best = item;
                bestGain = gain;
            }
            return best;
        }
    }
}