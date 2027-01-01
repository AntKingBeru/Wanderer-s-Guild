// How many of one room station a room holds, and the reasons given when a room would hold too many.
using System.Linq;

namespace WanderersGuild
{
    public static class StationLimits
    {
        public static string Full(RoomStationData station) => $"This room can't take another {station.DisplayName}.";
        public static string Over(RoomStationData station) => $"That would leave a room with too many of the {station.DisplayName}.";

        // Stations of this asset in the room. ignoreId: an item to leave out (the one being moved).
        public static int CountIn(Room room, RoomStationData station, RoomMap map, ItemLayout items, int ignoreId = 0)
        {
            if (room == null || !station || items == null)
                return 0;
            
            return items.Items.Count(item => item.Id != ignoreId && item.Data == station && ItemRooms.RoomOf(item, map) == room);
        }

        // True when one more would break the station's per-room limit.
        public static bool IsFull(RoomStationData station, int alreadyThere) =>
            station.HasMaxPerRoom && alreadyThere >= station.MaxPerRoom;
    }
}