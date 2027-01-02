// Points the GameConfig prefab at the Config Set (edited as prefab contents, then saved), so every scene instance gets it.
using UnityEditor;
using WanderersGuild.EditorTools.Studio;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class GameConfigPrefabLink
    {
        private const string SetField = "configSet"; // NOTE: GameConfig's one serialized field after C2.

        /// <param name="set"></param>
        /// <param name="result">The prefab's path when linked, else why not.</param>
        public static bool TryLink(ConfigSet set, out string result)
        {
            var found = GameConfigPrefab.Find();
            var path = found ? AssetDatabase.GetAssetPath(found) : null;
            if (string.IsNullOrEmpty(path))
            {
                result = "No GameConfig prefab found — assign the Config Set on GameConfig by hand.";
                return false;
            }

            var root = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var config = root.GetComponentInChildren<GameConfig>(true);
                using var serialized = new SerializedObject(config);
                var property = serialized.FindProperty(SetField);
                if (property == null)
                {
                    result = $"GameConfig has no '{SetField}' field — paste the new GameConfig.cs first (step 3).";
                    return false;
                }

                property.objectReferenceValue = set;
                serialized.ApplyModifiedPropertiesWithoutUndo();
                PrefabUtility.SaveAsPrefabAsset(root, path, out var saved);
                result = saved ? path : $"Saving {path} failed.";
                return saved;
            }
            finally
            {
                PrefabUtility.UnloadPrefabContents(root); // NOTE: Always — the contents live in a hidden preview scene.
            }
        }
    }
}