// Which room an item stands in (by its cells — a wall item by the row in front of its wall, an item on another by its host's
// cells), and what kind of room that is (from its room stations).
namespace WanderersGuild
{
    public static class ItemRooms
    {
        // Null when it isn't inside a room (shouldn't happen to a placed item — the item rules keep them indoors).
        public static Room RoomOf(PlacedItem item, RoomMap map) => item != null && map != null ? map.RoomOfCell(item.Rect.min) : null;

        // The room's type: its stations' room type (they always share one); None = no station (a hallway).
        // ignoreId: an item to leave out (the station being moved).
        // NOTE: Worked out each time, never stored — splitting or joining rooms just reads the stations again.
        public static RoomType TypeOf(Room room, RoomMap map, ItemLayout items, int ignoreId = 0)
        {
            if (room == null || items == null)
                return RoomType.None;
            foreach (var item in items.Items)
                if (item.Id != ignoreId && item.Data is RoomStationData station && RoomOf(item, map) == room)
                    return station.RoomType;
            return RoomType.None;
        }
    }
}