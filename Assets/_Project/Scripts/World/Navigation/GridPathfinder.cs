// A* over the guild's nav grid: 8 directions (no cutting corners or crossing walls), extra cost near walls and furniture,
// octile heuristic, node-capped. Returns the cells after the start.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class GridPathfinder
    {
        private static readonly Vector2Int[] Diagonals = { new(1, 1), new(1, -1), new(-1, 1), new(-1, -1) };

        private readonly Dictionary<Vector2Int, Vector2Int> _cameFrom = new();
        private readonly Dictionary<Vector2Int, float> _cost = new();
        private readonly NavOpenSet _open = new();
        private readonly HashSet<Vector2Int> _closed = new();
        private readonly List<Vector2Int> _neighbours = new();
        private readonly List<(Vector2Int cell, float length)> _steps = new();

        // Fills path with the cells to walk (start excluded, goal included). False if unreachable, the goal is blocked, or
        // the node cap was hit.
        // NOTE: The start may be blocked (getting up from a chair or bed); blocked cells are never entered otherwise.
        public bool TryFind(INavGrid grid, NavClearanceMap clearance, Vector2Int start, Vector2Int goal, int maxNodes,
            List<Vector2Int> path)
        {
            path.Clear();
            if (!grid.IsWalkable(start) || !grid.IsWalkable(goal) || clearance.IsBlocked(goal))
                return false;
            if (start == goal)
                return true;

            _cameFrom.Clear();
            _cost.Clear();
            _open.Clear();
            _closed.Clear();

            _cost[start] = 0f;
            _open.Push(start, Heuristic(start, goal));

            var visited = 0;
            while (_open.Count > 0)
            {
                var current = _open.Pop();
                if (!_closed.Add(current))
                    continue;

                if (current == goal)
                {
                    Rebuild(start, goal, path);
                    return true;
                }

                if (++visited > maxNodes)
                    return false;

                CollectSteps(grid, clearance, current);
                foreach (var (next, length) in _steps)
                {
                    if (_closed.Contains(next))
                        continue;

                    var cost = _cost[current] + length + clearance.ExtraCost(next);
                    if (_cost.TryGetValue(next, out var known) && cost >= known)
                        continue;

                    _cost[next] = cost;
                    _cameFrom[next] = current;
                    _open.Push(next, cost + Heuristic(next, goal));
                }
            }

            return false;
        }

        // NOTE: Straight steps follow the grid (walls and door openings); diagonal steps follow NavSteps.CanMoveDiagonal.
        private void CollectSteps(INavGrid grid, NavClearanceMap clearance, Vector2Int current)
        {
            _steps.Clear();

            grid.Neighbours(current, _neighbours);
            foreach (var next in _neighbours.Where(next => !clearance.IsBlocked(next)))
                _steps.Add((next, 1f));

            foreach (var direction in Diagonals)
            {
                var next = current + direction;
                if (NavSteps.CanMoveDiagonal(grid, clearance, current, next))
                    _steps.Add((next, NavSteps.DiagonalLength));
            }
        }

        private void Rebuild(Vector2Int start, Vector2Int goal, List<Vector2Int> path)
        {
            for (var cell = goal; cell != start; cell = _cameFrom[cell])
                path.Add(cell);
            path.Reverse();
        }

        // NOTE: Octile distance — exact on an empty 8-way grid, never more than the real cost (extra costs are ≥ 0).
        private static float Heuristic(Vector2Int a, Vector2Int b)
        {
            float dx = Mathf.Abs(a.x - b.x), dy = Mathf.Abs(a.y - b.y);
            return dx + dy + (NavSteps.DiagonalLength - 2f) * Mathf.Min(dx, dy);
        }
    }
}