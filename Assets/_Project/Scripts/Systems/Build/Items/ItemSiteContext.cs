// Everything an item check looks at, gathered once: the building and its rooms, the items, who holds which spot, the
// doorways and the guild door's lane.
using System.Collections.Generic;

namespace WanderersGuild
{
    // NOTE: Made per check (the build tools re-plan only when their target or a layout version changes) — never kept
    // across changes.
    public sealed class ItemSiteContext
    {
        public ItemSiteContext(BuildingLayout layout, RoomMap map, ItemLayout items)
        {
            Layout = layout;
            Map = map;
            Items = items;
            Occupancy = new ItemOccupancy(items);
            DoorFronts = DoorFrontCells.Collect(layout, map.Grid);
            HasLane = GuildDoorLanes.TryFind(layout, map, out var lane);
            Lane = lane;
        }

        public BuildingLayout Layout { get; }
        public RoomMap Map { get; }
        public BuildGrid Grid => Map.Grid;
        public ItemLayout Items { get; }
        public ItemOccupancy Occupancy { get; }
        public HashSet<UnityEngine.Vector2Int> DoorFronts { get; }
        public bool HasLane { get; }
        public GuildDoorLane Lane { get; }
    }
}