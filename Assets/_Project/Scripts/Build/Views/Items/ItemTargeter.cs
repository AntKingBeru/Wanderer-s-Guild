// Works out where an item would go under the pointer: floor items centred on it, wall items on the nearest wall's side
// facing the camera, small accents onto the top of the item under it.
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemTargeter
    {
        // NOTE: How many cells from the pointer a wall item looks for a wall to hang on.
        public const int WallReach = 2;

        private static readonly Vector2Int[] Directions = { Vector2Int.down, Vector2Int.left, Vector2Int.up, Vector2Int.right };

        // rotation: the turn the player chose (R) — used on the floor and on items; a wall item turns to its wall instead.
        // view: the camera's forward in cell space (x, z) — wall items go on the side of the wall the camera sees.
        // ignoreId: the item being moved (it never stands on itself).
        public static ItemPlacement Target(PlaceableData data, Vector2 cell, int rotation, Vector2 view, BuildingLayout layout,
            BuildGrid grid, ItemLayout items, int ignoreId = 0)
        {
            if (data.Mount == PlaceableMount.Wall)
                return OnWall(data, cell, rotation, view, layout, grid);

            var size = ItemFootprint.TurnedSize(data, rotation);
            var origin = Centred(cell, size);
            if (data.CanGoOnItems && ItemPicker.TryHostAt(items, cell, ignoreId, out var host))
            {
                var top = host.Rect;
                if (size.x <= top.width && size.y <= top.height)
                {
                    origin = new Vector2Int(Mathf.Clamp(origin.x, top.xMin, top.xMax - size.x),
                        Mathf.Clamp(origin.y, top.yMin, top.yMax - size.y));
                    return new ItemPlacement(ItemSurface.OnItem, origin, rotation, host.Id);
                }
            }
            return new ItemPlacement(ItemSurface.Floor, origin, rotation);
        }

        // NOTE: The room part nearest the pointer within reach wins (doors too — the checker then says a door's opening isn't a
        // wall). The pointer meets the floor, so aiming at a wall's face lands behind that wall: the side is chosen by the
        // camera (the side it looks at), not by where the pointer landed. With no part in reach, the checker says why.
        private static ItemPlacement OnWall(PlaceableData data, Vector2 cell, int rotation, Vector2 view, BuildingLayout layout,
            BuildGrid grid)
        {
            if (!TryNearestPart(cell, layout, grid, out var near, out var toWall))
                return new ItemPlacement(ItemSurface.Wall, Centred(cell, ItemFootprint.TurnedSize(data, rotation)), rotation);

            // The cell on the camera's side of the wall, its back toward the wall.
            var back = toWall;
            var row = near;
            if (Vector2.Dot(toWall, view) < 0f)
            {
                back = new Vector2Int(-toWall.x, -toWall.y);
                row = near + toWall;
            }

            var turn = System.Array.IndexOf(Directions, back);
            var size = ItemFootprint.TurnedSize(data, turn);
            var origin = Centred(cell, size);
            if (back.y != 0)
                origin.y = back.y < 0 ? row.y : row.y - size.y + 1;
            else
                origin.x = back.x < 0 ? row.x : row.x - size.x + 1;
            return new ItemPlacement(ItemSurface.Wall, origin, turn);
        }

        // near: the cell on the pointer's side of the nearest part; toWall: the step from it across the part.
        private static bool TryNearestPart(Vector2 cell, BuildingLayout layout, BuildGrid grid, out Vector2Int near,
            out Vector2Int toWall)
        {
            var at = ItemPicker.Floor(cell);
            var best = float.MaxValue;
            near = at;
            toWall = default;
            foreach (var direction in Directions)
                for (var step = 0; step < WallReach; step++)
                {
                    var from = at + direction * step;
                    if (!PartCrossing.EdgeBetween(grid, from, from + direction, out var edge, out _) || !layout.Has(edge))
                        continue;
                    var distance = DistanceToBoundary(cell, from, direction);
                    if (distance < best)
                    {
                        best = distance;
                        near = from;
                        toWall = direction;
                    }
                    break;
                }
            return best < float.MaxValue;
        }

        // The min corner that centres a footprint on the pointer (halves round up).
        private static Vector2Int Centred(Vector2 cell, Vector2Int size) =>
            new(Mathf.FloorToInt(cell.x - size.x * 0.5f + 0.5f), Mathf.FloorToInt(cell.y - size.y * 0.5f + 0.5f));

        // From the pointer to the side of `from` the step goes through (where the part stands).
        private static float DistanceToBoundary(Vector2 cell, Vector2Int from, Vector2Int step)
        {
            switch (step.y)
            {
                case < 0:
                    return cell.y - from.y;
                case > 0:
                    return from.y + 1 - cell.y;
            }

            if (step.x < 0)
                return cell.x - from.x;
            return from.x + 1 - cell.x;
        }
    }
}