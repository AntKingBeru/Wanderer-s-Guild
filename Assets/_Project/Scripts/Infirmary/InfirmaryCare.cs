// Infirmary care: which beds are patient beds (infirmary bed furniture doing its job in an infirmary), who is lying in one,
// and how fast they recover there.
namespace WanderersGuild
{
    // NOTE: "Lying there" = the avatar has reached the bed's spot (ActivitySpotRegistry.TryGetReached), not while walking to
    // it. One patient per Bed spot, so the infirmary beds decide how many are cared for at once. Lodging beds (stations) are
    // never patient beds.
    public static class InfirmaryCare
    {
        // NOTE: Patients recover at normal speed until the infirmary furniture gets its effect (after the UI overhaul) — the
        // bed's multiplier replaces this then.
        private const float SpeedBeforeEffects = 1f;

        // Recovery speed for this adventurer right now (1 = normal).
        public static float SpeedFor(int adventurerId) => IsCaredFor(adventurerId) ? SpeedBeforeEffects : 1f;

        // True while they're lying in an infirmary bed.
        public static bool IsCaredFor(int adventurerId) =>
            ActivitySpotRegistry.TryGetReached(adventurerId, out var spot) && IsInfirmaryBed(spot);

        // A Bed spot in furniture that stands with one of its stations, in an Infirmary room.
        public static bool IsInfirmaryBed(ActivitySpot spot)
        {
            if (!spot || spot.Kind != SpotKind.Bed || spot.ItemId == 0 || !ItemManager.HasInstance || !BuildManager.HasInstance)
                return false;

            var items = ItemManager.Instance.Items;
            if (!items.TryGet(spot.ItemId, out var item) || item.Data is not FurnitureData)
                return false;

            var map = BuildManager.Instance.Rooms;
            return FurnitureLinks.Works(item, map, items) &&
                   ItemManager.Instance.RoomTypeOf(ItemRooms.RoomOf(item, map)) == RoomType.Infirmary;
        }
    }
}