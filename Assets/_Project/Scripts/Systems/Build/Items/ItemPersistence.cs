// Writes the items into a save and reads them back (types by id, with their ranks; unknown types are dropped with a warning),
// and lays down the starting layout's items.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemPersistence
    {
        public static void WriteTo(GameSaveData data, ItemLayout items)
        {
            var saved = new List<SavedItem>(items.Count);
            saved.AddRange(items.Items.Select(item => new SavedItem(item.Id, item.Data.Id, item.Placement, item.Paid, item.Rank)));
            data.SetItems(saved);
            data.NextItemId = items.NextId;
        }

        public static ItemLayout FromSave(IReadOnlyList<SavedItem> saved, int nextId, Func<string, PlaceableData> find)
        {
            var items = new ItemLayout();
            foreach (var entry in saved)
            {
                var data = find(entry.ItemId);
                if (!data)
                {
                    Debug.LogWarning($"[Build] Saved item #{entry.Id} uses '{entry.ItemId}', which isn't an item any more; dropped.");
                    continue;
                }
                // NOTE: A rank below the item's unlock rank (an older save) is raised to it.
                if (items.Add(data, entry.Placement, entry.Paid, entry.Id, entry.Rank) == null)
                    Debug.LogWarning($"[Build] Saved item #{entry.Id} shares its id with another item; dropped.");
            }
            items.ReserveIds(nextId);
            return items;
        }

        // NOTE: Starting items are free (paid 0), start at their unlock rank and take ids 1, 2, 3… in list order — their HostIds
        // were captured that way.
        public static ItemLayout FromStartingLayout(StartingLayoutData asset)
        {
            var items = new ItemLayout();
            if (!asset)
                return items;

            var entries = asset.Items;
            for (var i = 0; i < entries.Count; i++)
            {
                if (!entries[i].Item)
                {
                    Debug.LogWarning($"[Build] Starting item {i + 1} has no item type; skipped (anything on it is dropped).", asset);
                    continue;
                }
                var placement = entries[i].Placement;
                if (placement.Surface == ItemSurface.OnItem && !items.TryGet(placement.HostId, out _))
                {
                    Debug.LogWarning($"[Build] Starting item {i + 1} stands on a missing item; skipped.", asset);
                    continue;
                }
                items.Add(entries[i].Item, placement, 0, i + 1);
            }
            return items;
        }
    }
}