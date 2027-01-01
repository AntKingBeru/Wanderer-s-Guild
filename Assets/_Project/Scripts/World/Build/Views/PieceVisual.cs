// One spawned build piece in the world (a wall, a door, a floor tile, a pillar): its object and the renderers to paint.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class PieceVisual
    {
        public PieceVisual(GameObject root)
        {
            Root = root;
            // NOTE: Inactive children too, so door leaves get the cutaway even while hidden.
            Renderers = root ? root.GetComponentsInChildren<Renderer>(true) : System.Array.Empty<Renderer>();
            BaseHeight = root ? root.transform.position.y : 0f;
        }

        public GameObject Root { get; }
        public Renderer[] Renderers { get; }

        // World height of the piece's pivot (its floor) — Lower cutaway clips at BaseHeight + stub height.
        public float BaseHeight { get; }

        // Hides or shows the piece without destroying it (3b-2: the wall a door ghost would replace).
        public void SetVisible(bool visible)
        {
            foreach (var renderer in Renderers)
                if (renderer)
                    renderer.enabled = visible;
        }
    }
}