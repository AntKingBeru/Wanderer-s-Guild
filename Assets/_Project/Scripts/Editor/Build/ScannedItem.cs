// One item instance found under the designer's pieces root: its item type, the placement worked out from where it stands,
// the item it stands on, how far it is from that exact pose, and what's wrong.
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public sealed class ScannedItem
    {
        public ScannedItem(GameObject target, PlaceableData item)
        {
            Target = target;
            Item = item;
        }

        public GameObject Target { get; }
        public PlaceableData Item { get; }

        // False when no placement could be worked out (it isn't upright).
        public bool HasPlace { get; set; }
        public ItemSurface Surface { get; set; }
        public Vector2Int Origin { get; set; }
        public int Rotation { get; set; }

        // The item it stands on (OnItem only).
        public ScannedItem Host { get; set; }

        public Vector3 IdealPosition { get; set; }
        public Quaternion IdealRotation { get; set; }
        public float DistanceError { get; set; }
        public float AngleError { get; set; }
        public float HeightError { get; set; }

        // NOTE: Exact within 0.01 cell / unit and 0.5° — anything else needs Snap first.
        public bool IsSnapped => HasPlace && DistanceError < 0.01f && HeightError < 0.01f && AngleError < 0.5f;

        public string Problem { get; set; }

        // The cells it covers (the same for every surface).
        public RectInt Rect => ItemFootprint.Rect(Item, new ItemPlacement(ItemSurface.Floor, Origin, Rotation));

        // As a placed item for the pose maths (ids don't matter there).
        public PlacedItem AsPlaced() => new(0, Item, new ItemPlacement(Surface, Origin, Rotation, Host != null ? 1 : 0), 0);
    }
}