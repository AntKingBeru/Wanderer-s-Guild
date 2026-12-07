// Finds the GameConfig prefab for editor tools — GameConfig has no instance in Edit Mode, so its settings are read from the asset.
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class GameConfigPrefab
    {
        // The first prefab named GameConfig that has the component, or null.
        public static GameConfig Find()
        {
            foreach (var guid in AssetDatabase.FindAssets("GameConfig t:Prefab"))
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                if (prefab && prefab.TryGetComponent(out GameConfig config))
                    return config;
            }
            return null;
        }
    }
}