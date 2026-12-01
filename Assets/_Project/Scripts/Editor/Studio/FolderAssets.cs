// Lists the assets of one type that sit directly in a data folder (file name = ID) — the way the importer and studios see them.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public static class FolderAssets
    {
        public static List<T> Load<T>(string folder) where T : Object
        {
            List<T> assets = new();
            if (!AssetDatabase.IsValidFolder(folder))
                return assets;

            assets.AddRange(from guid in AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { folder })
                select AssetDatabase.GUIDToAssetPath(guid) into path where Path.GetDirectoryName(path)?.Replace('\\', '/') == folder
                select AssetDatabase.LoadAssetAtPath<T>(path) into asset where asset select asset);
            return assets;
        }
    }
}