// Which item holds each spot, layer by layer: the floor (solid items), the ground (rugs), wall spots, and tops of items.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Layers don't clash with each other — a table may stand on a rug and under a hanging board; a candle sits on the
    // table's top. Each map stores the owner's id so one item can be left out (when it's the one being moved).
    public sealed class ItemOccupancy
    {
        private readonly Dictionary<Vector2Int, int> _solid = new();
        private readonly Dictionary<Vector2Int, int> _ground = new();
        private readonly Dictionary<(Vector2Int cell, Vector2Int back), int> _wall = new();
        private readonly Dictionary<(int host, Vector2Int cell), int> _tops = new();
        private readonly List<Vector2Int> _scratch = new();

        public ItemOccupancy(ItemLayout items)
        {
            foreach (var item in items.Items)
                Claim(item.Id, item.Data, item.Placement, item.Rect);
        }

        // The id of the solid item on a floor cell (0 = none).
        public int SolidAt(Vector2Int cell) => _solid.GetValueOrDefault(cell, 0);

        // Whether the item would share a spot with another one on its own layer (ignoreId: the item being moved).
        public bool Clashes(PlaceableData data, ItemPlacement placement, RectInt rect, int ignoreId)
        {
            switch (placement.Surface)
            {
                case ItemSurface.OnItem:
                    return AnyCell(rect, cell => Held(_tops, (placement.HostId, cell), ignoreId));
                case ItemSurface.Wall:
                {
                    var back = ItemFootprint.BackDirection(placement.Rotation);
                    ItemFootprint.BackCells(rect, placement.Rotation, _scratch);
                    if (_scratch.Any(cell => Held(_wall, (cell, back), ignoreId)))
                    {
                        return true;
                    }

                    break;
                }
            }

            if (ItemFootprint.BlocksFloor(data, placement))
                return AnyCell(rect, cell => Held(_solid, cell, ignoreId));
            return data.Walkable && placement.Surface == ItemSurface.Floor && AnyCell(rect, cell => Held(_ground, cell, ignoreId));
        }

        private void Claim(int id, PlaceableData data, ItemPlacement placement, RectInt rect)
        {
            if (!data)
                return;

            switch (placement.Surface)
            {
                case ItemSurface.OnItem:
                    ForEachCell(rect, cell => _tops[(placement.HostId, cell)] = id);
                    return;
                case ItemSurface.Wall:
                {
                    var back = ItemFootprint.BackDirection(placement.Rotation);
                    ItemFootprint.BackCells(rect, placement.Rotation, _scratch);
                    foreach (var cell in _scratch)
                        _wall[(cell, back)] = id;
                    break;
                }
            }

            if (ItemFootprint.BlocksFloor(data, placement))
                ForEachCell(rect, cell => _solid[cell] = id);
            else if (data.Walkable && placement.Surface == ItemSurface.Floor)
                ForEachCell(rect, cell => _ground[cell] = id);
        }

        private static bool Held<TKey>(Dictionary<TKey, int> map, TKey key, int ignoreId) =>
            map.TryGetValue(key, out var owner) && owner != ignoreId;

        private static bool AnyCell(RectInt rect, System.Func<Vector2Int, bool> test)
        {
            for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                    if (test(new Vector2Int(x, y)))
                        return true;
            return false;
        }

        private static void ForEachCell(RectInt rect, System.Action<Vector2Int> action)
        {
            for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                    action(new Vector2Int(x, y));
        }
    }
}