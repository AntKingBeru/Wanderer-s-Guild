// Fits the camera's bounds area around every room part (plus padding).
using UnityEngine;

namespace WanderersGuild
{
    public static class BuildCameraBounds
    {
        public static void Fit(CameraBoundsArea area, BuildingLayout layout, BuildWorldSpace space, float padding)
        {
            if (!area || layout.Count == 0)
                return;

            Vector2Int min = new(int.MaxValue, int.MaxValue), max = new(int.MinValue, int.MinValue);
            foreach (var part in layout.Parts)
            {
                min = Vector2Int.Min(min, Vector2Int.Min(part.Edge.Vertex, part.Edge.End));
                max = Vector2Int.Max(max, Vector2Int.Max(part.Edge.Vertex, part.Edge.End));
            }

            Vector3 a = space.VertexPosition(min), b = space.VertexPosition(max);
            area.SetArea((a + b) * 0.5f, new Vector2(Mathf.Abs(b.x - a.x) + padding * 2f, Mathf.Abs(b.z - a.z) + padding * 2f));
        }
    }
}