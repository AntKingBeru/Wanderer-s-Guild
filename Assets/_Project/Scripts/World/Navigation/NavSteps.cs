// The step rules paths share (GridPathfinder, PathSmoother): a straight step is a grid step into a free cell; a diagonal one
// stays in one room, never cuts a corner and never crosses a wall.
using UnityEngine;

namespace WanderersGuild
{
    public static class NavSteps
    {
        public const float DiagonalLength = 1.41421356f;

        public static bool CanMoveStraight(INavGrid grid, NavClearanceMap clearance, Vector2Int from, Vector2Int to) =>
            !clearance.IsBlocked(to) && grid.CanStep(from, to);

        // NOTE: Both side cells must be free and in the same room, and all four straight legs must be legal steps — a wall
        // between two cells of one room (a wall end, a partition with a gap) blocks the diagonal past it too.
        public static bool CanMoveDiagonal(INavGrid grid, NavClearanceMap clearance, Vector2Int from, Vector2Int to)
        {
            if (Mathf.Abs(to.x - from.x) != 1 || Mathf.Abs(to.y - from.y) != 1)
                return false;

            var room = grid.RoomOf(from);
            var sideA = new Vector2Int(to.x, from.y);
            var sideB = new Vector2Int(from.x, to.y);
            return room >= 0 &&
                   IsFreeIn(grid, clearance, to, room) &&
                   IsFreeIn(grid, clearance, sideA, room) &&
                   IsFreeIn(grid, clearance, sideB, room) &&
                   grid.CanStep(from, sideA) && grid.CanStep(sideA, to) &&
                   grid.CanStep(from, sideB) && grid.CanStep(sideB, to);
        }

        private static bool IsFreeIn(INavGrid grid, NavClearanceMap clearance, Vector2Int cell, int room) =>
            grid.RoomOf(cell) == room && !clearance.IsBlocked(cell);
    }
}