// One adventurer species (Data Studio › Species): name, icon, base sprite, stat boost per level, quest affinity, and its name
// list (assigned by hand).
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Species Data", fileName = "SpeciesData")]
    public class SpeciesData : ScriptableObject, IIdentifiable
    {
        [Tooltip("Stable, unique id (also the asset's file name) — saves refer to species by it.")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [Tooltip("16×16 icon.")]
        [SerializeField] private Sprite icon;
        [Tooltip("The species' base avatar sheet (Art/2D/Characters/Spritesheets). Its top-left frame — facing the camera, idle — " +
                 "is the species' picture.")]
        [SerializeField] private Texture2D baseSheet;

        [Tooltip("Stat points the species adds every level (level 1 counts); may be negative.")]
        [SerializeField] private StatBlock statBoost;
        [Tooltip("The quest category this species is good at (success bonus).")]
        [SerializeField] private QuestCategory affinity;

        [Tooltip("Names for this species' adventurers — assign by hand (Tools › Wanderer's Guild › Adventurers › Create Species " +
                 "Name Lists makes and assigns defaults). Empty = GameConfig › Adventurers › Name List.")]
        [SerializeField] private AdventurerNameList nameList;

        public string Id => id;
        public string DisplayName => string.IsNullOrWhiteSpace(displayName) ? id : displayName;
        public Sprite Icon => icon;
        public Texture2D BaseSheet => baseSheet;
        public StatBlock StatBoost => statBoost;
        public QuestCategory Affinity => affinity;
        public AdventurerNameList NameList => nameList;

        public bool HasAffinity(QuestCategory category) => affinity == category;

#if UNITY_EDITOR
        // Editor-only: the Data Studio writes a saved species in place. NOTE: The name list is left untouched.
        public void ApplyRecord(in SpeciesRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            baseSheet = record.BaseSheet;
            statBoost = record.StatBoost;
            affinity = record.Affinity;
        }

        // Editor-only: the name-list tool assigns a list.
        public void SetNameList(AdventurerNameList list) => nameList = list;
#endif
    }
}