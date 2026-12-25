// Turns the pointer's floor point into build targets: the nearest vertex (wall drags), the nearest edge (doors, removing)
// and a straight drag end.
using UnityEngine;

namespace WanderersGuild
{
    public static class BuildPicker
    {
        // The pointer in (fractional) module coordinates.
        public static Vector2 ModulePoint(Vector2 cell, BuildGrid grid) => (cell - grid.Area.min) / grid.ModuleCells;

        // NOTE: Not clamped to the area — a vertex beyond it is refused by the planner with its own reason.
        public static Vector2Int NearestVertex(Vector2 cell, BuildGrid grid)
        {
            var module = ModulePoint(cell, grid);
            return new Vector2Int(RoundHalfUp(module.x), RoundHalfUp(module.y));
        }

        // The edge whose line runs closest to the pointer. distance: from the pointer to that line, in modules (0–0.5).
        public static ModuleEdge NearestEdge(Vector2 cell, BuildGrid grid, out float distance)
        {
            var module = ModulePoint(cell, grid);
            var lineZ = RoundHalfUp(module.y);
            var lineX = RoundHalfUp(module.x);
            var toXEdge = Mathf.Abs(module.y - lineZ);
            var toZEdge = Mathf.Abs(module.x - lineX);

            if (toXEdge <= toZEdge)
            {
                distance = toXEdge;
                return new ModuleEdge(new Vector2Int(Mathf.FloorToInt(module.x), lineZ), EdgeAxis.X);
            }
            distance = toZEdge;
            return new ModuleEdge(new Vector2Int(lineX, Mathf.FloorToInt(module.y)), EdgeAxis.Z);
        }

        // Keeps a drag on one axis: the end follows the pointer along whichever axis it moved further on.
        public static Vector2Int StraightEnd(Vector2Int start, Vector2Int hovered) =>
            Mathf.Abs(hovered.x - start.x) >= Mathf.Abs(hovered.y - start.y)
                ? new Vector2Int(hovered.x, start.y)
                : new Vector2Int(start.x, hovered.y);

        // NOTE: Halves round up, like BuildWorldSpace — never Mathf.RoundToInt (halves to even).
        private static int RoundHalfUp(float value) => Mathf.FloorToInt(value + 0.5f);
    }
}