// Aims an item at the pointer for the item tools: where it would go (ItemTargeter), the turn chosen with R, and the checked
// plan — made again only when the spot, the turn, the item, the building, the items or the gold change.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ItemAimer
    {
        private readonly BuildToolContext _context;
        // NOTE: Where it would go (surface, cells, turn, host), then what the plan depends on.
        private ((ItemSurface surface, Vector2Int origin, int rotation, int host) spot, int items, int building, long gold,
            PlaceableData data) _key;
        private bool _hasKey;

        public ItemAimer(BuildToolContext context) => _context = context;

        // The turn the player chose (wall items turn to their wall instead).
        public int Rotation { get; private set; }

        public ItemPlacement Placement { get; private set; }
        public ItemPlan Plan { get; private set; }

        public void Reset(int rotation)
        {
            Rotation = ((rotation % 4) + 4) % 4;
            _hasKey = false;
            Plan = null;
        }

        public void Turn()
        {
            Rotation = (Rotation + 1) % 4;
            _hasKey = false;
        }

        // Forces a fresh plan next time (after a commit).
        public void Invalidate() => _hasKey = false;

        // moving: the item picked up (null when placing a new one). True when the plan was made again — show it then.
        public bool Aim(Vector2 cell, PlaceableData data, PlacedItem moving)
        {
            var manager = _context.Manager;
            var items = _context.Items.Items;
            var placement = ItemTargeter.Target(data, cell, Rotation, _context.ViewDirection, manager.Layout, manager.Grid, items,
                moving?.Id ?? 0);
            var key = ((placement.Surface, placement.Origin, placement.Rotation, placement.HostId), items.Version,
                manager.Layout.Version, _context.Gold, data);
            if (_hasKey && key.Equals(_key))
                return false;

            _key = key;
            _hasKey = true;
            Placement = placement;
            Plan = _context.Items.Plan(moving == null ? ItemRequest.Place(data, placement) : ItemRequest.Move(moving.Id, placement));
            return true;
        }
    }
}