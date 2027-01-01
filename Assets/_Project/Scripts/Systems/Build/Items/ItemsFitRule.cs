// Build rule: a room-part change may not take away a wall items hang on, or leave any item without its place (cut through,
// in front of a new door, opened to the outside, a room's floor cut in two).
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: A link in the room-part evaluator's validator chain, added by ItemManager. Every item is re-checked on the
    // layout and rooms the change would produce.
    public sealed class ItemsFitRule : IRoomChangeValidator
    {
        public const string WallReason = "Take the items off this wall first.";

        private readonly Func<ItemLayout> _items;
        private readonly List<Vector2Int> _cells = new();

        // items: the live item layout (ItemManager.Items).
        public ItemsFitRule(Func<ItemLayout> items) => _items = items;

        public string Check(in RoomChange change)
        {
            var items = _items();
            if (items == null || items.Count == 0 || change.Layout == null || change.Change == null)
                return null;

            foreach (var removed in change.Change.Removals)
                if (HoldsWallItems(items, removed, change.After.Grid))
                    return WallReason;

            var site = new ItemSiteContext(change.Layout, change.After, items);
            return (from item in items.Items where ItemChecker.Problem(site, item.Data, item.Placement, item.Id) != null select $"The {item.Data.DisplayName} would lose its place.").FirstOrDefault();
        }

        // NOTE: Removing or replacing a wall that items hang on is refused outright — even when a door's frame would still
        // be behind them.
        private bool HoldsWallItems(ItemLayout items, PlacedRoomPart part, BuildGrid grid)
        {
            foreach (var item in items.Items)
            {
                if (item.Placement.Surface != ItemSurface.Wall)
                    continue;

                var back = ItemFootprint.BackDirection(item.Placement.Rotation);
                ItemFootprint.BackCells(item.Rect, item.Placement.Rotation, _cells);
                foreach (var cell in _cells)
                    if (PartCrossing.EdgeBetween(grid, cell, cell + back, out var edge, out _) && edge == part.Edge)
                        return true;
            }
            return false;
        }
    }
}