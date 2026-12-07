// The class being edited in the Data Studio: name, icon, class sheet, points per level and their spread, rank range, affinities
// and the class it upgrades from; the record it saves as, and a comparison for unsaved changes.
using System;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Memento — the tab keeps a Clone() of the last saved state. [Serializable] so an edit survives script reloads.
    [Serializable]
    public sealed class ClassDraft : IStudioDraft<ClassDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private Sprite icon;
        [SerializeField] private Texture2D classSheet;
        [SerializeField] private int growthPoints = DataStudioConfig.DefaultGrowthPoints;
        [SerializeField] private StatBlock growth;
        [SerializeField] private GuildRank minRank = DataStudioConfig.DefaultMinRank;
        [SerializeField] private GuildRank maxRank = DataStudioConfig.DefaultMaxRank;
        [SerializeField] private QuestCategory affinity = DataStudioConfig.DefaultAffinity;
        [SerializeField] private bool hasSecondAffinity;
        [SerializeField] private QuestCategory secondAffinity;
        [SerializeField] private string upgradesFromId = string.Empty;

        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public Sprite Icon { get => icon; set => icon = value; }

        // The class's avatar layer (shown on the card by its top-left frame).
        public Texture2D ClassSheet { get => classSheet; set => classSheet = value; }

        // The budget: points per level (Growth must add up to it).
        public int GrowthPoints { get => growthPoints; set => growthPoints = value; }

        // The points added every level.
        public StatBlock Growth { get => growth; set => growth = value; }
        public GuildRank MinRank { get => minRank; set => minRank = value; }
        public GuildRank MaxRank { get => maxRank; set => maxRank = value; }
        public QuestCategory Affinity { get => affinity; set => affinity = value; }
        public bool HasSecondAffinity => hasSecondAffinity;
        public QuestCategory SecondAffinity => secondAffinity;

        // ID of the class it upgrades from (empty = a base class).
        public string UpgradesFromId { get => upgradesFromId; set => upgradesFromId = value ?? string.Empty; }

        public void SetSecondAffinity(QuestCategory category)
        {
            hasSecondAffinity = true;
            secondAffinity = category;
        }

        public void ClearSecondAffinity()
        {
            hasSecondAffinity = false;
            secondAffinity = default;
        }

        public static ClassDraft CreateNew() => new();

        // NOTE: The ID is the asset's file name — what the store keys class by. A class saved with no affinity opens with the
        // default one.
        public static ClassDraft FromAsset(ClassData data)
        {
            ClassDraft draft = new()
            {
                id = data.name,
                isNew = false,
                displayName = data.DisplayName ?? string.Empty,
                icon = data.Icon,
                classSheet = data.ClassSheet,
                growthPoints = data.GrowthPoints,
                growth = data.Growth,
                minRank = data.MinRank,
                maxRank = data.MaxRank,
                upgradesFromId = data.UpgradesFromId
            };

            var affinities = data.CategoryAffinities;
            if (affinities.Count > 0)
                draft.affinity = affinities[0];
            if (affinities.Count > 1)
                draft.SetSecondAffinity(affinities[1]);
            return draft;
        }

        public ClassDraft Clone() => (ClassDraft)MemberwiseClone();

        public void MarkUnsaved() => isNew = true;

        public bool IsSameAs(ClassDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName && icon == other.icon &&
            classSheet == other.classSheet && growthPoints == other.growthPoints && growth.Equals(other.growth) &&
            minRank == other.minRank && maxRank == other.maxRank && affinity == other.affinity &&
            hasSecondAffinity == other.hasSecondAffinity && secondAffinity == other.secondAffinity &&
            upgradesFromId == other.upgradesFromId;

        public ClassRecord ToRecord(string savedId) =>
            new(savedId, displayName.Trim(), icon, classSheet, growthPoints, growth, minRank, maxRank,
                hasSecondAffinity ? new[] { affinity, secondAffinity } : new[] { affinity }, upgradesFromId);
    }
}