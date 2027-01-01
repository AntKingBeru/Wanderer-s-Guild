// Checks a starting layout by the build rules: known parts, one per edge, inside the area, one connected network, at least
// one room, at most one guild door (normally none — it's an objective). Every enclosed room becomes a home room.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class StartingLayoutValidator
    {
        public static LayoutReport Validate(IReadOnlyList<LayoutPieceEntry> pieces, BuildGrid grid)
        {
            var report = new LayoutReport();
            var layout = new BuildingLayout();
            var guildDoors = 0;

            foreach (var piece in pieces)
            {
                if (!piece.Part)
                {
                    report.Error($"A piece at {piece.Edge} has no room part.");
                    continue;
                }
                if (!grid.IsValid(piece.Edge))
                {
                    report.Error($"'{piece.Part.Id}' at {piece.Edge} is outside the guild's area.");
                    continue;
                }
                if (layout.Add(piece.Part, piece.Edge, 0) == null)
                {
                    report.Error($"Two parts share {piece.Edge}.");
                    continue;
                }
                if (piece.Part.IsGuildEntrance)
                    guildDoors++;
            }

            if (layout.Count == 0)
                report.Error("The layout has no room parts.");
            if (guildDoors > 1)
                report.Error($"The guild has only one guild door (found {guildDoors}).");
            if (!RoomPartNetwork.IsConnected(layout))
                report.Error("Some parts stand on their own — every part must connect to the rest.");

            // NOTE: Rooms first (no homes yet), then one module of each becomes its home anchor and the map is made again.
            var homes = RoomDetector.Detect(layout, grid).Rooms.Select(room => room.Modules[0]).ToList();
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null, homes);

            if (map.Rooms.Count == 0)
                report.Error("The walls don't enclose a room.");
            if (guildDoors == 1 && map.GuildDoorRoom == null)
                report.Error("The guild door must lead from a room to the outside.");

            // NOTE: With a guild door in the layout, every room must already be reached from it.
            foreach (var room in map.Rooms)
                if (room.State == RoomState.Unusable)
                    report.Warning($"Room {room.Id} ({room.Size.x}×{room.Size.y}) can't be reached from the guild door.");

            report.Layout = layout;
            report.Map = map;
            report.HomeModules = homes.ToArray();
            return report;
        }
    }
}