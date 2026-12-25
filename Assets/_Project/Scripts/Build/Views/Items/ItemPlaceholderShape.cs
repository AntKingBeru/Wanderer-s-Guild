// The stand-in box for an item without a model: its size and where it sits from the pivot (the world view and the ghosts
// use the same shape).
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemPlaceholderShape
    {
        private const float Height = 0.8f;
        private const float HangingHeight = 0.6f;
        private const float HangingDepth = 0.1f;
        private const float HangingLift = 1.2f;

        // NOTE: Sized to the item's cells before turning (the root's rotation turns it). A wall item's box sits in front of
        // its pivot (the wall's face); a hanging one (depth 0) is thin and lifted the wall.
        public static void Get(PlaceableData data, ItemSurface surface, out Vector3 size, out Vector3 offset)
        {
            var footprint = data ? data.Footprint : Vector2Int.one;
            var onWall = surface == ItemSurface.Wall;
            var hanging = onWall && footprint.y == 0;
            size = new Vector3(footprint.x, hanging ? HangingHeight : Height, hanging ? HangingDepth : footprint.y);
            offset = onWall ? new Vector3(0f, hanging ? HangingLift : 0f, size.z * 0.5f) : Vector3.zero;
        }
    }
}