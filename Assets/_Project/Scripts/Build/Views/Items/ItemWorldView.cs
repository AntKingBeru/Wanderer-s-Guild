// Keeps the world's item models in step with an item layout: spawns the missing, destroys the stale.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Keyed by the item object — a moved item is a new object with the same id, so its model is made again in the new
    // place (its activity spots re-register; anyone holding one re-plans).
    public sealed class ItemWorldView
    {
        private readonly ItemSpawner _spawner;
        private readonly Transform _parent;
        private ItemLayout _items;

        public ItemWorldView(ItemSpawner spawner, Transform parent)
        {
            _spawner = spawner;
            _parent = parent;
        }

        public PieceViewSet<PlacedItem> Items { get; } = new();

        public void Sync(ItemLayout items)
        {
            _items = items;
            Items.Sync(items.Items, Spawn);
        }

        public void Clear() => Items.Clear();

        private PieceVisual Spawn(PlacedItem item)
        {
            PlacedItem host = null;
            if (item.Placement.Surface == ItemSurface.OnItem)
                _items.TryGet(item.Placement.HostId, out host);
            return _spawner.Spawn(item, host, _parent);
        }
    }
}