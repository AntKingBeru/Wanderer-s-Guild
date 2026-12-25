// Works out where the items on top of a moved item end up: the same spot on its top, turned with it.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemCarry
    {
        // NOTE: The spot is kept in the host's own cells. Each quarter turn clockwise maps a spot at (x, y), w × h, on a W × H
        // top to (y, W − x − w), h × w, on the H × W top — and the carried item turns with its host.
        public static ItemPlacement Follow(PlacedItem top, RectInt oldHost, int oldRotation, RectInt newHost, int newRotation)
        {
            var turns = ((newRotation - oldRotation) % 4 + 4) % 4;
            var offset = top.Rect.min - oldHost.min;
            var size = top.Rect.size;
            var box = oldHost.size;
            for (var i = 0; i < turns; i++)
            {
                offset = new Vector2Int(offset.y, box.x - offset.x - size.x);
                size = new Vector2Int(size.y, size.x);
                box = new Vector2Int(box.y, box.x);
            }
            return new ItemPlacement(ItemSurface.OnItem, newHost.min + offset, top.Placement.Rotation + turns, top.Placement.HostId);
        }

        // The items standing on a host (cleared first).
        public static void CollectTops(ItemLayout items, int hostId, List<PlacedItem> into)
        {
            into.Clear();
            into.AddRange(items.Items.Where(item => item.Placement.Surface == ItemSurface.OnItem && item.Placement.HostId == hostId));
        }
    }
}