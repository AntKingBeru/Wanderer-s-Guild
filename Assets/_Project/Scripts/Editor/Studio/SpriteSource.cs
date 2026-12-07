// Picture source for plain sprites (icons): every sprite under a folder, sprite sheets included; right size = exactly the box.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpriteSource : IPictureSource
    {
        public SpriteSource(string folder, Vector2Int size)
        {
            Folder = folder;
            Size = size;
        }

        public Vector2Int Size { get; }
        public string Folder { get; }
        public string SizeLabel => $"{Size.x}×{Size.y} sprites";

        // NOTE: One texture can hold many sprites, so every sprite in each asset is listed.
        public List<Object> Load()
        {
            List<Sprite> sprites = new();
            if (AssetDatabase.IsValidFolder(Folder))
            {
                foreach (var path in AssetDatabase.FindAssets("t:Sprite", new[] { Folder }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
                    sprites.AddRange(AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>());
            }
            return sprites.OrderBy(sprite => sprite.name, StringComparer.OrdinalIgnoreCase).Cast<Object>().ToList();
        }

        public Sprite Preview(Object item) => item as Sprite;

        public bool IsRightSize(Object item) =>
            item is Sprite sprite && Mathf.RoundToInt(sprite.rect.width) == Size.x && Mathf.RoundToInt(sprite.rect.height) == Size.y;
    }
}