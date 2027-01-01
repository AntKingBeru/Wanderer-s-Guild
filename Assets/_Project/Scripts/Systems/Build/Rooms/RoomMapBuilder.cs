// Builds the finished room map of a layout in one call (Facade): detect rooms, keep their ids, set their states.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomMapBuilder
    {
        // previousOwners / nextId: from the live map (RoomMap.OwnerIds, NextRoomId) or a save; null / 1 for a new guild.
        // homeModules: the starting layout's room anchors (StartingLayoutData.HomeModules, then the save).
        public static RoomMap Build(BuildingLayout layout, BuildGrid grid, IReadOnlyDictionary<Vector2Int, int> previousOwners,
            int nextId, IRoomContents contents, IReadOnlyList<Vector2Int> homeModules = null)
        {
            var map = RoomDetector.Detect(layout, grid, homeModules);
            RoomIdMatcher.Assign(map, previousOwners, nextId);
            RoomStates.Refresh(map, contents);
            return map;
        }

        // The next map after a change to the layout the given map was built from.
        public static RoomMap Rebuild(BuildingLayout layout, RoomMap previous, IRoomContents contents) =>
            Build(layout, previous.Grid, previous.OwnerIds(), previous.NextRoomId, contents, previous.HomeModules);
    }
}