// Tells whether a game config section asset references an asset directly (e.g. a class or species in Starting Party), so a
// delete prompt can warn that it must be reassigned.
using System;
using System.Linq;
using UnityEditor;
using WanderersGuild.EditorTools.ConfigTools;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public static class GameConfigReferences
    {
        public static bool References(Object asset)
        {
            var assetPath = AssetDatabase.GetAssetPath(asset);
            var set = EditorConfig.Set;
            if (string.IsNullOrEmpty(assetPath) || !set)
                return false;

            // NOTE: Direct dependencies only — each section asset's own references.
            return set.Sections.Where(section => section).Select(AssetDatabase.GetAssetPath)
                .Any(sectionPath => Array.IndexOf(AssetDatabase.GetDependencies(sectionPath, false), assetPath) >= 0);
        }
    }
}