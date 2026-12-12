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
        [SerializeField] private string description = string.Empty;
        [SerializeField] private Sprite icon;
        [SerializeField] private EquipmentSlot slot;
        [SerializeField] private string[] classIds = Array.Empty<string>();
        [SerializeField] private StatBlock stats;
        [SerializeField, Min(0)] private int price;
        [SerializeField, Min(0)] private int armoryLevel = 1;
        [SerializeField] private GuildRank unlockRank = GuildRank.F;
        [SerializeField] private bool twoHanded = false;
        [SerializeField, Min(0)] private int stock = 3;
        
        public string Id { get => id; set => id = value ?? string.Empty; }
        public bool IsNew => isNew;
        public string DisplayName { get => displayName; set => displayName = value ?? string.Empty; }
        public string Description { get => description; set => description = value ?? string.Empty; }
        public Sprite Icon { get => icon; set => icon = value; }
        public EquipmentSlot Slot { get => slot; set => slot = value; }
        // [TODO] - what is classIds?
        public StatBlock Stats { get => stats; set => stats = value; }
        public int Price { get => price; set => price = value; }
        public int ArmoryLevel { get => armoryLevel; set => armoryLevel = value; }
        public GuildRank UnlockRank { get => unlockRank; set => unlockRank = value; }
        public bool TwoHanded { get => twoHanded; set => twoHanded = value; }
        public int Stock { get => stock; set => stock = value; }
        
        public static EquipmentDraft CreateNew() => new();
        
        public static EquipmentDraft FromAsset(EquipmentData data) => new()
        {
            id = data.name,
            isNew = false,
            displayName = data.DisplayName ?? string.Empty,
            description = data.Description ?? string.Empty,
            icon = data.Icon,
            slot = data.Slot,
            // [TODO]
            // classIds = data.ClassIds,
            stats = data.Stats,
            price = data.Price,
            armoryLevel = data.ArmoryLevel,
            unlockRank = data.UnlockRank,
            twoHanded = data.TwoHanded,
            stock = data.MaxStock
        };

        public EquipmentDraft Clone() => (EquipmentDraft)MemberwiseClone();
        
        public void MarkUnsaved() => isNew = true;

        // [TODO] - Check with lidor wtf? why not just check the id, this is what the id is for
        public bool IsSameAs(EquipmentDraft other) =>
            other != null && isNew == other.isNew && id == other.id && displayName == other.displayName &&
            description == other.description && slot == other.slot && stats.Equals(other.stats) &&
            price == other.price && armoryLevel == other.armoryLevel && unlockRank == other.unlockRank &&
            twoHanded == other.twoHanded && stock == other.stock;

        public EquipmentImportRow ToRow(string savedId) =>
            new(savedId, displayName.Trim(), description.TrimEnd(), slot, classIds, stats, price, armoryLevel, unlockRank, twoHanded, stock);

    }
}
