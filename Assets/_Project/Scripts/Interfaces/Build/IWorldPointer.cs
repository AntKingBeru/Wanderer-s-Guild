// Where the pointer meets the guild floor (Strategy: straight from the camera, or through the game's world view).
using UnityEngine;

namespace WanderersGuild
{
    public interface IWorldPointer
    {
        // False when the pointer is over the given UI (toolbar), outside the view, or its ray misses the floor.
        // panelPosition: the pointer in UI-panel pixels, for the cursor label.
        bool TryRead(Vector2 screen, BuildToolbarView toolbar, out Vector3 floor, out Vector2 panelPosition);
    }
}