// Where the automatic pieces go: a floor tile under every room module, a pillar wherever parts of both axes meet.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class BuildPieceLayout
    {
        // NOTE: Rooms only — the outside (and open, unenclosed areas) gets no floor.
        public static List<Vector2Int> FloorModules(RoomMap map)
        {
            var modules = new List<Vector2Int>();
            foreach (var room in map.Rooms)
                modules.AddRange(room.Modules);
            return modules;
        }

        // Vertices where an X part and a Z part meet — corners, T-junctions and crossings. Straight joints between two walls
        // of one axis and loose wall ends get none.
        public static HashSet<Vector2Int> PillarVertices(BuildingLayout layout)
        {
            var vertices = new HashSet<Vector2Int>();
            foreach (var part in layout.Parts)
            {
                TryAdd(layout, part.Edge.Vertex, vertices);
                TryAdd(layout, part.Edge.End, vertices);
            }
            return vertices;
        }

        // NOTE: X parts meeting a vertex start there or end there (one module left); likewise Z parts (one module down).
        private static void TryAdd(BuildingLayout layout, Vector2Int vertex, HashSet<Vector2Int> vertices)
        {
            if (vertices.Contains(vertex))
                return;

            var hasX = layout.Has(new ModuleEdge(vertex, EdgeAxis.X)) || layout.Has(new ModuleEdge(vertex + Vector2Int.left, EdgeAxis.X));
            var hasZ = layout.Has(new ModuleEdge(vertex, EdgeAxis.Z)) || layout.Has(new ModuleEdge(vertex + Vector2Int.down, EdgeAxis.Z));
            if (hasX && hasZ)
                vertices.Add(vertex);
        }
    }
}