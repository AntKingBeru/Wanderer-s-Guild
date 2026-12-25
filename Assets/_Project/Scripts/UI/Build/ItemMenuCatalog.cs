// The items one tab of the item menu lists: that kind only, by unlock rank, then cost, then name.
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class ItemMenuCatalog
    {
        public static List<PlaceableData> For(IEnumerable<PlaceableData> catalog, PlaceableKind kind) =>
            catalog.Where(item => item && item.Kind == kind)
                .OrderBy(item => (int)item.UnlockRank)
                .ThenBy(item => item.Cost)
                .ThenBy(item => item.DisplayName, StringComparer.Ordinal)
                .ToList();

        public static bool IsUnlocked(PlaceableData item, GuildRank rank) => (int)rank >= (int)item.UnlockRank;
    }
}