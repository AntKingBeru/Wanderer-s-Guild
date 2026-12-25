// Finds the item under the pointer's floor cell (what's on top first, then solid items, wall items, rugs), and the item a
// small accent could stand on there.
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemPicker
    {
        // NOTE: The pointer meets the floor plane, so a wall item is also found from the cell just behind its wall (where a
        // click on its lower part lands) — higher up it isn't, until the pointer reads models (later).
        public static bool TryAt(ItemLayout items, Vector2 cell, out PlacedItem picked)
        {
            picked = null;
            if (items == null)
                return false;

            var at = Floor(cell);
            var best = -1;
            foreach (var item in items.Items)
            {
                var rank = Rank(item, at);
                if (rank <= best)
                    continue;
                best = rank;
                picked = item;
            }
            return picked != null;
        }

        // The item whose top could hold something on this cell (ignoreId: the item being moved — never its own host).
        public static bool TryHostAt(ItemLayout items, Vector2 cell, int ignoreId, out PlacedItem host)
        {
            host = null;
            if (items == null)
                return false;

            var at = Floor(cell);
            foreach (var item in items.Items)
            {
                if (item.Id == ignoreId || !item.Data || !item.Data.CanHoldItems ||
                    item.Placement.Surface == ItemSurface.OnItem || !item.Rect.Contains(at))
                    continue;
                host = item;
                return true;
            }
            return false;
        }

        public static Vector2Int Floor(Vector2 cell) => new(Mathf.FloorToInt(cell.x), Mathf.FloorToInt(cell.y));

        // NOTE: Higher wins: 4 on top of an item, 3 a solid floor item, 2 a wall item, 1 a rug; −1 not under the pointer.
        private static int Rank(PlacedItem item, Vector2Int at)
        {
            var placement = item.Placement;
            if (placement.Surface == ItemSurface.Wall)
                return item.Rect.Contains(at) || item.Rect.Contains(at - ItemFootprint.BackDirection(placement.Rotation)) ? 2 : -1;
            if (!item.Rect.Contains(at))
                return -1;
            if (placement.Surface == ItemSurface.OnItem)
                return 4;
            return item.BlocksFloor ? 3 : 1;
        }
    }
}