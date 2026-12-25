// One adventurer class (Data Studio › Classes): name, icon, class sheet (drawn over the species' sheet), points per level and
// their spread, rank range, quest affinities, usable item types, and the class it upgrades from.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Class Data", fileName = "ClassData")]
    public class ClassData : ScriptableObject, IIdentifiable
    {
        [Header("Identity")]
        [Tooltip("Stable, unique id (also the asset's file name) — saves refer to classes by it.")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [Tooltip("16×16 icon (roster, cards, class chooser).")]
        [SerializeField] private Sprite icon;

        [Header("Look")]
        [Tooltip("The class's avatar sheet (Art/2D/Characters/Classes), drawn over the species' sheet in the world. Same layout: " +
                 "4 rows (Down, Left, Right, Up) of GameConfig › Avatars › Frame Size frames.")]
        [SerializeField] private Texture2D classSheet;

        [Header("Growth")]
        [Tooltip("How many stat points the class adds every level (usually 3; stronger classes may have more). Growth must add up " +
                 "to it.")]
        [SerializeField, Range(1, 9)] private int growthPoints = 3;
        [Tooltip("The points added every level, on top of the species' boost. Level 1 counts.")]
        [SerializeField] private StatBlock growth;

        [Header("Ranks")]
        [Tooltip("Lowest adventurer rank of the class. The guild must reach it before adventurers arrive as the class or upgrade " +
                 "into it.")]
        [SerializeField] private GuildRank minRank;
        [Tooltip("Highest adventurer rank the class reaches; past it the adventurer must upgrade to another class.")]
        [SerializeField] private GuildRank maxRank = GuildRank.D;

        [Header("Quests")]
        [Tooltip("One or two quest categories the class is good at (success bonus).")]
        [SerializeField] private QuestCategory[] categoryAffinities = Array.Empty<QuestCategory>();
        
        [Header("Equipment")]
        [Tooltip("The item types the class can use: armor, weapons (in the main hand, and in the off-hand when one-handed) and " +
                 "off-hand items. One type covers its two-handed variant.")]
        [SerializeField] private EquipmentType[] usableTypes = Array.Empty<EquipmentType>();

        [Header("Upgrades")]
        [Tooltip("Id of the class this one upgrades from. Empty = a base class adventurers can arrive as.")]
        [SerializeField] private string upgradesFromId = string.Empty;

        // NOTE: The old "advances to" list — kept hidden only so ClassUpgradesMigration can turn it into upgradesFromId. The
        // migration empties it; the field is removed once the migration has run on every machine.
        [SerializeField, HideInInspector]
        private string[] legacyAdvancesToIds = Array.Empty<string>();

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        public Sprite Icon => icon;

        // The class's layer of the avatar (null = not drawn yet).
        public Texture2D ClassSheet => classSheet;

        // The class's points per level (what Growth adds up to) — the studio's budget; the game only reads Growth.
        public int GrowthPoints => growthPoints;

        // Points added every level gained in this class.
        public StatBlock Growth => growth;
        public GuildRank MinRank => minRank;
        public GuildRank MaxRank => maxRank;
        public IReadOnlyList<QuestCategory> CategoryAffinities => categoryAffinities ?? Array.Empty<QuestCategory>();
        public IReadOnlyList<EquipmentType> UsableTypes => usableTypes ?? Array.Empty<EquipmentType>();
        public string UpgradesFromId => upgradesFromId ?? string.Empty;
        public bool IsBaseClass => string.IsNullOrEmpty(upgradesFromId);

        public bool HasAffinity(QuestCategory category) =>
            Array.IndexOf(categoryAffinities ?? Array.Empty<QuestCategory>(), category) >= 0;
        
        public bool CanUse(EquipmentType type) =>
            Array.IndexOf(usableTypes ?? Array.Empty<EquipmentType>(), type) >= 0;

#if UNITY_EDITOR
        // Editor-only: the Data Studio writes a saved class in place.
        public void ApplyRecord(in ClassRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            classSheet = record.ClassSheet;
            growthPoints = Mathf.Clamp(record.GrowthPoints, 1, 9);
            growth = record.Growth;
            minRank = record.MinRank;
            maxRank = record.MaxRank;
            categoryAffinities = record.Affinities ?? Array.Empty<QuestCategory>();
            usableTypes = record.UsableTypes ?? Array.Empty<EquipmentType>();
            upgradesFromId = record.UpgradesFromId ?? string.Empty;
        }

        // Editor-only (ClassUpgradesMigration): the old "advances to" ids, and the new link.
        public IReadOnlyList<string> LegacyAdvancesToIds => legacyAdvancesToIds ?? Array.Empty<string>();
        public void SetUpgradesFrom(string classId) => upgradesFromId = classId ?? string.Empty;
        public void ClearLegacyAdvancesTo() => legacyAdvancesToIds = Array.Empty<string>();
#endif
    }
}