// Works out a layout's rooms: flood fills modules between room parts, marks the outside from the area's border, then
// finds each room's doors and which rooms are reachable (from the guild door, or the home rooms before it exists).
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomDetector
    {
        private const int Unvisited = -2;
        private static readonly Vector2Int[] Steps = { Vector2Int.right, Vector2Int.left, Vector2Int.up, Vector2Int.down };

        // NOTE: Neither room ids nor states are given here — use RoomMapBuilder, which runs RoomIdMatcher and RoomStates next.
        // 'homeModules': the starting layout's room anchors (null = none — nothing is reachable until the guild door exists).
        public static RoomMap Detect(BuildingLayout layout, BuildGrid grid, IReadOnlyList<Vector2Int> homeModules = null)
        {
            if (grid.ModuleCount == 0)
                return RoomMap.Empty(grid);

            var owners = new int[grid.ModuleCount];
            for (var i = 0; i < owners.Length; i++)
                owners[i] = Unvisited;

            var queue = new Queue<Vector2Int>();
            SeedOutside(layout, grid, owners, queue);
            Flood(layout, grid, owners, queue, RoomMap.Outside, null);

            var rooms = new List<Room>();
            for (var index = 0; index < owners.Length; index++)
            {
                if (owners[index] != Unvisited)
                    continue;

                var modules = new List<Vector2Int>();
                var start = grid.ModuleAt(index);
                owners[index] = rooms.Count;
                queue.Enqueue(start);
                Flood(layout, grid, owners, queue, rooms.Count, modules);
                rooms.Add(new Room(rooms.Count, modules, CellBounds(grid, modules), grid.ModuleCells));
            }

            var map = new RoomMap(grid, owners, rooms) { HasGuildDoor = layout.GuildDoor != null };
            MarkHomes(map, homeModules);
            var links = LinkDoors(layout, map);
            MarkReachable(map, links);
            return map;
        }

        // NOTE: A border module is outside when nothing stands on its border edge (the area's edge itself is open).
        private static void SeedOutside(BuildingLayout layout, BuildGrid grid, int[] owners, Queue<Vector2Int> queue)
        {
            for (var x = 0; x < grid.ModulesX; x++)
            {
                TrySeed(layout, grid, owners, queue, new Vector2Int(x, 0), new ModuleEdge(new Vector2Int(x, 0), EdgeAxis.X));
                TrySeed(layout, grid, owners, queue, new Vector2Int(x, grid.ModulesZ - 1),
                    new ModuleEdge(new Vector2Int(x, grid.ModulesZ), EdgeAxis.X));
            }
            for (var z = 0; z < grid.ModulesZ; z++)
            {
                TrySeed(layout, grid, owners, queue, new Vector2Int(0, z), new ModuleEdge(new Vector2Int(0, z), EdgeAxis.Z));
                TrySeed(layout, grid, owners, queue, new Vector2Int(grid.ModulesX - 1, z),
                    new ModuleEdge(new Vector2Int(grid.ModulesX, z), EdgeAxis.Z));
            }
        }

        private static void TrySeed(BuildingLayout layout, BuildGrid grid, int[] owners, Queue<Vector2Int> queue,
            Vector2Int module, ModuleEdge border)
        {
            var index = grid.IndexOf(module);
            if (owners[index] != Unvisited || layout.Has(border))
                return;
            owners[index] = RoomMap.Outside;
            queue.Enqueue(module);
        }

        // Spreads an owner to every module reachable without crossing a room part (doors block too — they split rooms).
        private static void Flood(BuildingLayout layout, BuildGrid grid, int[] owners, Queue<Vector2Int> queue, int owner,
            List<Vector2Int> collected)
        {
            while (queue.Count > 0)
            {
                var module = queue.Dequeue();
                collected?.Add(module);

                foreach (var step in Steps)
                {
                    var next = module + step;
                    if (!grid.IsInside(next) || owners[grid.IndexOf(next)] != Unvisited)
                        continue;
                    if (layout.Has(BuildGrid.Crossing(module, step)))
                        continue;

                    owners[grid.IndexOf(next)] = owner;
                    queue.Enqueue(next);
                }
            }
        }

        private static RectInt CellBounds(BuildGrid grid, List<Vector2Int> modules)
        {
            int minX = int.MaxValue, minZ = int.MaxValue, maxX = int.MinValue, maxZ = int.MinValue;
            foreach (var module in modules)
            {
                minX = Mathf.Min(minX, module.x);
                minZ = Mathf.Min(minZ, module.y);
                maxX = Mathf.Max(maxX, module.x);
                maxZ = Mathf.Max(maxZ, module.y);
            }
            var min = grid.ModuleOrigin(new Vector2Int(minX, minZ));
            return new RectInt(min, new Vector2Int(maxX - minX + 1, maxZ - minZ + 1) * grid.ModuleCells);
        }

        // NOTE: Reaching works on a graph of the rooms (node = room index) plus the outside (node = room count). Every door —
        // the guild door too — joins the owners on its two sides, so doors to the outside are routes like any other.
        // A door with the same owner on both sides joins nothing.
        private static List<int>[] LinkDoors(BuildingLayout layout, RoomMap map)
        {
            var outsideNode = map.Rooms.Count;
            var links = new List<int>[outsideNode + 1];
            for (var i = 0; i < links.Length; i++)
                links[i] = new List<int>();

            foreach (var part in layout.Parts)
            {
                if (!part.HasOpening)
                    continue;

                var (first, second) = BuildGrid.SidesOf(part.Edge);
                var a = map.OwnerIndex(first);
                var b = map.OwnerIndex(second);
                if (a == b)
                    continue;

                if (a != RoomMap.Outside)
                    map.Rooms[a].AddDoor(part);
                if (b != RoomMap.Outside)
                    map.Rooms[b].AddDoor(part);

                if (part.IsGuildEntrance && map.GuildDoorRoom == null && (a == RoomMap.Outside || b == RoomMap.Outside))
                    map.GuildDoorRoom = map.Rooms[a == RoomMap.Outside ? b : a];

                var nodeA = a == RoomMap.Outside ? outsideNode : a;
                var nodeB = b == RoomMap.Outside ? outsideNode : b;
                links[nodeA].Add(nodeB);
                links[nodeB].Add(nodeA);
            }
            return links;
        }

        // NOTE: A home module that's no longer inside a room (walls moved) just marks nothing.
        private static void MarkHomes(RoomMap map, IReadOnlyList<Vector2Int> homeModules)
        {
            if (homeModules == null)
                return;
            map.HomeModules = homeModules;
            foreach (var module in homeModules)
            {
                var room = map.RoomOfModule(module);
                if (room != null)
                    room.IsHome = true;
            }
        }

        // NOTE: Once the guild door exists, reaching starts there only (adventurers walk in through it — a starting room
        // linked to it by no route becomes unusable). Before that, it starts from every home room. Either way it spreads
        // through doors, the outside included.
        private static void MarkReachable(RoomMap map, List<int>[] links)
        {
            var reached = new bool[links.Length];
            var queue = new Queue<int>();
            foreach (var room in map.Rooms)
                if (map.HasGuildDoor ? room == map.GuildDoorRoom : room.IsHome)
                {
                    reached[room.Index] = true;
                    queue.Enqueue(room.Index);
                }

            while (queue.Count > 0)
                foreach (var next in links[queue.Dequeue()].Where(next => !reached[next]))
                {
                    reached[next] = true;
                    queue.Enqueue(next);
                }

            foreach (var room in map.Rooms)
                room.IsReachable = reached[room.Index];
        }
    }
}