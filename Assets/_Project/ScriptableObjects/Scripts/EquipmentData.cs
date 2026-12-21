// One item (Data Studio › Equipment): name, icon, type (decides its slot and which classes use it), two-handed variant, stat bonus
// (within its rank's budget), price, armory level (0 = starter only) and rank.
using UnityEngine;
using UnityEngine.Serialization;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Equipment Data", fileName = "EquipmentData")]
    public class EquipmentData : ScriptableObject, IIdentifiable
    {
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;
<<<<<<< HEAD
        [SerializeField] private EquipmentSlot slot;
        [Tooltip("Class ids that may use it. Empty = any class.")]
        [SerializeField] private string[] classIds = Array.Empty<string>();
=======

        [Header("Type")]
        [Tooltip("What the item is: decides its slot (armor, weapon, off-hand) and which classes can use it (Class Studio).")]
        [SerializeField] private EquipmentType type;
        [Tooltip("The two-handed variant — Sword, Axe, Hammer, Staff and Mace only. Bows are always two-handed and daggers never, " +
                 "whatever this says.")]
        [SerializeField] private bool twoHanded;

        [Header("Power")]
        [Tooltip("The item's rank: the guild must reach it before the armory sells the item, and it sets the stat budget " +
                 "(GameConfig › Equipment › Stat Budget By Rank).")]
        [SerializeField, FormerlySerializedAs("unlockRank")] private GuildRank rank = GuildRank.F;
        [Tooltip("Stat bonus — no negatives, at most the rank's budget in all.")]
>>>>>>> Lidor/Systems/Build/BuildSystemOverhaul
        [SerializeField] private StatBlock stats;

        [Header("Armory")]
        [SerializeField, Min(0)] private int price;
        // NOTE: Obsolete — removed with the build system overhaul. Until then 0 still marks starter-only gear.
        [Tooltip("Armory stock tier needed to sell it. 0 = never sold (starting gear only).")]
        [SerializeField, Min(0)] private int armoryLevel = 1;

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        public Sprite Icon => icon;
        public EquipmentType Type => type;

        // The slot the type belongs in (one-handed weapons may also go in the off-hand — Fits).
        public EquipmentSlot Slot => EquipmentTypeRules.SlotOf(type);

        // NOTE: Through the type rules — a Bow is always two-handed, a Dagger or an armor never.
        public bool TwoHanded => EquipmentTypeRules.IsTwoHanded(type, twoHanded);
        public bool FitsOffhand => EquipmentTypeRules.FitsOffhand(type, TwoHanded);

        public GuildRank Rank => rank;
        public StatBlock Stats => stats;
        public int Price => price;
        public int ArmoryLevel => armoryLevel;

        // False for starter-only gear (armory level 0).
        public bool IsSoldInArmory => armoryLevel >= 1;

        // Whether the item's type lets it go in this slot (the hands rule is AdventurerEquipment.CanHold).
        public bool Fits(EquipmentSlot slot) => EquipmentTypeRules.Fits(type, TwoHanded, slot);

        // Classes pick the types they use (Class Studio).
        public bool CanBeUsedBy(ClassData classData) => classData && classData.CanUse(type);

#if UNITY_EDITOR
        // Editor-only: the Data Studio writes a saved item in place. NOTE: The two-handed flag is stored as the type rules read it,
        // and no stat is stored below 0 (the studio's validator checks the budget — EquipmentStatRules).
        public void ApplyRecord(in EquipmentRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            type = record.Type;
            twoHanded = EquipmentTypeRules.IsTwoHanded(record.Type, record.TwoHanded);
            stats = record.Stats.AtLeast(0);
            price = Mathf.Max(0, record.Price);
            armoryLevel = Mathf.Max(0, record.ArmoryLevel);
            rank = record.Rank;
        }
#endif
    }
}