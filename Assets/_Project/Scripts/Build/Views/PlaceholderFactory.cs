// Makes stand-in boxes for pieces without a model, with the same pivot as the real models (bottom center).
using UnityEngine;

namespace WanderersGuild
{
    public sealed class PlaceholderFactory
    {
        private readonly Material _material;

        public PlaceholderFactory(Material material) => _material = material;

        // size: width (local X) × height × depth (local Z). The box sits on the pivot, centred on it, moved by offset (local).
        // NOTE: The collider is removed — placeholders must never block hover rays or the camera.
        public GameObject Create(string name, Vector3 size, Transform parent, Vector3 offset = default)
        {
            var root = new GameObject(name);
            root.transform.SetParent(parent, false);

            var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
            box.name = "Box";
            box.transform.SetParent(root.transform, false);
            box.transform.localPosition = new Vector3(0f, size.y * 0.5f, 0f) + offset;
            box.transform.localScale = size;

            if (box.TryGetComponent<Collider>(out var collider))
            {
                if (Application.isPlaying) Object.Destroy(collider);
                else Object.DestroyImmediate(collider);
            }
            if (_material && box.TryGetComponent<MeshRenderer>(out var renderer))
                renderer.sharedMaterial = _material;

            return root;
        }
    }
}