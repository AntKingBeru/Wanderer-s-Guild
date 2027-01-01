// Item rule: a permanent room station (the office desk) can't be removed — it can still be moved.
namespace WanderersGuild
{
    // NOTE: A link in ItemManager's item validator chain (after StationRoomRule).
    public sealed class PermanentStationRule : IItemChangeValidator
    {
        public string Check(in ItemRequest request, PlacedItem item, ItemSiteContext site)
        {
            if (request.Kind != ItemChangeKind.Remove)
                return null;
            var station = item?.Data as RoomStationData;
            
            return station && station.IsPermanent ? $"The {station.DisplayName} can't be removed — only moved." : null;
        }
    }
}