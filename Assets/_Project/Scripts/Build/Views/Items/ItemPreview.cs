// Shows item ghosts for the item tools: an item (and what it carries) where it would go, or the item the Remove tool points
// at — hiding the real models meanwhile — all tinted by whether the change is allowed.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ItemPreview
    {
        private readonly PartGhostPool _ghosts;
        private readonly ItemWorldPresenter _items;
        private readonly BuildWorldSpace _space;
        private readonly float _wallThickness;
        private readonly List<int> _hidden = new();

        public ItemPreview(PartGhostPool ghosts, ItemWorldPresenter items, BuildWorldSpace space, float wallThickness)
        {
            _ghosts = ghosts;
            _items = items;
            _space = space;
            _wallThickness = wallThickness;
        }

        // Ghosts of an item and the items on its top (tops: already placed relative to this item). hideIds: the real models
        // to hide (a picked-up item and its tops); null keeps every model shown.
        public void ShowItems(PlacedItem item, PlacedItem host, IReadOnlyList<PlacedItem> tops, Color color,
            IReadOnlyList<int> hideIds)
        {
            SetHidden(hideIds);
            _ghosts.Begin();
            Place(item, host, color);
            if (tops != null)
                foreach (var top in tops)
                    Place(top, item, color);
            _ghosts.End();
        }

        // The item the Remove tool would take away (or can't): its model hidden, a ghost in its place.
        public void ShowRemoval(PlacedItem item, PlacedItem host, Color color)
        {
            _hidden.Clear();
            _hidden.Add(item.Id);
            if (_items)
                _items.SetHidden(_hidden);
            _ghosts.Begin();
            Place(item, host, color);
            _ghosts.End();
        }

        // Hides the ghosts but keeps the models hidden (an item still held while the pointer is over the UI).
        public void HideGhosts()
        {
            _ghosts.Begin();
            _ghosts.End();
        }

        // Hides every ghost (of the shared pool) and shows the hidden models again.
        public void Clear()
        {
            if (_hidden.Count > 0 && _items)
                _items.ClearHidden();
            _hidden.Clear();
            _ghosts.Begin();
            _ghosts.End();
        }

        private void Place(PlacedItem item, PlacedItem host, Color color)
        {
            ItemPose.Get(item, host, _space, _wallThickness, out var position, out var rotation);
            _ghosts.PlaceItem(item.Data, item.Placement.Surface, position, rotation, color);
        }

        // NOTE: Only tells the presenter when the set changes — it repaints the item models each time.
        private void SetHidden(IReadOnlyList<int> ids)
        {
            var count = ids?.Count ?? 0;
            if (count == _hidden.Count && (count == 0 || Same(ids)))
                return;

            _hidden.Clear();
            if (ids != null)
                _hidden.AddRange(ids);
            if (!_items)
                return;
            if (_hidden.Count == 0)
                _items.ClearHidden();
            else
                _items.SetHidden(_hidden);
        }

        private bool Same(IReadOnlyList<int> ids) => !ids.Where((t, i) => _hidden[i] != t).Any();
    }
}