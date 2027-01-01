// What every item type shares (room stations, furniture, decorations, lights): cost, unlock rank, model, cells it covers,
// where it goes, and its rank-up costs (none unless the type has ranks).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Template for the four Build Studio tabs — each subclass adds its own fields. Footprint x = width, y = depth (cells,
    // before turning). A wall item with depth 0 just hangs there and blocks nothing on the floor.
    public abstract class PlaceableData : ScriptableObject, IIdentifiable
    {
        [Header("Identity")]
        [SerializeField] private string id;
        [SerializeField] private string displayName;
        [Tooltip("Build menu icon. Later the Build Studio makes it from a render of the model.")]
        [SerializeField] private Sprite icon;

        [Header("Build")]
        [Tooltip("Gold to place one. Removing it returns GameConfig › Build › Item Refund of what was paid.")]
        [SerializeField] private long cost;
        [Tooltip("The guild rank that unlocks it.")]
        [SerializeField] private GuildRank unlockRank = GuildRank.F;
        [Tooltip("The model, its back (wall side) facing local −Z. Pivot: floor items at the centre of their cells on the " +
                 "floor; wall items at the middle of their back, on the floor, against the wall's face.")]
        [SerializeField] private GameObject prefab;

        [Header("Placement")]
        [SerializeField] private PlaceableMount mount = PlaceableMount.Floor;
        [Tooltip("Cells it covers: x = width, y = depth (from its back). Wall items may have depth 0 (hanging).")]
        [SerializeField] private Vector2Int footprint = Vector2Int.one;
        [Tooltip("People walk over it (rugs): blocks no one, may lie in doorways and under other items.")]
        [SerializeField] private bool walkable;
        [Tooltip("Height of its top for items put on it (candles on a table). 0 = nothing can go on it.")]
        [SerializeField, Min(0f)] private float surfaceHeight;

        public string Id => id;
        public string DisplayName => string.IsNullOrEmpty(displayName) ? id : displayName;
        public Sprite Icon => icon;
        public long Cost => cost < 0 ? 0 : cost;
        public GuildRank UnlockRank => unlockRank;
        public GameObject Prefab => prefab;
        public PlaceableMount Mount => mount;
        public bool Walkable => walkable;
        public float SurfaceHeight => surfaceHeight;
        public bool CanHoldItems => surfaceHeight > 0f;

        // NOTE: Width ≥ 1; depth ≥ 1 on the floor, ≥ 0 on a wall.
        public Vector2Int Footprint =>
            new(Mathf.Max(1, footprint.x), Mathf.Max(mount == PlaceableMount.Wall ? 0 : 1, footprint.y));

        public abstract PlaceableKind Kind { get; }

        // Whether it may also stand on top of another item (decorations and lights choose; others never).
        public virtual bool CanGoOnItems => false;

        // Gold for each rank-up from the unlock rank, in order (room stations and furniture; empty = it never ranks up).
        public virtual IReadOnlyList<long> RankUpCosts => Array.Empty<long>();

        protected virtual void OnValidate()
        {
            if (cost < 0)
                cost = 0;
            footprint = Footprint;
        }

#if UNITY_EDITOR
        // Editor-only: the Build Studio (and the item self-test) writes the shared fields at once.
        public void ApplyRecord(in PlaceableRecord record)
        {
            id = record.Id;
            displayName = record.DisplayName;
            icon = record.Icon;
            cost = record.Cost < 0 ? 0 : record.Cost;
            unlockRank = record.UnlockRank;
            prefab = record.Prefab;
            mount = record.Mount;
            footprint = record.Footprint;
            walkable = record.Walkable;
            surfaceHeight = Mathf.Max(0f, record.SurfaceHeight);
            footprint = Footprint;
        }
#endif
    }
}