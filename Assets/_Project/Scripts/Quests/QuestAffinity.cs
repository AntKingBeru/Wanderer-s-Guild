// Category affinity (pure): the success-chance bonus a party gets (species +5%, class +7.5% per member, averaged over the party)
// and how much bigger an offer looks to one adventurer (class +15%, species +10%).
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class QuestAffinity
    {
        // One member's chance bonus for this category (a class with two affinities still counts once).
        public static float MemberChance(Adventurer adventurer, QuestCategory category, QuestSettings settings) =>
            (adventurer.Species.HasAffinity(category) ? settings.SpeciesAffinityChance : 0f) +
            (adventurer.Class.HasAffinity(category) ? settings.ClassAffinityChance : 0f);

        // NOTE: The average over the members, so one member with affinity matters less in a big party. No members = 0.
        public static float ChanceBonus(IReadOnlyCollection<Adventurer> members, QuestCategory category, QuestSettings settings)
        {
            if (members == null || members.Count == 0)
                return 0f;

            var total = members.Sum(member => MemberChance(member, category, settings));
            return total / members.Count;
        }

        // 1 + class bonus + species bonus (they add up: both = ×1.25).
        public static float AppealFactor(Adventurer adventurer, QuestCategory category, QuestSettings settings) =>
            1f + (adventurer.Class.HasAffinity(category) ? settings.ClassAffinityAppeal : 0f)
               + (adventurer.Species.HasAffinity(category) ? settings.SpeciesAffinityAppeal : 0f);
    }
}