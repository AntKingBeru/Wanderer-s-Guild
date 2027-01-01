// Whether the room parts form one connected network (parts touch when they share a vertex) — walls never stand alone.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomPartNetwork
    {
        // NOTE: The network grows from the starting room and every new part touches it, so a change that splits it would
        // leave some parts standing on their own.
        public static bool IsConnected(BuildingLayout layout)
        {
            if (layout.Count <= 1)
                return true;

            var visited = new HashSet<ModuleEdge>();
            var queue = new Queue<ModuleEdge>();
            var around = new List<ModuleEdge>(4);

            using (var parts = layout.Parts.GetEnumerator())
            {
                parts.MoveNext();
                if (parts.Current != null)
                {
                    visited.Add(parts.Current.Edge);
                    queue.Enqueue(parts.Current.Edge);
                }
            }

            while (queue.Count > 0)
            {
                var edge = queue.Dequeue();
                Visit(layout, edge.Vertex, around, visited, queue);
                Visit(layout, edge.End, around, visited, queue);
            }
            return visited.Count == layout.Count;
        }

        // Queues every unvisited part meeting at a vertex.
        private static void Visit(BuildingLayout layout, Vector2Int vertex, List<ModuleEdge> around, HashSet<ModuleEdge> visited,
            Queue<ModuleEdge> queue)
        {
            around.Clear();
            BuildGrid.EdgesAt(vertex, around);
            foreach (var next in around.Where(next => layout.Has(next) && visited.Add(next)))
                queue.Enqueue(next);
        }
    }
}