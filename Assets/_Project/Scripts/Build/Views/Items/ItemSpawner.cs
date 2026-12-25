// Spawns an item's model where it belongs — a placeholder box without one — and ties its activity spots to the item.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ItemSpawner
    {
        private readonly BuildWorldSpace _space;
        private readonly BuildViewSettings _settings;
        private readonly PlaceholderFactory _placeholders;

        public ItemSpawner(BuildWorldSpace space, BuildViewSettings settings)
        {
            _space = space;
            _settings = settings;
            _placeholders = new PlaceholderFactory(settings.PlaceholderMaterial);
        }

        public BuildWorldSpace Space => _space;

        // host: the item it stands on (OnItem only).
        public PieceVisual Spawn(PlacedItem item, PlacedItem host, Transform parent)
        {
            ItemPose.Get(item, host, _space, _settings.WallThickness, out var position, out var rotation);
            var name = $"{item.Data.Id} #{item.Id}";

            GameObject model;
            if (item.Data.Prefab)
            {
                model = Object.Instantiate(item.Data.Prefab, position, rotation, parent);
                model.name = name;
            }
            else
            {
                ItemPlaceholderShape.Get(item.Data, item.Placement.Surface, out var size, out var offset);
                model = _placeholders.Create(name + " (placeholder)", size, parent, offset);
                model.transform.SetPositionAndRotation(position, rotation);
            }

            ItemSpots.Attach(model, item.Id);
            return new PieceVisual(model);
        }
    }
}