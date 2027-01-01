// The floor cells items keep avatars off: every solid item's cells (rugs, hanging and stacked items block nothing).
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Replaces NavObstacle for items — their prefabs shouldn't carry one (the same cells would be blocked twice).
    public static class ItemNavBlocks
    {
        public static void Collect(ItemLayout items, HashSet<Vector2Int> into)
        {
            into.Clear();
            if (items == null)
                return;

            foreach (var item in items.Items)
            {
                if (!item.BlocksFloor)
                    continue;
                var rect = item.Rect;
                for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                    into.Add(new Vector2Int(x, y));
            }
        }
    }
}