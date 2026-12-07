// Picture source for avatar sheets: every texture under a folder, shown by its top-left frame (facing the camera, idle); right
// size = 4 rows of whole frames.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SheetFrameSource : IPictureSource
    {
        public SheetFrameSource(string folder, Vector2Int frameSize)
        {
            Folder = folder;
            Size = frameSize;
        }

        // NOTE: The box is one frame.
        public Vector2Int Size { get; }
        public string Folder { get; }
        public string SizeLabel => $"sheets of {Size.x}×{Size.y} frames";

        // NOTE: The sheets are imported as one sprite each, so the textures are listed (their sprites would be the whole strip).
        public List<Object> Load()
        {
            if (!AssetDatabase.IsValidFolder(Folder))
                return new List<Object>();

            return AssetDatabase.FindAssets("t:Texture2D", new[] { Folder })
                .Select(guid => AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(texture => texture)
                .OrderBy(texture => texture.name, StringComparer.OrdinalIgnoreCase)
                .Cast<Object>().ToList();
        }

        public Sprite Preview(Object item) => item is Texture2D sheet ? SheetFrames.First(sheet, Size) : null;

        public bool IsRightSize(Object item) => item is Texture2D sheet && SheetFrames.IsSheet(sheet, Size);
    }
}