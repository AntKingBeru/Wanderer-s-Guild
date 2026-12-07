// Deletes several assets in one AssetDatabase call and reports which went — shared by the studios' stores.
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public static class AssetDeletion
    {
        // The names (IDs) of the assets deleted. NOTE: One DeleteAssets call (faster than one by one, especially under version
        // control); paths it couldn't delete are logged. GetAssetPath(Object) through a lambda — the method group also matches
        // the int overload.
        public static List<string> Delete(IEnumerable<Object> assets)
        {
            var paths = assets.Where(asset => asset).Select(AssetDatabase.GetAssetPath)
                .Where(path => !string.IsNullOrEmpty(path)).Distinct().ToArray();
            if (paths.Length == 0)
                return new List<string>();

            List<string> failed = new();
            AssetDatabase.DeleteAssets(paths, failed);
            if (failed.Count > 0)
                Debug.LogWarning($"[Data Studio] Couldn't delete:\n{string.Join("\n", failed)}");

            return paths.Except(failed).Select(Path.GetFileNameWithoutExtension).ToList();
        }
    }
}