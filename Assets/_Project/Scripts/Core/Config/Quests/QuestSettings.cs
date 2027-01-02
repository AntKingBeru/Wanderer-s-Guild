// Config section for Quests: its values are the QuestSettings asset in Data/Config/Quests, edited in the Game Config window.
using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    public class QuestSettings : ConfigSection
    {
        [Tooltip("Per category: the stat that counts most and least in party power. The same stat twice = balanced." +
                 "Dungeon requests set their own stats; their entry is the fallback.")]
        private static readonly CategoryProfile[] DefaultProfiles =
        {
            new(QuestCategory.Combat, StatType.Strength, StatType.Charm),
            new(QuestCategory.Exploration, StatType.Agility, StatType.Faith),
            new(QuestCategory.Escort, StatType.Vitality, StatType.Intelligence),
            new(QuestCategory.Investigation, StatType.Intelligence, StatType.Vitality),
            new(QuestCategory.Gathering, StatType.Faith, StatType.Agility),
            new(QuestCategory.Diplomacy, StatType.Charm, StatType.Strength),
            new(QuestCategory.Dungeon, StatType.Strength, StatType.Charm)
        };

        [Header("Quest board")]
        [Tooltip("Slots on the quest board, how many are open at rank F, and how many each rank above F opens.")]
        [SerializeField, Range(1, 20)] private int boardSlots = 10;
        [SerializeField, Range(1, 20)] private int baseOpenSlots = 3;
        [SerializeField, Range(0, 5)] private int slotsPerRank = 1;

        [Header("Posting terms")]
        [Tooltip("Reward share offered to the party (% of the request's gold): min, max, step, default. The guild keeps the rest.")]
        [SerializeField, Range(0, 100)] private int minRewardShare = 50;
        [SerializeField, Range(0, 100)] private int maxRewardShare = 100;
        [SerializeField, Range(1, 50)] private int rewardShareStep = 10;
        [SerializeField, Range(0, 100)] private int defaultRewardShare = 70;

        [Tooltip("The quest's minimum adventurer rank can be set this many ranks below / above the request's rank.")]
        [SerializeField, Range(0, 7)] private int ranksBelowRequest = 1;
        [SerializeField, Range(0, 7)] private int ranksAboveRequest = 1;

        [Tooltip("Party size limits: lower-rank quests, and quests from this rank up. 1 allows solo quests.")]
        [SerializeField] private Vector2Int lowerRankPartySize = new(1, 5);
        [SerializeField] private Vector2Int higherRankPartySize = new(1, 7);
        [SerializeField] private GuildRank higherRankFrom = GuildRank.B;

        [Header("Sign-up")]
        [Tooltip("Gold per member an adventurer expects from a quest, by their rank F → National.")]
        [SerializeField] private int[] expectedGoldByRank = { 12, 20, 35, 59, 100, 170, 289, 491 };
        [Tooltip("Affinity for the quest's category makes an offer look bigger: class / species (they add up).")]
        [SerializeField, Range(0f, 1f)] private float classAffinityAppeal = 0.15f;
        [SerializeField, Range(0f, 1f)] private float speciesAffinityAppeal = 0.10f;

        [Header("Categories")]
        [Tooltip("Per category: the stat that counts most and least in party power, and its base days. The same stat twice = " +
                 "balanced. Dungeon requests set their own stats; their entry is the fallback.")]
        [SerializeField] private CategoryProfile[] categoryProfiles = (CategoryProfile[])DefaultProfiles.Clone();
        [Tooltip("How much the preferred / not-preferred stat counts in party power (every other stat counts 1).")]
        [SerializeField, Min(1f)] private float preferredWeight = 1.5f;
        [SerializeField, Range(0f, 1f)] private float notPreferredWeight = 0.5f;

        [Header("Trip length")]
        [Tooltip("A trip takes the request's Duration × (Base Share + Chance Share × the chance of the outcome that didn't " +
                 "happen) — the likelier the result, the sooner they're back — then ± Variation at random.")]
        [SerializeField, Range(0f, 1f)] private float tripBaseShare = 0.15f;
        [SerializeField, Range(0f, 1f)] private float tripChanceShare = 0.35f;
        [SerializeField, Range(0f, 0.5f)] private float tripVariation = 0.1f;
        [Tooltip("The shortest a trip can be (in-game hours).")]
        [SerializeField, Range(1, 72)] private int minTripHours = 12;

        [Header("Difficulty")]
        [Tooltip("Par level per quest rank F → National: an adventurer of this level wearing a typical set of the rank's gear has " +
                 "Chance At Even against one member's share. F is low so a new guild's first adventurers can succeed.")]
        [SerializeField] private int[] parLevelByRank = { 3, 32, 47, 62, 75, 85, 94, 99 };
        [Tooltip("Stat points an adventurer gains per level on average (species boost + class growth, 3 + 3).")]
        [SerializeField, Min(1f)] private float pointsPerLevel = 6f;
        [Tooltip("A typical set of gear, in items at the rank's stat budget (weapon and armor, plus an off-hand or the extra of a " +
                 "two-handed weapon).")]
        [SerializeField, Range(0f, 4f)] private float typicalGearItems = 2.75f;

        [Header("Affinity")]
        [Tooltip("Success chance per member with affinity for the quest's category — species / class. The party gets the average.")]
        [SerializeField, Range(0f, 0.5f)] private float speciesAffinityChance = 0.05f;
        [SerializeField, Range(0f, 0.5f)] private float classAffinityChance = 0.075f;
        [Tooltip("Success chance when party power equals difficulty, and how much it moves per 1.0 of power ÷ difficulty.")]
        [SerializeField, Range(0f, 1f)] private float chanceAtEven = 0.7f;
        [SerializeField, Min(0f)] private float chancePerRatio = 0.7f;
        [SerializeField, Range(0f, 1f)] private float minChance = 0.05f;
        [SerializeField, Range(0f, 1f)] private float maxChance = 0.95f;

        [Header("Outcome")]
        [Tooltip("XP per member and guild rank points on success, by quest rank F → National.")]
        [SerializeField] private long[] experienceByRank = { 200, 400, 800, 1600, 3200, 6400, 12800, 25600 };
        [SerializeField] private long[] rankPointsByRank = { 10, 20, 40, 80, 160, 320, 640, 1280 };
        [Tooltip("Reputation on success / failure. (Expiry and cancel use GameConfig › Requests: −2 / −1.)")]
        [SerializeField] private int successReputation = 2;
        [SerializeField] private int failureReputation = -3;

        [NonSerialized] private bool _warnedMissingProfile;

        public int BoardSlots => boardSlots;
        public int MinRewardShare => Mathf.Min(minRewardShare, maxRewardShare);
        public int MaxRewardShare => Mathf.Max(minRewardShare, maxRewardShare);
        public int RewardShareStep => rewardShareStep;
        public int DefaultRewardShare => SnapShare(defaultRewardShare);
        public float PreferredWeight => preferredWeight;
        public float NotPreferredWeight => notPreferredWeight;
        public float TripBaseShare => tripBaseShare;
        public float TripChanceShare => tripChanceShare;
        public float TripVariation => tripVariation;
        public long MinTripMinutes => (long)minTripHours * GameCalendar.MinutesPerHour;
        public float ChanceAtEven => chanceAtEven;
        public float ChancePerRatio => chancePerRatio;
        public float MinChance => Mathf.Min(minChance, maxChance);
        public float MaxChance => Mathf.Max(minChance, maxChance);
        public int SuccessReputation => successReputation;
        public int FailureReputation => failureReputation;
        public float ClassAffinityAppeal => classAffinityAppeal;
        public float SpeciesAffinityAppeal => speciesAffinityAppeal;
        public float PointsPerLevel => pointsPerLevel;
        public float TypicalGearItems => typicalGearItems;
        public float SpeciesAffinityChance => speciesAffinityChance;
        public float ClassAffinityChance => classAffinityChance;

        // Open board slots at this guild rank: base + per rank above F, at most BoardSlots.
        public int OpenSlots(GuildRank guildRank) =>
            Mathf.Clamp(baseOpenSlots + (int)guildRank * slotsPerRank, 1, Mathf.Max(1, boardSlots));

        // The rank's par level (at least 1) and expected gold per member (at least 1, so appeal never divides by 0).
        public int ParLevel(GuildRank rank) => Mathf.Max(1, ByIndex(parLevelByRank, (int)rank, 1));
        public float ExpectedGold(GuildRank rank) => Mathf.Max(1, ByIndex(expectedGoldByRank, (int)rank, 12));

        public bool TryGetUnlockRank(int slotIndex, out GuildRank rank)
        {
            for (rank = GuildRank.F; rank <= GuildRank.National; rank++)
            {
                if (OpenSlots(rank) > slotIndex)
                    return true;
            }
            rank = GuildRank.National;
            return false;
        }

        // The share clamped to the range and snapped to the step.
        public int SnapShare(int percent)
        {
            var step = Mathf.Max(1, rewardShareStep);
            var snapped = MinRewardShare + Mathf.RoundToInt((percent - MinRewardShare) / (float)step) * step;
            return Mathf.Clamp(snapped, MinRewardShare, MaxRewardShare);
        }

        // Allowed minimum ranks for a request's quest: from ranksBelowRequest below to ranksAboveRequest above
        // the request's rank, clamped to F…National.
        public (GuildRank lowest, GuildRank highest) MinRankLimits(GuildRank requestRank)
        {
            const int top = (int)GuildRank.National;
            var lowest = Mathf.Clamp((int)requestRank - ranksBelowRequest, 0, top);
            var highest = Mathf.Clamp((int)requestRank + ranksAboveRequest, lowest, top);
            return ((GuildRank)lowest, (GuildRank)highest);
        }

        // Allowed party sizes (x = min, y = max) for a quest of this rank.
        public Vector2Int PartySizeLimits(GuildRank questRank)
        {
            var limits = questRank >= higherRankFrom ? higherRankPartySize : lowerRankPartySize;
            return new Vector2Int(Mathf.Max(1, limits.x), Mathf.Max(Mathf.Max(1, limits.x), limits.y));
        }

        public long Experience(GuildRank rank) => ByIndex(experienceByRank, (int)rank, 150L);
        public long RankPoints(GuildRank rank) => ByIndex(rankPointsByRank, (int)rank, 10L);

        // The category's profile. NOTE: A category missing from the list uses the built-in profile (warned once); one with no
        // built-in profile either is balanced.
        public CategoryProfile Profile(QuestCategory category)
        {
            if (TryFind(categoryProfiles, category, out var profile))
                return profile;

            if (!_warnedMissingProfile)
            {
                _warnedMissingProfile = true;
                Debug.LogWarning($"[QuestSettings] {category} has no entry in GameConfig › Quests › Category Profiles; " +
                                 "using the built-in profile.");
            }
            return TryFind(DefaultProfiles, category, out profile) ? profile : CategoryProfile.Balanced(category);
        }

        private static bool TryFind(CategoryProfile[] profiles, QuestCategory category, out CategoryProfile profile)
        {
            if (profiles != null)
            {
                foreach (var entry in profiles)
                {
                    if (entry.Category != category)
                        continue;
                    profile = entry;
                    return true;
                }
            }
            profile = default;
            return false;
        }

        private static T ByIndex<T>(T[] values, int index, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp(index, 0, values.Length - 1)];
    }
}
