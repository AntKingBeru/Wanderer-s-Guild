// The class being edited: every authored field (icon included), the importer row it saves as, and a comparison for unsaved
// changes. Lists are kept sorted, so showing a class never makes it look edited.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    [Serializable]
    public sealed class ClassDraft : IStudioDraft<ClassDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private string description = string.Empty;
        [SerializeField] private Sprite icon;
        [SerializeField] private StatBlock baseStats;
        [SerializeField] private StatBlock growth;
        [SerializeField] private GuildRank unlockRank = DataStudioConfig.DefaultUnlockRank;
        [SerializeField] private GuildRank maxRank = DataStudioConfig.DefaultMaxRank;
        [SerializeField] private List<string> upgrades = new();
        [SerializeField] private List<QuestCategory> affinities = new();
        [SerializeField] private List<string> startingGear = new();

        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public string Description { get => description; set => description = value ?? string.Empty; }
        public Sprite Icon { get => icon; set => icon = value; }
        public StatBlock BaseStats { get => baseStats; set => baseStats = value; }

        // The class's bonus per level, added on top of the species' growth.
        public StatBlock Growth { get => growth; set => growth = value; }

        // Guild rank needed before it can arrive / be advanced into; highest adventurer rank it can reach.
        public GuildRank UnlockRank { get => unlockRank; set => unlockRank = value; }
        public GuildRank MaxRank { get => maxRank; set => maxRank = value; }

        public IReadOnlyList<string> Upgrades => upgrades;
        public IReadOnlyList<QuestCategory> Affinities => affinities;
        public IReadOnlyList<string> StartingGear => startingGear;

        public void SetUpgrades(IEnumerable<string> ids) => upgrades = SortedIds(ids);
        public void SetStartingGear(IEnumerable<string> ids) => startingGear = SortedIds(ids);

        public void SetAffinities(IEnumerable<QuestCategory> categories)
        {
            affinities = new List<QuestCategory>(categories ?? Array.Empty<QuestCategory>());
            affinities.Sort();
        }

        public void RemoveUpgrade(string classId) =>
            upgrades.RemoveAll(upgrade => string.Equals(upgrade, classId, StringComparison.OrdinalIgnoreCase));

        public static ClassDraft CreateNew() => new();

        // NOTE: The ID is the asset's file name — what the store (and the importer) key classes by.
        public static ClassDraft FromAsset(ClassData data)
        {
            ClassDraft draft = new()
            {
                id = data.name,
                isNew = false,
                displayName = data.DisplayName ?? string.Empty,
                description = data.Description ?? string.Empty,
                icon = data.Icon,
                baseStats = data.BaseStats,
                growth = data.StatGrowthPerLevel,
                unlockRank = data.RequiredGuildRank,
                maxRank = data.MaxRank
            };
            draft.SetUpgrades(data.AdvancesToIds);
            draft.SetAffinities(data.CategoryAffinities);
            draft.SetStartingGear(data.StartingGearIds);
            return draft;
        }

        public ClassDraft Clone()
        {
            var copy = (ClassDraft)MemberwiseClone();
            copy.upgrades = new List<string>(upgrades);
            copy.affinities = new List<QuestCategory>(affinities);
            copy.startingGear = new List<string>(startingGear);
            return copy;
        }

        public void MarkUnsaved() => isNew = true;

        public bool IsSameAs(ClassDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName &&
            description == other.description && icon == other.icon && baseStats.Equals(other.baseStats) &&
            growth.Equals(other.growth) && unlockRank == other.unlockRank && maxRank == other.maxRank &&
            upgrades.SequenceEqual(other.upgrades) && affinities.SequenceEqual(other.affinities) &&
            startingGear.SequenceEqual(other.startingGear);

        // NOTE: Reuses the importer's row type, so the asset is filled by the same ClassData.ApplyImport (icon set separately).
        public ClassImportRow ToRow(string savedId) =>
            new(savedId, displayName.Trim(), description.TrimEnd(), baseStats, growth, unlockRank, maxRank,
                upgrades.ToArray(), affinities.ToArray(), startingGear.ToArray());

        private static List<string> SortedIds(IEnumerable<string> ids)
        {
            List<string> sorted = new(ids ?? Array.Empty<string>());
            sorted.Sort(StringComparer.Ordinal);
            return sorted;
        }
    }
}