// Level rules (pure): the level a promotion exam needs — near the top of the adventurer's current rank.
namespace WanderersGuild
{
    public static class LevelRules
    {
        // NOTE: The current rank's cap minus ExamLevelShare of it, rounded half up (F 25 → 22, D 55 → 49); National needs the
        // highest level. Math.Round(AwayFromZero), not Mathf.RoundToInt — that one rounds 2.5 down to 2.
        public static int MinExamLevel(Adventurer adventurer, GuildRank target, PromotionSettings settings)
        {
            if (target >= GuildRank.National)
                return adventurer.MaxLevel;
            if (target <= GuildRank.F)
                return 1;

            var cap = adventurer.LevelCapFor(target - 1);
            var margin = (int)System.Math.Round(cap * (double)settings.ExamLevelShare, System.MidpointRounding.AwayFromZero);
            return System.Math.Max(1, cap - margin);
        }
    }
}