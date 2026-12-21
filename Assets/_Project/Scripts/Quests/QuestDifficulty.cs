// Quest difficulty (pure): one member's share of a quest of a given rank — the average stat of an adventurer at the rank's par
// level wearing a typical set of the rank's gear, who'd have Chance At Even (70%).
namespace WanderersGuild
{
    public static class QuestDifficulty
    {
        // NOTE: base stat + (par level × points per level + typical gear items × the rank's item budget) ÷ 6 stats. Affinity, morale,
        // teamwork and potions are left out on purpose — they're what lifts a party above par.
        public static float PerMember(GuildRank rank, QuestSettings quests, AdventurerSettings adventurers, EquipmentSettings equipment) =>
            adventurers.BaseStat + (quests.ParLevel(rank) * quests.PointsPerLevel +
                                    quests.TypicalGearItems * equipment.StatBudget(rank, false)) / StatBlock.Count;

        public static float PerMember(GuildRank rank, GameConfig config) =>
            PerMember(rank, config.Quests, config.Adventurers, config.Equipment);
    }
}