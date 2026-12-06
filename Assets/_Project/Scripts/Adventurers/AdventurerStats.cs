// The stat formula: base + level × species boost + class growth (every level's class points, in the class held then), each ≥ 1.
namespace WanderersGuild
{
    public static class AdventurerStats
    {
        public const int MinimumStat = 1;

        public static StatBlock Compute(SpeciesData species, int level, StatBlock classGrowth, int baseStat)
        {
            StatBlock start = new(baseStat, baseStat, baseStat, baseStat, baseStat, baseStat);
            return (start + species.StatBoost * level + classGrowth).AtLeast(MinimumStat);
        }
    }
}