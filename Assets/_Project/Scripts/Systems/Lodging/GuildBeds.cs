// Which items are the guild's beds — every room station of the Lodging type is one bed — and picking a free one.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    // NOTE: A bed is known by its item id, which a move or a rank-up keeps (the model is made again, the id isn't). Infirmary
    // beds are furniture, not lodging beds (InfirmaryCare).
    public static class GuildBeds
    {
        public static bool IsBed(PlacedItem item) =>
            item is { Data: RoomStationData { RoomType: RoomType.Lodging } };

        public static bool IsBed(ItemLayout items, int itemId) =>
            items != null && items.TryGet(itemId, out var item) && IsBed(item);

        public static int Count(ItemLayout items) => items == null ? 0 : items.Items.Count(IsBed);

        // The free bed with the lowest id (the oldest) — the same choice every time.
        public static bool TryFree(ItemLayout items, BedAssignments taken, out int bedId)
        {
            bedId = 0;
            if (items == null)
                return false;
            foreach (var item in items.Items)
                if (IsBed(item) && !taken.IsTaken(item.Id) && (bedId == 0 || item.Id < bedId))
                    bedId = item.Id;
            return bedId != 0;
        }

        // Every bed's id, lowest first.
        public static void Collect(ItemLayout items, List<int> into)
        {
            into.Clear();
            if (items == null)
                return;
            into.AddRange(from item in items.Items where IsBed(item) select item.Id);
            into.Sort();
        }
    }
}