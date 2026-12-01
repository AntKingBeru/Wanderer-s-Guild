// The species being edited: name, description, icon, base stats and growth per level; the importer row it saves as, and a
// comparison for unsaved changes.
using System;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    [Serializable]
    public sealed class SpeciesDraft : IStudioDraft<SpeciesDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private string description = string.Empty;
        [SerializeField] private Sprite icon;
        [SerializeField] private StatBlock stats;
        [SerializeField] private StatBlock growth;

        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public string Description { get => description; set => description = value ?? string.Empty; }
        public Sprite Icon { get => icon; set => icon = value; }

        // Added to the class's base stats (can be negative).
        public StatBlock Stats { get => stats; set => stats = value; }

        // General growth per level, whatever the class (the class adds its own bonus on top).
        public StatBlock Growth { get => growth; set => growth = value; }

        public static SpeciesDraft CreateNew() => new();

        // NOTE: The ID is the asset's file name — what the store (and the importer) key species by.
        public static SpeciesDraft FromAsset(SpeciesData data) => new()
        {
            id = data.name,
            isNew = false,
            displayName = data.DisplayName ?? string.Empty,
            description = data.Description ?? string.Empty,
            icon = data.Icon,
            stats = data.BaseStatModifiers,
            growth = data.GrowthPerLevel
        };

        public SpeciesDraft Clone() => (SpeciesDraft)MemberwiseClone();

        public void MarkUnsaved() => isNew = true;

        public bool IsSameAs(SpeciesDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName &&
            description == other.description && icon == other.icon && stats.Equals(other.stats) && growth.Equals(other.growth);

        // NOTE: Reuses the importer's row type, so the asset is filled by the same SpeciesData.ApplyImport (icon set separately).
        public SpeciesImportRow ToRow(string savedId) => new(savedId, displayName.Trim(), description.TrimEnd(), stats, growth);
    }
}