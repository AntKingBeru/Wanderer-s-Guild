// Whether a piece of furniture is doing its job: it stands in the same room as one of the room stations it enhances.
using System.Linq;

namespace WanderersGuild
{
    // NOTE: Furniture away from its stations is allowed but does nothing (later, clicking it opens nothing).
    public static class FurnitureLinks
    {
        public static bool Works(PlacedItem furniture, RoomMap map, ItemLayout items)
        {
            if (furniture?.Data is not FurnitureData data || items == null)
                return false;
            var room = ItemRooms.RoomOf(furniture, map);
            if (room == null)
                return false;

            foreach (var item in items.Items)
            {
                if (item.Data is not RoomStationData station || ItemRooms.RoomOf(item, map) != room)
                    continue;
                if (data.Stations.Any(helped => helped == station))
                {
                    return true;
                }
            }
            return false;
        }
    }
}