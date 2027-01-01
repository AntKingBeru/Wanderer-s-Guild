// Item rule: a room station placed or moved must have a room type, match the type of the room it goes into, fit within its
// per-room limit, and suit that room's size.
namespace WanderersGuild
{
    // NOTE: A link in ItemManager's item validator chain. Only stations are checked; furniture may stand in any room (it
    // just does nothing away from its stations).
    public sealed class StationRoomRule : IItemChangeValidator
    {
        public const string OtherType = "Another kind of station is already in this room.";
        public const string NoType = "This station has no room type set.";

        public string Check(in ItemRequest request, PlacedItem item, ItemSiteContext site)
        {
            if (request.Kind != ItemChangeKind.Place && request.Kind != ItemChangeKind.Move)
                return null;
            var station = item?.Data as RoomStationData;
            if (!station)
                return null;
            if (station.RoomType == RoomType.None)
                return NoType;

            var room = ItemRooms.RoomOf(item, site.Map);
            if (room == null)
                return null;

            // NOTE: The station being moved doesn't count — moving a room's only station (or its last allowed one) inside it
            // is always fine.
            var type = ItemRooms.TypeOf(room, site.Map, site.Items, item.Id);
            if (type != RoomType.None && type != station.RoomType)
                return OtherType;
            
            return StationLimits.IsFull(station, StationLimits.CountIn(room, station, site.Map, site.Items, item.Id)) ?
                StationLimits.Full(station) :
                StationRoomFit.Problem(station, room.Size);
        }
    }
}