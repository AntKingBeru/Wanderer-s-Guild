// Item geometry: the cells an item covers once turned, which of them back onto its wall, and whether it blocks walking.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemFootprint
    {
        // NOTE: Index = quarter turns clockwise. The back starts facing −z; each turn swings it −z → −x → +z → +x.
        private static readonly Vector2Int[] Backs = { Vector2Int.down, Vector2Int.left, Vector2Int.up, Vector2Int.right };

        // Width × depth after turning (odd turns swap them). A hanging wall item still claims one row.
        public static Vector2Int TurnedSize(PlaceableData data, int rotation)
        {
            var size = data ? data.Footprint : Vector2Int.one;
            size.y = Mathf.Max(1, size.y);
            return (rotation & 1) == 0 ? size : new Vector2Int(size.y, size.x);
        }

        public static RectInt Rect(PlaceableData data, ItemPlacement placement) =>
            new(placement.Origin, TurnedSize(data, placement.Rotation));

        // The way the item's back faces (one cell step).
        public static Vector2Int BackDirection(int rotation) => Backs[((rotation % 4) + 4) % 4];

        // NOTE: Rugs never block; items on other items stand on top of something that already does; a hanging wall item
        // (depth 0) is above the floor.
        public static bool BlocksFloor(PlaceableData data, ItemPlacement placement) =>
            data && !data.Walkable && placement.Surface != ItemSurface.OnItem &&
            (placement.Surface == ItemSurface.Floor || data.Footprint.y > 0);

        // The cells along the item's back (a wall item hangs on the wall behind them).
        public static void BackCells(RectInt rect, int rotation, List<Vector2Int> into)
        {
            into.Clear();
            var back = BackDirection(rotation);
            if (back.y != 0)
            {
                var y = back.y < 0 ? rect.yMin : rect.yMax - 1;
                for (var x = rect.xMin; x < rect.xMax; x++)
                    into.Add(new Vector2Int(x, y));
            }
            else
            {
                var x = back.x < 0 ? rect.xMin : rect.xMax - 1;
                for (var y = rect.yMin; y < rect.yMax; y++)
                    into.Add(new Vector2Int(x, y));
            }
        }
    }
}