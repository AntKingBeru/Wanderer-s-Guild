// The rooms worked out from one layout: which room (or the outside) every module belongs to.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class RoomMap
    {
        public const int Outside = -1;

        private readonly int[] _owners; // Per module (row-major): room index, or Outside.
        private readonly List<Room> _rooms;

        internal RoomMap(BuildGrid grid, int[] owners, List<Room> rooms)
        {
            Grid = grid;
            _owners = owners;
            _rooms = rooms;
        }

        public BuildGrid Grid { get; }
        public IReadOnlyList<Room> Rooms => _rooms;

        // NOTE: First room id not in use yet — keep it (and save it) so removed rooms' ids are never handed out again.
        public int NextRoomId { get; internal set; } = 1;

        // The room the guild door opens into from the outside; null without a guild door that does.
        public Room GuildDoorRoom { get; internal set; }
        
        // Whether the layout has a guild door at all (once it does, rooms are reached from it only).
        public bool HasGuildDoor { get; internal set; }

        // NOTE: One module per starting room (from the Starting Layout, then the save); the rooms holding them are home rooms,
        // reachable before the guild door exists. Carried to every rebuild.
        public IReadOnlyList<Vector2Int> HomeModules { get; internal set; } = Array.Empty<Vector2Int>();

        public static RoomMap Empty(BuildGrid grid)
        {
            var owners = new int[grid.ModuleCount];
            for (var i = 0; i < owners.Length; i++)
                owners[i] = Outside;
            return new RoomMap(grid, owners, new List<Room>());
        }

        // Room index of a module; Outside beyond the area too.
        public int OwnerIndex(Vector2Int module) => Grid.IsInside(module) ? _owners[Grid.IndexOf(module)] : Outside;

        public bool IsOutside(Vector2Int module) => OwnerIndex(module) == Outside;

        public Room RoomOfModule(Vector2Int module)
        {
            var index = OwnerIndex(module);
            return index == Outside ? null : _rooms[index];
        }

        public Room RoomOfCell(Vector2Int cell) => RoomOfModule(Grid.ModuleOfCell(cell));

        public Room Find(int roomId) => _rooms.FirstOrDefault(room => room.Id == roomId);

        // Every room module with its room's id — what the next rebuild matches its rooms against.
        public Dictionary<Vector2Int, int> OwnerIds()
        {
            var ids = new Dictionary<Vector2Int, int>();
            foreach (var room in _rooms)
                foreach (var module in room.Modules)
                    ids[module] = room.Id;
            return ids;
        }
    }
}