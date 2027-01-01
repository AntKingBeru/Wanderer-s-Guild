// Hides wall items (and what stands on them) on walls the cutaway takes down — they'd float otherwise — and items the
// build tools hide (picked up, or about to be removed); shows them again once neither applies.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Uses the same rules and view buckets as WallCutaway, so items and walls change together.
    public sealed class ItemCutaway
    {
        private readonly BuildViewSettings _settings;
        private readonly List<Vector2Int> _cells = new();
        private int _viewKey = int.MinValue;

        public ItemCutaway(BuildViewSettings settings) => _settings = settings;

        // Repaint on the next Update whatever the view (after items or walls change).
        public void Invalidate() => _viewKey = int.MinValue;

        // hidden: ids the build tools hide right now (they stay hidden whatever the walls do).
        public void Update(Vector3 cameraForward, BuildingLayout layout, RoomMap map, ItemLayout items, ItemWorldView view,
            ICollection<int> hidden)
        {
            var flat = new Vector2(cameraForward.x, cameraForward.z);
            var mode = _settings.CutawayMode;
            var key = mode == WallCutawayMode.Off ? -1 : CutawayRules.ViewKey(flat, _settings.FacingThreshold) * 4 + (int)mode;
            if (key == _viewKey)
                return;
            _viewKey = key;

            var cut = mode == WallCutawayMode.Off ? null : CutawayRules.CutEdges(layout, map, flat, _settings.FacingThreshold);
            foreach (var pair in view.Items.Views)
                pair.Value.SetVisible(!hidden.Contains(pair.Key.Id) &&
                                      (cut == null || !IsOnCutWall(pair.Key, items, cut, map.Grid)));
        }

        // NOTE: An item on another item follows its host.
        private bool IsOnCutWall(PlacedItem item, ItemLayout items, HashSet<ModuleEdge> cut, BuildGrid grid)
        {
            if (item.Placement.Surface == ItemSurface.OnItem)
                return items.TryGet(item.Placement.HostId, out var host) && IsOnCutWall(host, items, cut, grid);
            if (item.Placement.Surface != ItemSurface.Wall)
                return false;

            var back = ItemFootprint.BackDirection(item.Placement.Rotation);
            ItemFootprint.BackCells(item.Rect, item.Placement.Rotation, _cells);
            foreach (var cell in _cells)
                if (PartCrossing.EdgeBetween(grid, cell, cell + back, out var edge, out _) && cut.Contains(edge))
                    return true;
            return false;
        }
    }
}