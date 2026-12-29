// Checks a starting layout's items by the item rules, one by one in list order (hosts before what stands on them), then the
// room stations against their rooms, and builds the item layout they make.
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class StartingItemsValidator
    {
        // NOTE: Items get ids 1, 2, 3… in list order (as when a new guild loads them), so a HostId is its host's place in the
        // list. An item that breaks a rule is reported and left out; what stands on it then reports "nothing to put it on".
        public static ItemLayout Validate(IReadOnlyList<LayoutItemEntry> entries, BuildingLayout layout, RoomMap map,
            LayoutReport report)
        {
            var items = new ItemLayout();
            for (var i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                if (!entry.Item)
                {
                    report.Error($"Item {i + 1} has no item type.");
                    continue;
                }

                if (entry.Item is RoomStationData { RoomType: RoomType.None })
                {
                    report.Error($"'{entry.Item.Id}' has no room type set.");
                    continue;
                }

                var problem = ItemChecker.Problem(new ItemSiteContext(layout, map, items), entry.Item, entry.Placement);
                if (problem != null)
                    report.Error($"'{entry.Item.Id}' at {entry.Placement.Origin}: {problem}");
                else
                    items.Add(entry.Item, entry.Placement, 0, i + 1);
            }

            var stations = RoomStationsCheck.Problem(map, items);
            if (stations != null)
                report.Error(stations);

            report.Items = items;
            return items;
        }
    }
}