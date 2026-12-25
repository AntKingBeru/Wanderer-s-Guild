// Promotion rules (pure): whether an adventurer can take the next rank's exam, its fee, and the solo pass chances used by
// exams (eased by the exam scale) and class trials (stats + Well fed vs a rank's per-member difficulty).
namespace WanderersGuild
{
    public static class PromotionRules
    {
        // NOTE: Check order = what the player most needs to know first: busy, class cap, progress, level, guild rank, gold.
        public static PromotionCheck Check(Adventurer adventurer, GuildRank guildRank, long guildGold, PromotionSettings settings)
        {
            if (adventurer.Rank >= GuildRank.National)
                return PromotionCheck.HighestRank();

            var target = adventurer.Rank + 1;
            var fee = settings.Fee(target);

            switch (adventurer.Status)
            {
                case AdventurerStatus.InExam:
                    return PromotionCheck.Blocked(target, fee, "Taking an exam");
                case AdventurerStatus.InTrial:
                    return PromotionCheck.Blocked(target, fee, "Taking a class trial");
            }

            if (adventurer.Status != AdventurerStatus.Idle)
                return PromotionCheck.Blocked(target, fee, "Busy with a quest");

            var cap = adventurer.Class.MaxRank;
            if (target > cap)
                return PromotionCheck.Blocked(target, fee, $"{adventurer.Class.DisplayName} can't rank above {cap}: advance class first");

            if (adventurer.RankProgress < settings.ProgressRequired)
                return PromotionCheck.Blocked(target, fee, "Needs more rank progress");

            var minLevel = LevelRules.MinExamLevel(adventurer, target, settings);
            if (adventurer.Level < minLevel)
                return PromotionCheck.Blocked(target, fee, $"Needs level {minLevel}");
            if (target > guildRank)
                return PromotionCheck.Blocked(target, fee, $"Guild must be Rank {target}");
            return guildGold < fee ? PromotionCheck.Blocked(target, fee, $"Exam fee {fee:N0}g: not enough gold") : PromotionCheck.Eligible(target, fee);
        }

        // Solo pass chance for a class trial: the full difficulty of one member of the given rank (QuestDifficulty).
        // NOTE: Rolled when they return; supper never touches someone away, so the buff they left with is the one that counts.
        public static float ExamChance(Adventurer adventurer, GuildRank against, GameConfig config) =>
            SoloChance(adventurer, QuestDifficulty.PerMember(against, config), config.Quests);

        // Solo pass chance for a promotion exam: the target rank's per-member difficulty × the exam scale (easier than a quest).
        public static float PromotionExamChance(Adventurer adventurer, GuildRank target, GameConfig config, PromotionSettings settings) =>
            SoloChance(adventurer, QuestDifficulty.PerMember(target, config) * settings.ExamDifficultyScale, config.Quests);
        
        // NOTE: All six stats weighted evenly, × (1 + Well fed) — the quest formula for one member.
        private static float SoloChance(Adventurer adventurer, float difficulty, QuestSettings quests)
        {
            var power = adventurer.Stats.Average * (1f + adventurer.WellFedBonus);
            return QuestCalculator.SuccessChance(power, difficulty, quests);
        }
    }
}