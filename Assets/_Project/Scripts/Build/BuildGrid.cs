// Geometry of the build area: cells grouped into square modules (one wall model long), module edges and vertices.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Module (0,0) starts at the area's min cell. Vertices run 0...ModulesX / 0...ModulesZ. An X edge at vertex (x,z)
    // separates modules (x,z−1) and (x,z); a Z edge separates (x−1,z) and (x,z). Grid y = world z (Cell Swizzle XZY).
    public sealed class BuildGrid
    {
        public BuildGrid(RectInt area, int moduleCells)
        {
            ModuleCells = Mathf.Max(1, moduleCells);
            Area = area;
            ModulesX = Mathf.Max(0, area.width / ModuleCells);
            ModulesZ = Mathf.Max(0, area.height / ModuleCells);
        }

        public RectInt Area { get; }
        public int ModuleCells { get; }
        public int ModulesX { get; }
        public int ModulesZ { get; }
        public int ModuleCount => ModulesX * ModulesZ;

        // False when the area doesn't split into whole modules (the leftover cells are never built on).
        public bool FitsEvenly => Area.width % ModuleCells == 0 && Area.height % ModuleCells == 0;

        public static BuildGrid From(BuildSettings settings) => new(settings.Area, settings.ModuleCells);

        public bool IsInside(Vector2Int module) =>
            module is { x: >= 0, y: >= 0 } && module.x < ModulesX && module.y < ModulesZ;

        public bool IsVertex(Vector2Int vertex) =>
            vertex is { x: >= 0, y: >= 0 } && vertex.x <= ModulesX && vertex.y <= ModulesZ;

        // NOTE: Edges ON the area's border are valid — outer walls may stand on it.
        public bool IsValid(ModuleEdge edge)
        {
            var v = edge.Vertex;
            return edge.Axis == EdgeAxis.X
                ? v.x >= 0 && v.x < ModulesX && v.y >= 0 && v.y <= ModulesZ
                : v.x >= 0 && v.x <= ModulesX && v.y >= 0 && v.y < ModulesZ;
        }

        // Row-major index of a module (callers check IsInside first).
        public int IndexOf(Vector2Int module) => module.y * ModulesX + module.x;

        public Vector2Int ModuleAt(int index) => new(index % ModulesX, index / ModulesX);

        // The two modules an edge separates: first = below (X edge) / left (Z edge), second = above / right.
        // Either may lie beyond the area.
        public static (Vector2Int first, Vector2Int second) SidesOf(ModuleEdge edge) =>
            edge.Axis == EdgeAxis.X
                ? (edge.Vertex + Vector2Int.down, edge.Vertex)
                : (edge.Vertex + Vector2Int.left, edge.Vertex);

        // The edge crossed when stepping from a module to its neighbor (step = one of the four unit vectors).
        public static ModuleEdge Crossing(Vector2Int module, Vector2Int step)
        {
            if (step == Vector2Int.right)
                return new ModuleEdge(module + Vector2Int.right, EdgeAxis.Z);
            if (step == Vector2Int.left)
                return new ModuleEdge(module, EdgeAxis.Z);
            return step == Vector2Int.up ? new ModuleEdge(module + Vector2Int.up, EdgeAxis.X) : new ModuleEdge(module, EdgeAxis.X);
        }

        // The four edges meeting at a vertex (some may be invalid at the border — they're simply never built).
        public static void EdgesAt(Vector2Int vertex, List<ModuleEdge> into)
        {
            into.Add(new ModuleEdge(vertex, EdgeAxis.X));
            into.Add(new ModuleEdge(vertex + Vector2Int.left, EdgeAxis.X));
            into.Add(new ModuleEdge(vertex, EdgeAxis.Z));
            into.Add(new ModuleEdge(vertex + Vector2Int.down, EdgeAxis.Z));
        }

        // The edges of a straight line between two vertices (same x or same z, in either direction). Adds nothing for
        // a diagonal or a single point; returns whether it was a line.
        public static bool LineEdges(Vector2Int from, Vector2Int to, List<ModuleEdge> into)
        {
            if (from == to || (from.x != to.x && from.y != to.y))
                return false;

            if (from.y == to.y)
            {
                for (var x = Mathf.Min(from.x, to.x); x < Mathf.Max(from.x, to.x); x++)
                    into.Add(new ModuleEdge(new Vector2Int(x, from.y), EdgeAxis.X));
            }
            else
            {
                for (var z = Mathf.Min(from.y, to.y); z < Mathf.Max(from.y, to.y); z++)
                    into.Add(new ModuleEdge(new Vector2Int(from.x, z), EdgeAxis.Z));
            }
            return true;
        }

        // Min cell of a module, and the cell-corner point of a vertex (same maths — a vertex sits on a module's min corner).
        public Vector2Int ModuleOrigin(Vector2Int module) => Area.min + module * ModuleCells;
        public Vector2Int VertexCorner(Vector2Int vertex) => Area.min + vertex * ModuleCells;

        public RectInt ModuleRect(Vector2Int module) => new(ModuleOrigin(module), Vector2Int.one * ModuleCells);

        // NOTE: Floors for cells left of / below the area too, so they land on negative modules (never "inside").
        public Vector2Int ModuleOfCell(Vector2Int cell) =>
            new(FloorDiv(cell.x - Area.xMin, ModuleCells), FloorDiv(cell.y - Area.yMin, ModuleCells));

        private static int FloorDiv(int a, int b) => a >= 0 ? a / b : -((-a + b - 1) / b);
    }
}