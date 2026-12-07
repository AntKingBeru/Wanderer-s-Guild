// Avatar sheet helpers for editor previews: whether a texture is a proper sheet, and its top-left frame as a sprite.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class SheetFrames
    {
        // NOTE: Keyed by EntityId (not the obsolete int InstanceID) plus the sheet and frame sizes.
        private static readonly Dictionary<(EntityId id, int width, int height, int frameX, int frameY), Sprite> Cache = new();

        // True for 4 rows (Down, Left, Right, Up) of whole frames — the shape AdventurerSpriteSheet expects.
        public static bool IsSheet(Texture2D sheet, Vector2Int frame) =>
            sheet && frame.x > 0 && frame.y > 0 && sheet.width >= frame.x && sheet.width % frame.x == 0 &&
            sheet.height == frame.y * AdventurerSpriteSheet.Rows;
        
        // A warning for a missing sheet, or one that isn't 4 rows of whole frames (what = "class sheet" → "No class sheet yet.").
        public static void Warn(Texture2D sheet, string what, Vector2Int frame, List<string> warnings)
        {
            if (!sheet)
                warnings.Add($"No {what} yet.");
            else if (!IsSheet(sheet, frame))
                warnings.Add($"The {what} isn't {AdventurerSpriteSheet.Rows} rows of {frame.x}×{frame.y} frames.");
        }

        // The top-left frame (row Down, column 0 = idle) as a sprite; null if the sheet is smaller than one frame.
        // NOTE: Texture rects start at the bottom-left, so the top row sits at height − frame height. These sprites aren't
        // assets (HideAndDontSave); one per sheet and size, gone after a script reload.
        public static Sprite First(Texture2D sheet, Vector2Int frame)
        {
            if (!sheet || frame.x <= 0 || frame.y <= 0 || sheet.width < frame.x || sheet.height < frame.y)
                return null;

            var key = (sheet.GetEntityId(), sheet.width, sheet.height, frame.x, frame.y);
            if (Cache.TryGetValue(key, out var cached))
            {
                // NOTE: An EntityId can be reused after its object is destroyed — a hit only counts if it's cut from this sheet.
                if (cached && cached.texture == sheet)
                    return cached;
                if (cached)
                    Object.DestroyImmediate(cached);
            }

            var sprite = Sprite.Create(sheet, new Rect(0, sheet.height - frame.y, frame.x, frame.y), new Vector2(0.5f, 0.5f),
                                       100f, 0, SpriteMeshType.FullRect);
            sprite.name = $"{sheet.name} (first frame)";
            sprite.hideFlags = HideFlags.HideAndDontSave;
            Cache[key] = sprite;
            return sprite;
        }
    }
}