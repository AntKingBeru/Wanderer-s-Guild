// One enclosed room: its modules and cells, the doors in its walls, whether the guild door leads to it, and its state.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class Room
    {
        private readonly List<Vector2Int> _modules;
        private readonly List<PlacedRoomPart> _doors = new();
        private readonly int _moduleCells;

        internal Room(int index, List<Vector2Int> modules, RectInt cellBounds, int moduleCells)
        {
            Index = index;
            _modules = modules;
            CellBounds = cellBounds;
            _moduleCells = moduleCells;
        }

        // NOTE: Stable across rebuilds (RoomIdMatcher) — what other systems keep (lodging, station rooms). 0 = not given yet.
        public int Id { get; internal set; }

        // Position in this map's room list (changes between rebuilds — never keep it).
        public int Index { get; }

        public IReadOnlyList<Vector2Int> Modules => _modules;

        // Bounding box in cells.
        public RectInt CellBounds { get; }

        // Width × depth of the bounding box in cells — what station room-size limits check.
        public Vector2Int Size => CellBounds.size;

        public int CellArea => _modules.Count * _moduleCells * _moduleCells;

        // False for L-shapes and the like (the bounding box holds cells that aren't the room's).
        public bool IsRectangular => CellArea == Size.x * Size.y;

        // Doors and the guild door in this room's walls (each listed once).
        public IReadOnlyList<PlacedRoomPart> Doors => _doors;
        public bool HasDoor => _doors.Count > 0;

        // NOTE: Reachable = the room the guild door opens into (before there's a guild door: a home room), or a room doors
        // lead to from one that is — through other rooms or the outside (doors to the outside are routes too).
        public bool IsReachable { get; internal set; }

        // One of the starting layout's rooms — usable before the guild door exists, even without a door of its own.
        public bool IsHome { get; internal set; }

        public RoomState State { get; internal set; }

        internal void AddDoor(PlacedRoomPart door)
        {
            if (!_doors.Contains(door))
                _doors.Add(door);
        }

        public override string ToString() => $"Room {Id} ({_modules.Count} modules, {State})";
    }
}