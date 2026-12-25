// Pooled see-through copies of room parts, items (and a vertex marker) for build previews: each frame's ghosts are placed
// between Begin and End; the rest of the pool hides.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class PartGhostPool
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        // NOTE: Keys for parts without a model share placeholder boxes; the marker has its own.
        private static readonly object WallPlaceholderKey = new();
        private static readonly object MarkerKey = new();

        private readonly Dictionary<object, List<PieceVisual>> _pool = new();
        private readonly Dictionary<object, int> _used = new();
        private readonly MaterialPropertyBlock _block = new();
        private readonly Transform _root;
        private readonly Transform _sleeping;
        private readonly BuildWorldSpace _space;
        private readonly BuildViewSettings _views;
        private readonly Material _ghostMaterial;
        private readonly PlaceholderFactory _placeholders;

        public PartGhostPool(Transform parent, BuildWorldSpace space, BuildViewSettings views, Material ghostMaterial)
        {
            _space = space;
            _views = views;
            _ghostMaterial = ghostMaterial;
            _placeholders = new PlaceholderFactory(null);

            _root = new GameObject("Build Ghosts").transform;
            _root.SetParent(parent, false);

            // NOTE: Prefabs are copied under this inactive holder and stripped there, so none of their scripts ever wake.
            var sleeping = new GameObject("Ghost Factory");
            sleeping.SetActive(false);
            sleeping.transform.SetParent(_root, false);
            _sleeping = sleeping.transform;
        }

        public void Begin() => _used.Clear();

        // A ghost of a room part on its edge (faceFirstSide: turned round — the guild door facing the outside).
        public void PlacePart(RoomPartData part, ModuleEdge edge, bool faceFirstSide, Color color)
        {
            var prefab = part ? part.Prefab : null;
            var key = prefab ? prefab : WallPlaceholderKey;
            var size = new Vector3(_space.Build.ModuleCells, _views.WallHeight, _views.WallThickness);
            Place(key, prefab, size, _space.EdgeCentre(edge), _space.EdgeRotation(edge, faceFirstSide), color);
        }

        // A ghost of an item at its pose (ItemPose). Items without a model share boxes of the same shape.
        // NOTE: Ghosts never carry activity spots or other scripts — Strip removes them before anything wakes.
        public void PlaceItem(PlaceableData data, ItemSurface surface, Vector3 position, Quaternion rotation, Color color)
        {
            var prefab = data ? data.Prefab : null;
            ItemPlaceholderShape.Get(data, surface, out var size, out var offset);
            var key = prefab ? prefab : (object)(size, offset);
            Place(key, prefab, size, position, rotation, color, offset);
        }

        // A pillar-sized ghost on a vertex (where a wall drag would start).
        public void PlaceMarker(Vector2Int vertex, Color color)
        {
            var size = new Vector3(_views.WallThickness, _views.WallHeight, _views.WallThickness);
            Place(MarkerKey, _views.PillarPrefab, size, _space.VertexPosition(vertex), Quaternion.identity, color);
        }

        // Hides every ghost not placed since Begin.
        public void End()
        {
            foreach (var pair in _pool)
            {
                _used.TryGetValue(pair.Key, out var used);
                for (var i = used; i < pair.Value.Count; i++)
                    if (pair.Value[i].Root)
                        pair.Value[i].Root.SetActive(false);
            }
        }

        public void Clear()
        {
            if (_root)
                Object.Destroy(_root.gameObject);
            _pool.Clear();
            _used.Clear();
        }

        private void Place(object key, GameObject prefab, Vector3 placeholderSize, Vector3 position, Quaternion rotation,
            Color color, Vector3 placeholderOffset = default)
        {
            if (!_pool.TryGetValue(key, out var list))
                _pool[key] = list = new List<PieceVisual>();
            _used.TryGetValue(key, out var index);
            _used[key] = index + 1;

            if (index >= list.Count)
                list.Add(Create(prefab, placeholderSize, placeholderOffset));

            var ghost = list[index];
            ghost.Root.transform.SetPositionAndRotation(position, rotation);
            Tint(ghost, color);
            ghost.Root.SetActive(true);
        }

        private PieceVisual Create(GameObject prefab, Vector3 placeholderSize, Vector3 placeholderOffset)
        {
            var copy = prefab
                ? Object.Instantiate(prefab, _sleeping)
                : _placeholders.Create("Ghost (placeholder)", placeholderSize, _sleeping, placeholderOffset);
            Strip(copy);

            copy.SetActive(false);
            copy.transform.SetParent(_root, false);
            var ghost = new PieceVisual(copy);
            if (_ghostMaterial)
                foreach (var renderer in ghost.Renderers)
                {
                    var materials = new Material[renderer.sharedMaterials.Length];
                    for (var i = 0; i < materials.Length; i++)
                        materials[i] = _ghostMaterial;
                    renderer.sharedMaterials = materials;
                }
            return ghost;
        }

        // NOTE: One shared ghost material; the color goes through a property block (no material copies).
        private void Tint(PieceVisual ghost, Color color)
        {
            _block.Clear();
            _block.SetColor(BaseColorId, color);
            _block.SetColor(ColorId, color);
            foreach (var renderer in ghost.Renderers)
                if (renderer)
                    renderer.SetPropertyBlock(_block);
        }

        // NOTE: DestroyImmediate is safe here — these are runtime copies, never assets.
        private static void Strip(GameObject copy)
        {
            foreach (var collider in copy.GetComponentsInChildren<Collider>(true))
                Object.DestroyImmediate(collider);
            foreach (var behaviour in copy.GetComponentsInChildren<MonoBehaviour>(true))
                Object.DestroyImmediate(behaviour);
        }
    }
}