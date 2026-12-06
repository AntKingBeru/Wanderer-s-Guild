// One adventurer class (Data Studio › Classes): name, icon, points per level and their spread, rank range, quest affinities, the
// class it upgrades from, and its avatar sheet (assigned by hand).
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

        [Header("Upgrades")]
        [Tooltip("Id of the class this one upgrades from. Empty = a base class adventurers can arrive as.")]
        [SerializeField] private string upgradesFromId = string.Empty;

        // NOTE: The old "advances to" list — kept hidden only so ClassUpgradesMigration can turn it into upgradesFromId. The
        // migration empties it; the field is removed once the migration has run on every machine.
        [SerializeField, HideInInspector]
        private string[] legacyAdvancesToIds = Array.Empty<string>();

        [Header("Look (not set by the studio)")]
        [Tooltip("This class's avatar sprite sheet. Empty = GameConfig › Avatars › Default Sheet, or a generated placeholder.")]
        [SerializeField] private AdventurerSpriteSheet avatarSheet;

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        public Sprite Icon => icon;

        // The class's points per level (what Growth adds up to) — the studio's budget; the game only reads Growth.
        public int GrowthPoints => growthPoints;

        // Points added every level gained in this class.
        public StatBlock Growth => growth;
        public GuildRank MinRank => minRank;
        public GuildRank MaxRank => maxRank;
        public IReadOnlyList<QuestCategory> CategoryAffinities => categoryAffinities ?? Array.Empty<QuestCategory>();
        public string UpgradesFromId => upgradesFromId ?? string.Empty;
        public bool IsBaseClass => string.IsNullOrEmpty(upgradesFromId);
        public AdventurerSpriteSheet AvatarSheet => avatarSheet;

        public bool HasAffinity(QuestCategory category) =>
            Array.IndexOf(categoryAffinities ?? Array.Empty<QuestCategory>(), category) >= 0;

#if UNITY_EDITOR
        // Editor-only: the Data Studio writes a saved class in place. NOTE: The avatar sheet is left untouched.
        public void ApplyRecord(in ClassRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            growthPoints = Mathf.Clamp(record.GrowthPoints, 1, 9);
            growth = record.Growth;
            minRank = record.MinRank;
            maxRank = record.MaxRank;
            categoryAffinities = record.Affinities ?? Array.Empty<QuestCategory>();
            upgradesFromId = record.UpgradesFromId ?? string.Empty;
        }

        // Editor-only (ClassUpgradesMigration): the old "advances to" ids, and the new link.
        public IReadOnlyList<string> LegacyAdvancesToIds => legacyAdvancesToIds ?? Array.Empty<string>();
        public void SetUpgradesFrom(string classId) => upgradesFromId = classId ?? string.Empty;
        public void ClearLegacyAdvancesTo() => legacyAdvancesToIds = Array.Empty<string>();
#endif
    }
}