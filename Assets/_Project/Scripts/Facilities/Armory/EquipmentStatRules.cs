// Item stat rules (pure): no stat below 0, and at most the item's budget in all — its rank's budget, more for a two-handed item
// (GameConfig › Equipment).
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild
{
    public static class EquipmentStatRules
    {
        // Why these stats can't be saved on this item (empty = fine). twoHanded = what the type rules say (a Bow always is —
        // EquipmentTypeRules.IsTwoHanded). NOTE: For the studio's validator — settings null (no GameConfig prefab found in Edit
        // Mode) skips the budget check.
        public static List<string> Problems(StatBlock stats, GuildRank rank, bool twoHanded, EquipmentSettings settings)
        {
            List<string> problems = new();
            if (StatBlock.Order.Any(stat => stats[stat] < 0))
                problems.Add("Stats: no negative bonuses.");

            if (settings == null)
                return problems;

            var budget = settings.StatBudget(rank, twoHanded);
            if (stats.Total > budget)
                problems.Add($"Stats use {stats.Total} points — a rank {rank}{(twoHanded ? " two-handed" : string.Empty)} item " +
                             $"gets at most {budget}.");
            return problems;
        }
    }
}