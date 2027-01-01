// Finds the guild door's kept-clear lane (the module behind it, then straight out to the grounds' edge) and which room-part
// edges cross it.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class GuildDoorLanes
    {
        // False without a guild door, or when it doesn't lead from a room to the outside (the evaluator refuses that anyway).
        public static bool TryFind(BuildingLayout layout, RoomMap map, out GuildDoorLane lane)
        {
            lane = default;
            var door = layout.GuildDoor;
            if (door == null)
                return false;

            var grid = map.Grid;
            var (first, second) = BuildGrid.SidesOf(door.Edge);
            var firstOutside = map.IsOutside(first);
            if (firstOutside == map.IsOutside(second))
                return false;

            var inside = firstOutside ? second : first;
            var outside = firstOutside ? first : second;
            var outward = outside - inside;

            // NOTE: A guild door on the grounds' edge has no outside modules in the area — the lane is then just the one behind it.
            var end = inside;
            if (grid.IsInside(outside))
            {
                end = outside;
                while (grid.IsInside(end + outward))
                    end += outward;
            }

            var min = Vector2Int.Min(inside, end);
            var max = Vector2Int.Max(inside, end);
            var cells = new RectInt(grid.ModuleOrigin(min), (max - min + Vector2Int.one) * grid.ModuleCells);
            var insideCell = CellFacing(grid, inside, outward);
            var arrivalCell = end == inside ? insideCell : CellFacing(grid, end, outward);

            lane = new GuildDoorLane(door.Edge, inside, outward, end, cells, insideCell, arrivalCell);
            return true;
        }

        // The edges a wall or door would block the lane on: one per outside module, toward the grounds' edge (the last is on
        // the edge itself). The lane's sides and the guild door's own edge aren't among them.
        public static IEnumerable<ModuleEdge> CrossingEdges(GuildDoorLane lane)
        {
            if (!lane.IsValid || lane.EndModule == lane.InsideModule)
                yield break;

            var module = lane.InsideModule;
            do
            {
                module += lane.Outward;
                yield return BuildGrid.Crossing(module, lane.Outward);
            } while (module != lane.EndModule);
        }

        public static bool Crosses(GuildDoorLane lane, ModuleEdge edge) => CrossingEdges(lane).Any(crossing => crossing == edge);

        public static bool IsClear(GuildDoorLane lane, BuildingLayout layout) => CrossingEdges(lane).All(crossing => !layout.Has(crossing));

        // NOTE: The module's cell on its side facing 'toward', midway along it (cell 2 of 4).
        private static Vector2Int CellFacing(BuildGrid grid, Vector2Int module, Vector2Int toward)
        {
            var origin = grid.ModuleOrigin(module);
            var mid = grid.ModuleCells / 2;
            var last = grid.ModuleCells - 1;
            switch (toward.x)
            {
                case > 0:
                    return origin + new Vector2Int(last, mid);
                case < 0:
                    return origin + new Vector2Int(0, mid);
            }

            if (toward.y > 0)
                return origin + new Vector2Int(mid, last);
            return origin + new Vector2Int(mid, 0);
        }
    }
}