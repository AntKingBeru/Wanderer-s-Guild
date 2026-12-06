// Class advancement rules (pure): who's at their class cap, which upgrades they may take, the fee and the trial's pass chance.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class AdvancementRules
    {
        // At the rank's level cap AND at the class's max rank — upgrading is the only way forward.
        public static bool IsAtClassCap(Adventurer adventurer) =>
            adventurer.IsAtLevelCap && adventurer.Rank >= adventurer.Class.MaxRank;

        // The trial fee: the next rank's promotion fee × the multiplier.
        public static long Fee(Adventurer adventurer, PromotionSettings promotion, AdvancementSettings settings) =>
            (long)Mathf.Round(promotion.Fee(NextRank(adventurer.Rank)) * settings.FeeMultiplier);

        // NOTE: Order = what the player most needs to know first: busy, upgrades exist, guild rank, gold. Options = the classes
        // that upgrade from the current one, the guild having reached their min rank.
        public static AdvancementCheck Check(Adventurer adventurer, GuildRank guildRank, long guildGold,
                                             PromotionSettings promotion, AdvancementSettings settings,
                                             IReadOnlyDictionary<string, ClassData> classes)
        {
            if (!IsAtClassCap(adventurer))
                return AdvancementCheck.NotAtCap();

            var fee = Fee(adventurer, promotion, settings);
            if (adventurer.Status == AdventurerStatus.InTrial)
                return AdvancementCheck.Blocked(fee, "Taking a class trial");
            if (adventurer.Status != AdventurerStatus.Idle)
                return AdvancementCheck.Blocked(fee, "Busy");

            var upgrades = ClassDatabase.UpgradesOf(adventurer.Class.Id, classes.Values);
            if (upgrades.Count == 0)
                return AdvancementCheck.Blocked(fee, "No further class");

            List<ClassData> options = new();
            var lowestNeeded = GuildRank.National;
            foreach (var option in upgrades)
            {
                if (option.MinRank <= guildRank)
                    options.Add(option);
                else if (option.MinRank < lowestNeeded)
                    lowestNeeded = option.MinRank;
            }

            if (options.Count == 0)
                return AdvancementCheck.Blocked(fee, $"Guild must be Rank {lowestNeeded}");
            return guildGold < fee
                ? AdvancementCheck.Blocked(fee, $"Trial fee {fee:N0}g: not enough gold")
                : AdvancementCheck.Eligible(options, fee);
        }

        // Pass chance: the solo exam formula against their CURRENT rank (upgrading doesn't raise the rank — they're proving the
        // rank they hold, at their class's cap).
        public static float TrialChance(Adventurer adventurer, QuestSettings quests) =>
            PromotionRules.ExamChance(adventurer, adventurer.Rank, quests);

        private static GuildRank NextRank(GuildRank rank) => rank >= GuildRank.National ? GuildRank.National : rank + 1;
    }
}