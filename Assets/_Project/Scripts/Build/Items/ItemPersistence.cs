// Writes the items into a save and reads them back (types by id; unknown types are dropped with a warning).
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
            saved.AddRange(items.Items.Select(item => new SavedItem(item.Id, item.Data.Id, item.Placement, item.Paid)));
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
                if (items.Add(data, entry.Placement, entry.Paid, entry.Id) == null)
                    Debug.LogWarning($"[Build] Saved item #{entry.Id} shares its id with another item; dropped.");
            }
            items.ReserveIds(nextId);
            return items;
        }
    }
}