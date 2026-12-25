// Converts between the build grid (cells, modules, edges, vertices) and world space, through the scene's Unity Grid.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Uses only Grid.CellToWorld (the same call the rest of the game uses) and inverts it with the grid's own axes,
    // so it doesn't depend on how the Grid's swizzle treats the inverse calls. Grid: Cell Size 1, Cell Swizzle XZY.
    public sealed class BuildWorldSpace
    {
        private readonly Vector3 _origin;
        private readonly Vector3 _cellX;
        private readonly Vector3 _cellZ;

        public BuildWorldSpace(Grid grid, BuildGrid build)
        {
            Build = build;
            _origin = grid.CellToWorld(Vector3Int.zero);
            _cellX = grid.CellToWorld(new Vector3Int(1, 0, 0)) - _origin;
            _cellZ = grid.CellToWorld(new Vector3Int(0, 1, 0)) - _origin;
        }

        public BuildGrid Build { get; }

        // World point of a cell corner given in (possibly fractional) cell coordinates.
        public Vector3 CellPoint(Vector2 cell) => _origin + _cellX * cell.x + _cellZ * cell.y;
        
        // A cell-space direction (x, y) as a world direction (normalized) — the grid's own axes.
        public Vector3 CellDirection(Vector2 direction) => (_cellX * direction.x + _cellZ * direction.y).normalized;

        public Vector3 VertexPosition(Vector2Int vertex) => CellPoint(Build.VertexCorner(vertex));

        public Vector3 ModuleCentre(Vector2Int module) =>
            CellPoint(Build.ModuleOrigin(module) + Vector2.one * (Build.ModuleCells * 0.5f));

        // NOTE: Models are centred on their pivot and run along local X, so a part sits on its edge's midpoint.
        public Vector3 EdgeCentre(ModuleEdge edge)
        {
            var half = Build.ModuleCells * 0.5f;
            var corner = (Vector2)Build.VertexCorner(edge.Vertex);
            return CellPoint(corner + (edge.Axis == EdgeAxis.X ? new Vector2(half, 0f) : new Vector2(0f, half)));
        }

        // Local +X along the edge; local +Z toward the edge's second side (above an X edge, right of a Z edge).
        // faceFirstSide turns it round (the guild door faces the outside).
        public Quaternion EdgeRotation(ModuleEdge edge, bool faceFirstSide = false) =>
            Quaternion.LookRotation(SideDirection(edge.Axis) * (faceFirstSide ? -1f : 1f), Vector3.up);

        // The world direction from an edge's first side to its second.
        public Vector3 SideDirection(EdgeAxis axis) => (axis == EdgeAxis.X ? _cellZ : _cellX).normalized;

        // Cell coordinates (fractional) of a world point on the floor plane.
        public Vector2 ToCell(Vector3 world)
        {
            var offset = world - _origin;
            return new Vector2(Vector3.Dot(offset, _cellX) / _cellX.sqrMagnitude, Vector3.Dot(offset, _cellZ) / _cellZ.sqrMagnitude);
        }

        // The edge a part-shaped object stands on: its axis from the object's right (local X) and its vertex from its
        // position. error = how far it is from that edge's exact pose (cells; degrees). False when it isn't axis-aligned.
        // NOTE: Halves round up (never Mathf.RoundToInt, which rounds them to even) — a layout sitting exactly half a module
        // off then maps every piece to its own edge, all off the same way, which Snap can fix in one move.
        public bool TryEdgeAt(Vector3 position, Vector3 right, out ModuleEdge edge, out float distanceError, out float angleError)
        {
            edge = default;
            distanceError = angleError = float.MaxValue;

            var flat = new Vector3(right.x, 0f, right.z);
            if (flat.sqrMagnitude < 1e-6f)
                return false;
            flat.Normalize();

            var alongX = Vector3.Angle(flat, _cellX.normalized);
            var alongZ = Vector3.Angle(flat, _cellZ.normalized);
            var axis = Mathf.Min(alongX, 180f - alongX) <= Mathf.Min(alongZ, 180f - alongZ) ? EdgeAxis.X : EdgeAxis.Z;
            var raw = axis == EdgeAxis.X ? alongX : alongZ;
            angleError = Mathf.Min(raw, 180f - raw);

            var module = (ToCell(position) - Build.Area.min) / Build.ModuleCells;
            var vertex = axis == EdgeAxis.X
                ? new Vector2Int(RoundHalfUp(module.x - 0.5f), RoundHalfUp(module.y))
                : new Vector2Int(RoundHalfUp(module.x), RoundHalfUp(module.y - 0.5f));
            edge = new ModuleEdge(vertex, axis);

            var ideal = ToCell(EdgeCentre(edge));
            distanceError = Vector2.Distance(ideal, ToCell(position));
            return true;
        }

        private static int RoundHalfUp(float value) => Mathf.FloorToInt(value + 0.5f);
    }
}