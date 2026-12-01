// Tells whether the GameConfig prefab references an asset directly (e.g. a class or species in Starting Party), so a delete
// prompt can warn that it must be reassigned.
using System;
using System.Linq;
using UnityEditor;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public static class GameConfigReferences
    {
        public static bool References(Object asset)
        {
            var assetPath = AssetDatabase.GetAssetPath(asset);
            if (string.IsNullOrEmpty(assetPath))
                return false;

            return AssetDatabase.FindAssets("GameConfig t:Prefab").Select(AssetDatabase.GUIDToAssetPath).Any(prefabPath =>
                Array.IndexOf(AssetDatabase.GetDependencies(prefabPath, false), assetPath) >= 0);
        }
    }
}