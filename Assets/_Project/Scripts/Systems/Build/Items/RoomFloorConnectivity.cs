// Whether a room's free floor stays in one piece — every free cell can still be walked to from every other.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomFloorConnectivity
    {
        private static readonly Vector2Int[] Steps = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        // blocked: cells solid items stand on. NOTE: Steps follow the room's own walls too (a partition with a gap), and
        // never leave the room. A room with no free cell at all counts as in one piece.
        public static bool IsConnected(Room room, BuildingLayout layout, BuildGrid grid, Func<Vector2Int, bool> blocked)
        {
            var free = new HashSet<Vector2Int>();
            foreach (var module in room.Modules)
            {
                var origin = grid.ModuleOrigin(module);
                for (var y = 0; y < grid.ModuleCells; y++)
                    for (var x = 0; x < grid.ModuleCells; x++)
                    {
                        var cell = origin + new Vector2Int(x, y);
                        if (!blocked(cell))
                            free.Add(cell);
                    }
            }
            if (free.Count == 0)
                return true;

            var reached = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();
            using (var first = free.GetEnumerator())
            {
                first.MoveNext();
                reached.Add(first.Current);
                queue.Enqueue(first.Current);
            }

            while (queue.Count > 0)
            {
                var cell = queue.Dequeue();
                foreach (var step in Steps)
                {
                    var next = cell + step;
                    if (free.Contains(next) && !reached.Contains(next) && PartCrossing.Allows(layout, grid, cell, next))
                    {
                        reached.Add(next);
                        queue.Enqueue(next);
                    }
                }
            }
            return reached.Count == free.Count;
        }
    }
}