// Picture source for avatar sheets: every texture under a folder, shown by its top-left frame (facing the camera, idle) scaled to
// the box; right size = 4 rows of whole frames.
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
        // NOTE: frameSize cuts the sheet and judges its shape; boxSize is only how big the box is (the species box is one frame,
        // the class box 16×16).
        public SheetFrameSource(string folder, Vector2Int frameSize, Vector2Int boxSize)
        {
            Folder = folder;
            FrameSize = frameSize;
            Size = boxSize;
        }

        public Vector2Int Size { get; }
        public Vector2Int FrameSize { get; }
        public string Folder { get; }
        public string SizeLabel => $"sheets of {FrameSize.x}×{FrameSize.y} frames";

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

        public Sprite Preview(Object item) => item is Texture2D sheet ? SheetFrames.First(sheet, FrameSize) : null;

        public bool IsRightSize(Object item) => item is Texture2D sheet && SheetFrames.IsSheet(sheet, FrameSize);
    }
}