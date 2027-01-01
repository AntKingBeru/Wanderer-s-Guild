// Structs for the Adventurers system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Adventurers
    // The four adventurer stats. Sheet format "Str,Agi,Int,Vit" (whole numbers).
    [Serializable]
    public struct StatBlock : IEquatable<StatBlock>
    {
        public const int Count = 6;

        // NOTE: Every stat in display order — loop over this rather than Enum.GetValues (fixed order, no allocation).
        public static readonly IReadOnlyList<StatType> Order = new[]
        {
            StatType.Strength, StatType.Agility, StatType.Vitality, StatType.Intelligence, StatType.Faith, StatType.Charm
        };

        [SerializeField] private int strength;
        [SerializeField] private int agility;
        [SerializeField] private int vitality;
        [SerializeField] private int intelligence;
        [SerializeField] private int faith;
        [SerializeField] private int charm;

        public StatBlock(int strength, int agility, int vitality, int intelligence, int faith, int charm)
        {
            this.strength = strength;
            this.agility = agility;
            this.vitality = vitality;
            this.intelligence = intelligence;
            this.faith = faith;
            this.charm = charm;
        }

        public int Strength => strength;
        public int Agility => agility;
        public int Vitality => vitality;
        public int Intelligence => intelligence;
        public int Faith => faith;
        public int Charm => charm;
        public int Total => strength + agility + vitality + intelligence + faith + charm;

        // The plain average (every stat counts the same): exams, gear for a class without affinities.
        public float Average => Total / (float)Count;

        public int this[StatType stat] => stat switch
        {
            StatType.Strength => strength,
            StatType.Agility => agility,
            StatType.Vitality => vitality,
            StatType.Intelligence => intelligence,
            StatType.Faith => faith,
            StatType.Charm => charm,
            _ => 0
        };

        // A copy with one stat replaced (an unknown StatType changes nothing).
        public StatBlock With(StatType stat, int value)
        {
            var copy = this;
            switch (stat)
            {
                case StatType.Strength: copy.strength = value; break;
                case StatType.Agility: copy.agility = value; break;
                case StatType.Vitality: copy.vitality = value; break;
                case StatType.Intelligence: copy.intelligence = value; break;
                case StatType.Faith: copy.faith = value; break;
                case StatType.Charm: copy.charm = value; break;
            }
            return copy;
        }

        // Just one stat (e.g. a class's +1 to its primary stat); the rest 0.
        public static StatBlock Of(StatType stat, int value) => default(StatBlock).With(stat, value);

        public static StatBlock operator +(StatBlock a, StatBlock b) =>
            new(a.strength + b.strength, a.agility + b.agility, a.vitality + b.vitality, a.intelligence + b.intelligence,
                a.faith + b.faith, a.charm + b.charm);

        public static StatBlock operator *(StatBlock a, int factor) =>
            new(a.strength * factor, a.agility * factor, a.vitality * factor, a.intelligence * factor, a.faith * factor,
                a.charm * factor);

        // Each stat raised to at least <paramref name="minimum"/>.
        public StatBlock AtLeast(int minimum) =>
            new(Mathf.Max(minimum, strength), Mathf.Max(minimum, agility), Mathf.Max(minimum, vitality),
                Mathf.Max(minimum, intelligence), Mathf.Max(minimum, faith), Mathf.Max(minimum, charm));

        // How far each stat of <paramref name="have"/> is below <paramref name="want"/> (0 where it isn't).
        public static StatBlock Shortfall(StatBlock want, StatBlock have) =>
            new(Mathf.Max(0, want.strength - have.strength), Mathf.Max(0, want.agility - have.agility),
                Mathf.Max(0, want.vitality - have.vitality), Mathf.Max(0, want.intelligence - have.intelligence),
                Mathf.Max(0, want.faith - have.faith), Mathf.Max(0, want.charm - have.charm));

        public bool Equals(StatBlock other) =>
            strength == other.strength && agility == other.agility && vitality == other.vitality &&
            intelligence == other.intelligence && faith == other.faith && charm == other.charm;

        public override bool Equals(object obj) => obj is StatBlock other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(strength, agility, vitality, intelligence, faith, charm);

        public override string ToString() =>
            $"STR {strength}  AGI {agility}  VIT {vitality}  INT {intelligence}  FAI {faith}  CHA {charm}";
    }
    
    // An adventurer as stored in game.json (species, class and gear by id; level comes from experience).
    [Serializable]
    public struct SavedAdventurer
    {
        [SerializeField] private int id;
        [SerializeField] private string name;
        [SerializeField] private string speciesId;
        [SerializeField] private string classId;
        [SerializeField] private long experience;
        [SerializeField] private GuildRank rank;
        [SerializeField] private int wealth;
        [SerializeField] private AdventurerStatus status;
        [SerializeField] private long joinedAtMinutes;
        [SerializeField] private StatBlock classGrowth;
        [SerializeField] private float rankProgress;
        [SerializeField] private long examReturnsAtMinutes;
        [SerializeField] private string[] equipmentIds;
        [SerializeField] private float wellFedBonus;
        [SerializeField] private InjurySeverity injury;
        [SerializeField] private long injuredUntilMinutes;
        [SerializeField] private long returningUntilMinutes;
        [SerializeField] private string trialClassId;
        [SerializeField] private long trialReturnsAtMinutes;

        public SavedAdventurer(int id, string name, string speciesId, string classId, long experience, GuildRank rank,
                               int wealth, AdventurerStatus status, long joinedAtMinutes, StatBlock classGrowth,
                               float rankProgress, long examReturnsAtMinutes, string[] equipmentIds, float wellFedBonus,
                               InjurySeverity injury, long injuredUntilMinutes, long returningUntilMinutes,
                               string trialClassId, long trialReturnsAtMinutes)
        {
            this.id = id;
            this.name = name;
            this.speciesId = speciesId;
            this.classId = classId;
            this.experience = experience;
            this.rank = rank;
            this.wealth = wealth;
            this.status = status;
            this.joinedAtMinutes = joinedAtMinutes;
            this.classGrowth = classGrowth;
            this.rankProgress = rankProgress;
            this.examReturnsAtMinutes = examReturnsAtMinutes;
            this.equipmentIds = equipmentIds;
            this.wellFedBonus = wellFedBonus;
            this.injury = injury;
            this.injuredUntilMinutes = injuredUntilMinutes;
            this.returningUntilMinutes = returningUntilMinutes;
            this.trialClassId = trialClassId;
            this.trialReturnsAtMinutes = trialReturnsAtMinutes;
        }

        public int Id => id;
        public string Name => name;
        public string SpeciesId => speciesId;
        public string ClassId => classId;
        public long Experience => experience;
        public GuildRank Rank => rank;
        public int Wealth => wealth;
        public AdventurerStatus Status => status;
        public long JoinedAtMinutes => joinedAtMinutes;
        public StatBlock ClassGrowth => classGrowth;

        // Progress toward the next rank.
        public float RankProgress => rankProgress;

        // When a running promotion exam ends; 0 = no exam.
        public long ExamReturnsAtMinutes => examReturnsAtMinutes;

        // Item ids by EquipmentSlot index (empty / null entries = nothing worn).
        public string[] EquipmentIds => equipmentIds ?? Array.Empty<string>();
        
        // The supper bonus they're carrying (0 = not well-fed)
        public float WellFedBonus => wellFedBonus;
        
        public InjurySeverity Injury => injury;
        public long InjuredUntilMinutes => injuredUntilMinutes;
        
        // When a recalled adventurer gets back (0 = not returning; 0 in saves from before Session 22).
        public long ReturningUntilMinutes => returningUntilMinutes;
        
        // A running class trial: the class they're trying for and when they're back (empty / 0 = none).
        public string TrialClassId => trialClassId;
        public long TrialReturnsAtMinutes => trialReturnsAtMinutes;
        
    }

    // A class as the Data Studio saves it (ClassData.ApplyRecord).
    public readonly struct ClassRecord
    {
        public ClassRecord(string id, string displayName, Sprite icon, Texture2D classSheet, int growthPoints, StatBlock growth,
            GuildRank minRank, GuildRank maxRank, QuestCategory[] affinities, EquipmentType[] usableTypes,
            string upgradesFromId)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            ClassSheet = classSheet;
            GrowthPoints = growthPoints;
            Growth = growth;
            MinRank = minRank;
            MaxRank = maxRank;
            Affinities = affinities;
            UsableTypes = usableTypes;
            UpgradesFromId = upgradesFromId;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public Texture2D ClassSheet { get; }
        public int GrowthPoints { get; }
        public StatBlock Growth { get; }
        public GuildRank MinRank { get; }
        public GuildRank MaxRank { get; }
        public QuestCategory[] Affinities { get; }
        public EquipmentType[] UsableTypes { get; }
        public string UpgradesFromId { get; }
    }

    // A species as the Data Studio saves it (SpeciesData.ApplyRecord).
    public readonly struct SpeciesRecord
    {
        public SpeciesRecord(string id, string displayName, Texture2D baseSheet, StatBlock statBoost, QuestCategory affinity)
        {
            Id = id;
            DisplayName = displayName;
            BaseSheet = baseSheet;
            StatBoost = statBoost;
            Affinity = affinity;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Texture2D BaseSheet { get; }
        public StatBlock StatBoost { get; }
        public QuestCategory Affinity { get; }
    }
    
    // Whether an adventurer can take a promotion exam now: the target rank, its fee, or why not.
    public readonly struct PromotionCheck
    {
        private PromotionCheck(bool canPromote, bool hasTarget, GuildRank target, long fee, string reason)
        {
            CanPromote = canPromote;
            HasTarget = hasTarget;
            Target = target;
            Fee = fee;
            Reason = reason;
        }

        public bool CanPromote { get; }

        // False at the highest rank (no next rank to test for).
        public bool HasTarget { get; }
        public GuildRank Target { get; }
        public long Fee { get; }

        // Why not (empty when CanPromote).
        public string Reason { get; }

        public static PromotionCheck Eligible(GuildRank target, long fee) => new(true, true, target, fee, string.Empty);
        public static PromotionCheck Blocked(GuildRank target, long fee, string reason) => new(false, true, target, fee, reason);
        public static PromotionCheck HighestRank() => new(false, false, GuildRank.National, 0, "Highest rank");
    }
    
    // A waiting applicant as stored in game.json: the adventurer they'd become, and when they leave.
    [Serializable]
    public struct SavedApplicant
    {
        [SerializeField] private SavedAdventurer adventurer;
        [SerializeField] private long expiresAtMinutes;

        public SavedApplicant(SavedAdventurer adventurer, long expiresAtMinutes)
        {
            this.adventurer = adventurer;
            this.expiresAtMinutes = expiresAtMinutes;
        }

        public SavedAdventurer Adventurer => adventurer;
        public long ExpiresAtMinutes => expiresAtMinutes;
    }
    
    // Whether an adventurer can be dismissed now, what it costs the guild in reputation, and why not.
    public readonly struct DismissalCheck
    {
        public bool Allowed { get; }
        public int ReputationLoss { get; }
        public string Reason { get; }

        private DismissalCheck(bool allowed, int reputationLoss, string reason)
        {
            Allowed = allowed;
            ReputationLoss = reputationLoss;
            Reason = reason;
        }

        public static DismissalCheck Ok(int reputationLoss) => new(true, reputationLoss, string.Empty);
        public static DismissalCheck No(string reason, int reputationLoss = 0) => new(false, reputationLoss, reason);
    }
    #endregion
}
