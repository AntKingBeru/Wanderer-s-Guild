// Loads every asset an exported JSON refers to (by GUID) before it's read, so EditorJsonUtility never has to load an
// asset in the middle of reading another one (Unity's "Unexpected recursive transfer" error).
using System.Text.RegularExpressions;
using UnityEditor;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class JsonAssetPreloader
    {
        // NOTE: EditorJsonUtility writes references as {"fileID": …, "guid": "<32 hex>", "type": …}.
        private static readonly Regex Guid = new("\"guid\"\\s*:\\s*\"(?<guid>[0-9a-fA-F]{32})\"");

        /// <returns>How many referenced asset files were loaded (missing GUIDs are skipped; the compare reports them).</returns>
        public static int Preload(string json)
        {
            var loaded = 0;
            foreach (Match match in Guid.Matches(json))
            {
                var path = AssetDatabase.GUIDToAssetPath(match.Groups["guid"].Value);
                if (string.IsNullOrEmpty(path))
                    continue;

                // NOTE: All of the file's objects — a reference can point at a sub-asset (a sprite in a texture, a mixer group).
                AssetDatabase.LoadAllAssetsAtPath(path);
                loaded++;
            }
            return loaded;
        }
    }
}