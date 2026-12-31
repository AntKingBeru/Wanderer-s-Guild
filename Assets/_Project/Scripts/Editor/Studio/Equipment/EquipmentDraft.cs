using System;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Memento — the window keeps a Clone() of the last saved state; IsSameAs reports unsaved changes and Revert copies
    // the clone back. [Serializable] so an edit in progress survives script reloads.
    [Serializable]
    public sealed class EquipmentDraft : IStudioDraft<EquipmentDraft>
    {
        [SerializeField] private string id = string.Empty;
        [SerializeField] private bool isNew = true;
        [SerializeField] private string displayName = string.Empty;
        [SerializeField] private Sprite icon;
        [SerializeField] private EquipmentType type;
        [SerializeField] private bool twoHanded = false;
        [SerializeField] private StatBlock stats;
        [SerializeField, Min(0)] private int price;
        [SerializeField, Min(0)] private int armoryLevel = 1;
        [SerializeField] private GuildRank rank = GuildRank.F;
        
        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public Sprite Icon { get => icon; set => icon = value; }
        public EquipmentType Type { get => type; set => type = value; }
        public bool TwoHanded { get => twoHanded; set => twoHanded = value; }
        public StatBlock Stats { get => stats; set => stats = value; }
        public int Price { get => price; set => price = value; }
        public int ArmoryLevel { get => armoryLevel; set => armoryLevel = value; }
        public GuildRank Rank { get => rank; set => rank = value; }
        
        public static EquipmentDraft CreateNew() => new();
        
        public static EquipmentDraft FromAsset(EquipmentData data) => new()
        {
            id = data.name,
            isNew = false,
            displayName = data.DisplayName ?? string.Empty,
            icon = data.Icon,
            type = data.Type,
            twoHanded = data.TwoHanded,
            stats = data.Stats,
            price = data.Price,
            armoryLevel = data.ArmoryLevel,
            Rank = data.Rank,
        };

        public EquipmentDraft Clone() => (EquipmentDraft)MemberwiseClone();
        
        public void MarkUnsaved() => isNew = true;
        
        public bool IsSameAs(EquipmentDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName && stats.Equals(other.stats) &&
            price == other.price && armoryLevel == other.armoryLevel && rank == other.Rank &&
            twoHanded == other.twoHanded && icon == other.icon;

        public EquipmentRecord ToRow(string savedId) =>
            new(savedId, displayName.Trim(), icon, type, twoHanded, stats, price, armoryLevel, rank);

    }
}
