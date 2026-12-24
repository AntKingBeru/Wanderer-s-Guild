// Rebuilds a layout from the starting layout asset or from a save, and turns saved room anchors back into an id lookup.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class LayoutLoader
    {
        // NOTE: Starting parts are free (paid 0) — removing them gives nothing back.
        public static BuildingLayout FromStartingLayout(StartingLayoutData asset)
        {
            var layout = new BuildingLayout();
            if (!asset)
                return layout;

            foreach (var entry in asset.Parts)
            {
                if (!entry.Part)
                {
                    Debug.LogWarning($"[Build] The starting layout has an empty part at {entry.Edge}; skipped.", asset);
                    continue;
                }
                if (layout.Add(entry.Part, entry.Edge, 0) == null)
                    Debug.LogWarning($"[Build] The starting layout has two parts on {entry.Edge}; the second is skipped.", asset);
            }
            return layout;
        }

        // A part whose id is no longer known is dropped with a warning (walls beyond it may stand alone until fixed).
        public static BuildingLayout FromSave(IReadOnlyList<SavedRoomPart> saved, int nextId, Func<string, RoomPartData> find)
        {
            var layout = new BuildingLayout();
            foreach (var item in saved)
            {
                var data = find(item.PartId);
                if (!data)
                {
                    Debug.LogWarning($"[Build] Saved part #{item.Id} uses '{item.PartId}', which isn't a room part any more; dropped.");
                    continue;
                }
                if (layout.Add(data, item.Edge, item.Paid, item.Id) == null)
                    Debug.LogWarning($"[Build] Saved part #{item.Id} shares {item.Edge} with another part; dropped.");
            }
            layout.ReserveIds(nextId);
            return layout;
        }

        public static Dictionary<Vector2Int, int> Anchors(IReadOnlyList<SavedRoomAnchor> anchors)
        {
            var owners = new Dictionary<Vector2Int, int>();
            foreach (var anchor in anchors)
                if (anchor.RoomId > 0)
                    owners[anchor.Module] = anchor.RoomId;
            return owners;
        }
    }
}