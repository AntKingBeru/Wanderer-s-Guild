// Asset file helpers for the editor tools: make the folders along a path, and load-or-create an asset in place (GUID kept).
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Utilities
{
    public static class EditorAssets
    {
        // NOTE: Every missing folder along a forward-slash path that starts at "Assets". Call outside StartAssetEditing.
        public static void EnsureFolder(string assetFolder)
        {
            if (string.IsNullOrEmpty(assetFolder))
                return;

            var parts = assetFolder.Split('/');
            var current = parts[0]; // "Assets"

            for (var i = 1; i < parts.Length; i++)
            {
                var next = $"{current}/{parts[i]}";
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }

        // The asset at the path, or a new one created there. NOTE: An existing asset is reused, so its GUID survives.
        public static T LoadOrCreate<T>(string assetPath) where T : ScriptableObject
        {
            var asset = AssetDatabase.LoadAssetAtPath<T>(assetPath);
            if (asset)
                return asset;

            asset = ScriptableObject.CreateInstance<T>();
            AssetDatabase.CreateAsset(asset, assetPath);
            return asset;
        }
    }
}