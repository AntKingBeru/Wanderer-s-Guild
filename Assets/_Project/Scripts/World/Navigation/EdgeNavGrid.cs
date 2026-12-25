// The avatars' walkable cells on the build system's edge grid: every cell of a reachable room and of the outside, and which
// steps the room parts allow (walls block; doors let people through their opening cells only).
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: An INavGrid strategy for GuildNavigator; it replaces the facility grid at the switch-over (3f). Room ids are the
    // build system's stable ids, the outside is OutsideId (0), and cells of unreachable rooms aren't walkable.
    public sealed class EdgeNavGrid : INavGrid
    {
        public const int OutsideId = 0;
        public const int NotWalkable = -1;

        // NOTE: Opening masks are ints, one bit per cell along a part — plenty for 4-cell modules.
        private const int MaxMaskCells = 31;

        private static readonly Vector2Int[] Directions = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        // Per room part's edge: bit 'i' set = cell 'i' along the part (from its start vertex) can be walked through. 0 = a wall.
        private readonly Dictionary<ModuleEdge, int> _openings = new();
        private readonly List<Vector2Int> _cells = new();
        private int[] _roomIds = Array.Empty<int>(); // NOTE: Per cell of _bounds, row-major from its min corner.
        private BuildGrid _grid;
        private RectInt _bounds; // NOTE: The whole modules' cells — an uneven area's leftover cells aren't walkable.

        public int CellCount => _cells.Count;
        public IReadOnlyList<Vector2Int> Cells => _cells;

        // Goes up on every rebuild.
        public int Version { get; private set; }

        // Rebuilds everything from a layout and the rooms worked out from it (BuildManager's Layout and Rooms).
        public void Rebuild(BuildingLayout layout, RoomMap map)
        {
            _grid = map.Grid;
            var size = new Vector2Int(_grid.ModulesX, _grid.ModulesZ) * _grid.ModuleCells;
            _bounds = new RectInt(_grid.Area.min, size);
            if (_roomIds.Length != size.x * size.y)
                _roomIds = new int[size.x * size.y];

            for (var index = 0; index < _grid.ModuleCount; index++)
            {
                var module = _grid.ModuleAt(index);
                FillModule(module, IdOf(map.RoomOfModule(module)));
            }

            _cells.Clear();
            for (var i = 0; i < _roomIds.Length; i++)
                if (_roomIds[i] != NotWalkable)
                    _cells.Add(new Vector2Int(_bounds.xMin + i % size.x, _bounds.yMin + i / size.x));

            _openings.Clear();
            foreach (var part in layout.Parts)
                _openings[part.Edge] = OpeningMask(part.Data, _grid.ModuleCells);
            Version++;
        }

        public bool IsWalkable(Vector2Int cell) => RoomOf(cell) != NotWalkable;

        public int RoomOf(Vector2Int cell) => _bounds.Contains(cell) ? _roomIds[IndexOf(cell)] : NotWalkable;

        public bool IsOutside(Vector2Int cell) => RoomOf(cell) == OutsideId;

        // NOTE: Inside one module nothing stands in the way. Between modules, the part on the edge crossed decides: none = free,
        // a wall = blocked, a door = only through its opening cells.
        public bool CanStep(Vector2Int from, Vector2Int to)
        {
            if (!IsWalkable(from) || !IsWalkable(to) || Mathf.Abs(to.x - from.x) + Mathf.Abs(to.y - from.y) != 1)
                return false;

            var fromModule = _grid.ModuleOfCell(from);
            var toModule = _grid.ModuleOfCell(to);
            if (fromModule == toModule)
                return true;

            var edge = BuildGrid.Crossing(fromModule, toModule - fromModule);
            if (!_openings.TryGetValue(edge, out var mask))
                return true;

            var corner = _grid.VertexCorner(edge.Vertex);
            var along = edge.Axis == EdgeAxis.X ? from.x - corner.x : from.y - corner.y;
            return along is >= 0 and < MaxMaskCells && (mask & (1 << along)) != 0;
        }

        public void Neighbours(Vector2Int cell, List<Vector2Int> results)
        {
            results.Clear();
            results.AddRange(Directions.Select(direction => cell + direction).Where(next => CanStep(cell, next)));
        }

        // NOTE: A cell beyond the grounds is clamped onto their edge (the nearest cell there); only a cell in an unreachable
        // room needs the full search.
        public bool TryNearest(Vector2Int from, out Vector2Int nearest)
        {
            nearest = from;
            if (IsWalkable(from))
                return true;
            if (_cells.Count == 0)
                return false;

            var clamped = new Vector2Int(Mathf.Clamp(from.x, _bounds.xMin, _bounds.xMax - 1),
                Mathf.Clamp(from.y, _bounds.yMin, _bounds.yMax - 1));
            if (IsWalkable(clamped))
            {
                nearest = clamped;
                return true;
            }

            var best = int.MaxValue;
            foreach (var cell in _cells)
            {
                var distance = Mathf.Abs(cell.x - from.x) + Mathf.Abs(cell.y - from.y);
                if (distance >= best)
                    continue;
                best = distance;
                nearest = cell;
            }
            return true;
        }

        private static int IdOf(Room room) => room == null ? OutsideId : room.IsReachable ? room.Id : NotWalkable;

        private void FillModule(Vector2Int module, int id)
        {
            var origin = _grid.ModuleOrigin(module);
            for (var z = 0; z < _grid.ModuleCells; z++)
                for (var x = 0; x < _grid.ModuleCells; x++)
                    _roomIds[IndexOf(origin + new Vector2Int(x, z))] = id;
        }

        private int IndexOf(Vector2Int cell) => (cell.y - _bounds.yMin) * _bounds.width + (cell.x - _bounds.xMin);

        // NOTE: Measured from the edge's start vertex (its lower x / z end). Doors are symmetric; the guild door opens fully.
        private static int OpeningMask(RoomPartData data, int moduleCells)
        {
            if (!data)
                return 0;

            var opening = data.Opening(moduleCells);
            var mask = 0;
            for (var i = opening.start; i < opening.end && i < MaxMaskCells; i++)
                mask |= 1 << i;
            return mask;
        }
    }
}