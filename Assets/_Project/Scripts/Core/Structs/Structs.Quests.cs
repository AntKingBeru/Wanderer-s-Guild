// Structs for the Quests system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Quests
    // One validated row of the Requests sheet, handed to RequestData.ApplyImport by the importer.
    public readonly struct RequestImportRow
    {
        public RequestImportRow(string id, string displayName, string objective, QuestCategory category, GuildRank recommendedRank,
            RequestSource source, int recommendedPartySize, RewardData reward, int durationDays)
        {
            Id = id;
            DisplayName = displayName;
            Objective = objective;
            Category = category;
            RecommendedRank = recommendedRank;
            Source = source;
            RecommendedPartySize = recommendedPartySize;
            Reward = reward;
            DurationDays = durationDays;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string Objective { get; }
        public QuestCategory Category { get; }
        public GuildRank RecommendedRank { get; }
        public RequestSource Source { get; }
        public int RecommendedPartySize { get; }
        public RewardData Reward { get; }
        public int DurationDays { get; }
    }
    
    // What completing a request pays. Gold only for now. NOTE: Field name "gold" is used by the database tool.
    [Serializable]
    public struct RewardData
    {
        [SerializeField, Min(0)] private int gold;

        public RewardData(int gold) => this.gold = Mathf.Max(0, gold);

        public int Gold => gold;
    }

    // An open request as stored in game.json: which template, and when it was issued / expires (in-game minutes).
    [Serializable]
    public struct SavedRequest
    {
        [SerializeField] private int instanceId;
        [SerializeField] private string templateId;
        [SerializeField] private long issuedAtMinutes;
        [SerializeField] private long expiresAtMinutes;
        [SerializeField] private bool seen;

        public SavedRequest(int instanceId, string templateId, long issuedAtMinutes, long expiresAtMinutes, bool seen)
        {
            this.instanceId = instanceId;
            this.templateId = templateId;
            this.issuedAtMinutes = issuedAtMinutes;
            this.expiresAtMinutes = expiresAtMinutes;
            this.seen = seen;
        }

        public int InstanceId => instanceId;
        public string TemplateId => templateId;
        public long IssuedAtMinutes => issuedAtMinutes;
        public long ExpiresAtMinutes => expiresAtMinutes;
        public bool Seen => seen;
    }
    
    // The player's posting terms: share of the request's gold offered to the party, minimum adventurer rank, party size.
    public readonly struct QuestTerms
    {
        public QuestTerms(int rewardSharePercent, GuildRank minRank, int partySize)
        {
            RewardSharePercent = rewardSharePercent;
            MinRank = minRank;
            PartySize = partySize;
        }

        public int RewardSharePercent { get; }
        public GuildRank MinRank { get; }
        public int PartySize { get; }
    }
    
    // One quest category's stat leanings (GameConfig › Quests › Category Profiles): the stat that counts most in party power and
    // the one that counts least.
    [Serializable]
    public struct CategoryProfile
    {
        [SerializeField] private QuestCategory category;
        [SerializeField] private StatType preferred;
        [SerializeField] private StatType notPreferred;

        public CategoryProfile(QuestCategory category, StatType preferred, StatType notPreferred)
        {
            this.category = category;
            this.preferred = preferred;
            this.notPreferred = notPreferred;
        }

        public QuestCategory Category => category;
        public StatType Preferred => preferred;
        public StatType NotPreferred => notPreferred;

        // NOTE: The same stat as preferred and not-preferred = no leaning (every stat counts 1).
        public bool IsBalanced => preferred == notPreferred;

        // The same category with other stats (Dungeon requests set their own).
        public CategoryProfile WithStats(StatType newPreferred, StatType newNotPreferred) =>
            new(category, newPreferred, newNotPreferred);

        public static CategoryProfile Balanced(QuestCategory category) => new(category, StatType.Strength, StatType.Strength);
    }
    
    // A posted quest in the save (Quest.ToSaved / QuestManager.Restore).
    [Serializable]
    public struct SavedQuest
    {
        [SerializeField] private int id;
        [SerializeField] private string requestId;
        [SerializeField] private long postedAtMinutes;
        [SerializeField] private long expiresAtMinutes;
        [SerializeField] private int rewardSharePercent;
        [SerializeField] private GuildRank minRank;
        [SerializeField] private int partySize;
        [SerializeField] private QuestState state;
        [SerializeField] private int[] memberIds;
        [SerializeField] private long departedAtMinutes;
        [SerializeField] private long returnsAtMinutes;
        [SerializeField] private int[] declinedIds;
        [SerializeField] private long[] declinedUntilMinutes;
        [SerializeField] private int potionTier;
        [SerializeField] private int potionShareCut;
        [SerializeField] private float potionChanceBonus;
        [SerializeField] private bool willSucceed;

        public SavedQuest(int id, string requestId, long postedAtMinutes, long expiresAtMinutes, QuestTerms terms,
                          QuestState state, int[] memberIds, long departedAtMinutes, long returnsAtMinutes,
                          int[] blockedIds, long[] blockedUntilMinutes, int potionTier, int potionShareCut, float potionChanceBonus,
                          bool willSucceed)
        {
            this.id = id;
            this.requestId = requestId;
            this.postedAtMinutes = postedAtMinutes;
            this.expiresAtMinutes = expiresAtMinutes;
            rewardSharePercent = terms.RewardSharePercent;
            minRank = terms.MinRank;
            partySize = terms.PartySize;
            this.state = state;
            this.memberIds = memberIds;
            this.departedAtMinutes = departedAtMinutes;
            this.returnsAtMinutes = returnsAtMinutes;
            declinedIds = blockedIds;
            declinedUntilMinutes = blockedUntilMinutes;
            this.potionTier = potionTier;
            this.potionShareCut = potionShareCut;
            this.potionChanceBonus = potionChanceBonus;
            this.willSucceed = willSucceed;
        }

        public int Id => id;
        public string RequestId => requestId;
        public long PostedAtMinutes => postedAtMinutes;
        public long ExpiresAtMinutes => expiresAtMinutes;
        public QuestTerms Terms => new(rewardSharePercent, minRank, partySize);
        public QuestState State => state;
        public int[] MemberIds => memberIds ?? Array.Empty<int>();
        public long DepartedAtMinutes => departedAtMinutes;
        public long ReturnsAtMinutes => returnsAtMinutes;

        // Adventurers blocked from this quest (declined, or for a party that failed it), and until when (paired by index).
        // NOTE: The field names are kept from when only declines were stored.
        public int[] BlockedIds => declinedIds ?? Array.Empty<int>();
        public long[] BlockedUntilMinutes => declinedUntilMinutes ?? Array.Empty<long>();

        // Potions taken at departure (0 = none).
        public int PotionTier => potionTier;
        public int PotionShareCut => potionShareCut;
        public float PotionChanceBonus => potionChanceBonus;

        // The outcome rolled at departure (in progress only).
        public bool WillSucceed => willSucceed;
    }
    
    // One entry of the QuestCategoryIcons asset: a category and its 12×12 icon.
    [Serializable]
    public struct CategoryIconEntry
    {
        [SerializeField] private QuestCategory category;
        [SerializeField] private Sprite icon;

        public QuestCategory Category => category;
        public Sprite Icon => icon;
    }
    #endregion
}
