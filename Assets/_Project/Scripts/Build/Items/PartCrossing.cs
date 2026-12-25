// What stands between two side-by-side cells on the edge grid: nothing (same module, or an empty edge), a wall, or a door.
using UnityEngine;

namespace WanderersGuild
{
    public static class PartCrossing
    {
        // The module edge between two side-by-side cells and the cell's place along it (0 = at the edge's start vertex).
        // False when both cells are in one module (no edge between them).
        public static bool EdgeBetween(BuildGrid grid, Vector2Int from, Vector2Int to, out ModuleEdge edge, out int along)
        {
            edge = default;
            along = 0;
            var fromModule = grid.ModuleOfCell(from);
            var toModule = grid.ModuleOfCell(to);
            if (fromModule == toModule)
                return false;

            edge = BuildGrid.Crossing(fromModule, toModule - fromModule);
            var corner = grid.VertexCorner(edge.Vertex);
            along = edge.Axis == EdgeAxis.X ? from.x - corner.x : from.y - corner.y;
            return true;
        }

        // NOTE: The same rule as EdgeNavGrid.CanStep (no part, or through a door's opening), straight from a layout — for
        // checks on preview layouts that have no nav grid.
        public static bool Allows(BuildingLayout layout, BuildGrid grid, Vector2Int from, Vector2Int to)
        {
            if (!EdgeBetween(grid, from, to, out var edge, out var along) || !layout.TryGet(edge, out var part))
                return true;
            return IsOpenAt(part, along, grid.ModuleCells);
        }

        // A solid stretch of wall stands between the two cells (a wall, or a door's frame beside its opening).
        public static bool IsSolidWall(BuildingLayout layout, BuildGrid grid, Vector2Int from, Vector2Int to, out PlacedRoomPart part)
        {
            part = null;
            return EdgeBetween(grid, from, to, out var edge, out var along) && layout.TryGet(edge, out part) &&
                   !IsOpenAt(part, along, grid.ModuleCells);
        }

        private static bool IsOpenAt(PlacedRoomPart part, int along, int moduleCells)
        {
            if (!part.Data)
                return false;
            var opening = part.Data.Opening(moduleCells);
            return along >= opening.start && along < opening.end;
        }
    }
}