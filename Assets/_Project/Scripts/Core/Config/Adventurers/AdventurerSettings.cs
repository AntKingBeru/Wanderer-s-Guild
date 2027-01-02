// Config section for Adventurers: its values are the AdventurerSettings asset in Data/Config/Adventurers, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class AdventurerSettings : ConfigSection
    {
        [Tooltip("Class and species databases (the Data Studio writes them at Assets/_Project/Data/Databases).")]
        [SerializeField] private ClassDatabase classDatabase;
        [SerializeField] private SpeciesDatabase speciesDatabase;

        [Tooltip("Fallback names for species without their own list (SpeciesData › Name List).")]
        [SerializeField] private AdventurerNameList nameList;
        [Tooltip("Longest full name: a family name or epithet that would pass it is left off (the roster and cards clip long names).")]
        [SerializeField, Range(8, 32)] private int maxNameLength = 16;
        [Tooltip("Given names handed out recently are avoided for this many new names (declined applicants included).")]
        [SerializeField, Range(0, 60)] private int recentNameMemory = 20;

        [Tooltip("Chance of one arrival each dawn, by reputation level: Despised, Distrusted, Neutral, Respected, Renowned.")]
        [SerializeField] private float[] arrivalChanceByReputation = { 0.15f, 0.30f, 0.50f, 0.70f, 0.90f };

        [Tooltip("Highest level an arrival can have, by reputation level (arrivals are level 1 to this; capped by the XP table).")]
        [SerializeField] private int[] maxArrivalLevelByReputation = { 1, 2, 3, 5, 8 };

        [Tooltip("Starting wealth = a random amount in this range × the adventurer's level.")]
        [SerializeField] private Vector2Int wealthPerLevel = new(20, 60);

        [Header("Levels")]
        [Tooltip("Every stat before species and class growth.")]
        [SerializeField, Min(0)] private int baseStat = 5;
        [Tooltip("Highest level for each adventurer rank, F → National. XP stops there until the next promotion.")]
        [SerializeField] private int[] levelCapByRank = { 25, 40, 55, 70, 80, 90, 99, 99 };

        [SerializeField] private ExperienceTable experience = new();

        public ClassDatabase ClassDatabase => classDatabase;
        public SpeciesDatabase SpeciesDatabase => speciesDatabase;
        public AdventurerNameList NameList => nameList;
        public int MaxNameLength => maxNameLength;
        public int RecentNameMemory => recentNameMemory;
        public Vector2Int WealthPerLevel => new(Mathf.Max(0, wealthPerLevel.x), Mathf.Max(wealthPerLevel.x, wealthPerLevel.y));
        public int BaseStat => baseStat;
        public ExperienceTable Experience => experience;
        
        // NOTE: The XP table is built from its fields, so it's rebuilt after an inspector edit.
        protected override void ClearCaches() => experience?.ClearCache();

        // The rank's level cap (within 1…the table's highest level).
        public int LevelCap(GuildRank rank) =>
            Mathf.Clamp(levelCapByRank is { Length: > 0 } ? levelCapByRank[Mathf.Clamp((int)rank, 0, levelCapByRank.Length - 1)]
                : experience.MaxLevel, 1, experience.MaxLevel);

        public float ArrivalChance(ReputationLevel level) => ByLevel(arrivalChanceByReputation, level, 0.5f);

        public int MaxArrivalLevel(ReputationLevel level) =>
            Mathf.Clamp(ByLevel(maxArrivalLevelByReputation, level, 1), 1, LevelCap(GuildRank.F));

        private static T ByLevel<T>(T[] values, ReputationLevel level, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp((int)level, 0, values.Length - 1)];
    }
}
