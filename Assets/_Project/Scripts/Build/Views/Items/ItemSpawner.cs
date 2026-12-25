// Spawns an item's model where it belongs — a placeholder box without one — and ties its activity spots to the item.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ItemSpawner
    {
        private const float PlaceholderHeight = 0.8f;
        private const float HangingHeight = 0.6f;
        private const float HangingDepth = 0.1f;
        private const float HangingLift = 1.2f;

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
                model = Placeholder(item, name + " (placeholder)", parent);
                model.transform.SetPositionAndRotation(position, rotation);
            }

            ItemSpots.Attach(model, item.Id);
            return new PieceVisual(model);
        }

        // NOTE: Sized to the item's cells before turning (the root's rotation turns it). A wall item's box sits in front of its
        // pivot (the wall's face); a hanging one is thin and lifted the wall.
        private GameObject Placeholder(PlacedItem item, string name, Transform parent)
        {
            var footprint = item.Data.Footprint;
            var onWall = item.Placement.Surface == ItemSurface.Wall;
            var hanging = onWall && footprint.y == 0;
            var size = new Vector3(footprint.x, hanging ? HangingHeight : PlaceholderHeight, hanging ? HangingDepth : footprint.y);

            var root = _placeholders.Create(name, size, parent);
            if (onWall && root.transform.childCount > 0)
                root.transform.GetChild(0).localPosition += new Vector3(0f, hanging ? HangingLift : 0f, size.z * 0.5f);
            return root;
        }
    }
}