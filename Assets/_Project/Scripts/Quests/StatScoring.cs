// A stat block's fit for a quest category: the weighted average of its six stats (preferred counts more, not-preferred less).
namespace WanderersGuild
{
    public static class StatScoring
    {
        // NOTE: Σ(weight × stat) ÷ Σ weights, so a perfectly even block scores its average in every category. The same stat as
        // preferred and not-preferred = a balanced category (the plain average).
        public static float Weighted(StatBlock stats, StatType preferred, StatType notPreferred, float preferredWeight,
            float notPreferredWeight)
        {
            if (preferred == notPreferred)
                return stats.Average;

            var sum = 0f;
            var weights = 0f;
            var order = StatBlock.Order;
            foreach (var stat in order)
            {
                var weight = stat == preferred ? preferredWeight : stat == notPreferred ? notPreferredWeight : 1f;
                sum += weight * stats[stat];
                weights += weight;
            }
            return weights > 0f ? sum / weights : 0f;
        }
    }
}