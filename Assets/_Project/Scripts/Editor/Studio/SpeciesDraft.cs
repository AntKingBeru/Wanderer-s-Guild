// The species being edited in the Data Studio: name, stat boost per level, affinity, base sheet and icon; the record it saves as,
// and a comparison for unsaved changes.
using System;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Memento — the tab keeps a Clone() of the last saved state. [Serializable] so an edit survives script reloads.
    [Serializable]
    public sealed class SpeciesDraft : IStudioDraft<SpeciesDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private StatBlock statBoost;
        [SerializeField] private QuestCategory affinity = DataStudioConfig.DefaultAffinity;
        [SerializeField] private Texture2D baseSheet;
        [SerializeField] private Sprite icon;

        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }

        // Points added every level (any values; level 1 counts).
        public StatBlock StatBoost { get => statBoost; set => statBoost = value; }
        public QuestCategory Affinity { get => affinity; set => affinity = value; }

        // The species' base avatar sheet (shown by its top-left frame).
        public Texture2D BaseSheet { get => baseSheet; set => baseSheet = value; }
        public Sprite Icon { get => icon; set => icon = value; }

        public static SpeciesDraft CreateNew() => new();

        // NOTE: The ID is the asset's file name — what the store keys species by.
        public static SpeciesDraft FromAsset(SpeciesData data) => new()
        {
            id = data.name,
            isNew = false,
            displayName = data.DisplayName ?? string.Empty,
            statBoost = data.StatBoost,
            affinity = data.Affinity,
            baseSheet = data.BaseSheet,
            icon = data.Icon
        };

        public SpeciesDraft Clone() => (SpeciesDraft)MemberwiseClone();

        public void MarkUnsaved() => isNew = true;

        public bool IsSameAs(SpeciesDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName &&
            statBoost.Equals(other.statBoost) && affinity == other.affinity && baseSheet == other.baseSheet && icon == other.icon;

        public SpeciesRecord ToRecord(string savedId) => new(savedId, displayName.Trim(), icon, baseSheet, statBoost, affinity);
    }
}