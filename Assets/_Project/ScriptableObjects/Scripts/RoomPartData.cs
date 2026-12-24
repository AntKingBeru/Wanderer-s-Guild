// One room part (a wall, a door, the guild door): its cost and model, and which cells of its module people walk through.
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Room Part", fileName = "RoomPart")]
    public class RoomPartData : ScriptableObject, IIdentifiable
    {
        [Header("Identity")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [SerializeField] private Sprite icon;

        [Header("Build")]
        [Tooltip("Gold to place one. Removing or replacing it returns GameConfig › Build › Room Part Refund of what was paid.")]
        [SerializeField] private long cost;
        [Tooltip("The model: one module long (GameConfig › Build › Module Cells), centred on its pivot, running along local X. " +
                 "The guild door's outside faces local +Z.")]
        [SerializeField] private GameObject prefab;

        [Header("Opening")]
        [Tooltip("First cell along the part (0-based) people can walk through. Door: 1; guild door: 0.")]
        [SerializeField, Min(0)] private int openingStart;
        [Tooltip("How many cells people can walk through (0 = a solid wall). Door: 2; guild door: 4.")]
        [SerializeField, Min(0)] private int openingLength;
        [Tooltip("The guild's one front door: it must open from a room to the outside, and placing it again moves it.")]
        [SerializeField] private bool isGuildEntrance;

        public string Id => id;
        public string DisplayName => displayName;
        public Sprite Icon => icon;
        public long Cost => cost < 0 ? 0 : cost;
        public GameObject Prefab => prefab;
        public bool IsGuildEntrance => isGuildEntrance;

        // NOTE: A part people walk through (a door) — doors separate rooms but connect them for reaching.
        public bool HasOpening => openingLength > 0;

        // The walkable cells along the part, clamped to the module so bad values never reach past it.
        public RangeInt Opening(int moduleCells)
        {
            var start = Mathf.Clamp(openingStart, 0, moduleCells);
            return new RangeInt(start, Mathf.Clamp(openingLength, 0, moduleCells - start));
        }

        private void OnValidate()
        {
            if (cost < 0)
                cost = 0;
        }

#if UNITY_EDITOR
        // Editor-only: the Build Studio (and the build self-test) writes a whole part at once.
        public void ApplyRecord(in RoomPartRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            cost = record.Cost < 0 ? 0 : record.Cost;
            prefab = record.Prefab;
            openingStart = record.OpeningStart < 0 ? 0 : record.OpeningStart;
            openingLength = record.OpeningLength < 0 ? 0 : record.OpeningLength;
            isGuildEntrance = record.IsGuildEntrance;
        }
#endif
    }
}