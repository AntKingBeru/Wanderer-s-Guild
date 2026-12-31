// Checks every room station against the rooms it stands in: one kind of station per room, no more of a station than its
// per-room limit, and each room's size within its stations' limits.
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class RoomStationsCheck
    {
        public const string Mixed = "That would put two kinds of stations in one room.";

        // Null when every station suits its room; otherwise the first problem. Stations outside any room are skipped (the item
        // rules report those).
        // NOTE: Catches wall changes that join two rooms (two armory counters in one room) as well as starting layouts.
        public static string Problem(RoomMap map, ItemLayout items)
        {
            if (map == null || items == null)
                return null;

            var types = new Dictionary<Room, RoomType>();
            var counts = new Dictionary<(Room, RoomStationData), int>();
            foreach (var item in items.Items)
            {
                var station = item.Data as RoomStationData;
                if (!station)
                    continue;
                var room = ItemRooms.RoomOf(item, map);
                if (room == null)
                    continue;

                if (types.TryGetValue(room, out var type) && type != station.RoomType)
                    return Mixed;
                types[room] = station.RoomType;

                var key = (room, station);
                counts.TryGetValue(key, out var count);
                if (StationLimits.IsFull(station, count))
                    return StationLimits.Over(station);
                counts[key] = count + 1;

                var fit = StationRoomFit.Problem(station, room.Size);
                if (fit != null)
                    return fit;
            }
            return null;
        }
    }
}