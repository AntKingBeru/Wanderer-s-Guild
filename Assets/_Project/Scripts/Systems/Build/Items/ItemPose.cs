// Where an item's model stands in the world: floor items at the center of their cells, wall items against the wall's face,
// items on top of items on the host's top — all turned to their placement.
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemPose
    {
        // host: the item it stands on (OnItem only; null otherwise). wallThickness: GameConfig › Build Views › Wall Thickness.
        public static void Get(PlacedItem item, PlacedItem host, BuildWorldSpace space, float wallThickness,
            out Vector3 position, out Quaternion rotation)
        {
            var placement = item.Placement;
            var rect = item.Rect;
            var back = ItemFootprint.BackDirection(placement.Rotation);
            var backWorld = space.CellDirection(back);
            rotation = Quaternion.LookRotation(-backWorld, Vector3.up);

            var centre = rect.center;
            if (placement.Surface == ItemSurface.Wall)
            {
                // NOTE: The middle of its back edge (on the wall's center line), pushed off it by half the wall's thickness.
                var depth = back.x != 0 ? rect.width : rect.height;
                position = space.CellPoint(centre + (Vector2)back * (depth * 0.5f)) - backWorld * (wallThickness * 0.5f);
            }
            else
            {
                position = space.CellPoint(centre);
            }

            if (placement.Surface == ItemSurface.OnItem && host != null && host.Data)
                position += Vector3.up * host.Data.SurfaceHeight;
        }
    }
}