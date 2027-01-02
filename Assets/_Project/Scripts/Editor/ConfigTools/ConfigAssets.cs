// Where game config assets live and how new ones are saved: Data/Config/<Group>/<Type>.asset, the group being the section
// script's folder under Scripts/Core/Config/ (BuildSettings.cs in Config/Build → Data/Config/Build).
using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public static class ConfigAssets
    {
        public const string Root = "Assets/_Project/Data/Config";
        public const string SetPath = Root + "/ConfigSet.asset";
        private const string ScriptsMarker = "/Core/Config/";
        private const string OtherGroup = "Other";

        public static string PathFor(Type type)
        {
            var group = GroupOf(type);
            return group.Length == 0 ? $"{Root}/{type.Name}.asset" : $"{Root}/{group}/{type.Name}.asset";
        }

        // NOTE: "" = the Config root. A script outside Core/Config goes to "Other". The file must be named after its class
        // (Unity needs that for ScriptableObjects anyway).
        public static string GroupOf(Type type)
        {
            var probe = ScriptableObject.CreateInstance(type);
            try
            {
                var script = MonoScript.FromScriptableObject(probe);
                var path = script ? AssetDatabase.GetAssetPath(script) : string.Empty;
                var at = path.IndexOf(ScriptsMarker, StringComparison.Ordinal);
                if (at < 0)
                    return OtherGroup;

                var folder = Path.GetDirectoryName(path.Substring(at + ScriptsMarker.Length));
                return string.IsNullOrEmpty(folder) ? string.Empty : folder.Replace('\\', '/');
            }
            finally
            {
                Object.DestroyImmediate(probe);
            }
        }

        // The asset of this type at its path, or a new code-defaults one saved there. NOTE: Never overwrites — CreateAsset on a
        // taken path would delete what's there.
        public static ConfigSection LoadOrCreate(Type type)
        {
            var path = PathFor(type);
            if (AssetDatabase.LoadAssetAtPath(path, type) is ConfigSection existing)
                return existing;
            if (AssetDatabase.LoadMainAssetAtPath(path))
                path = AssetDatabase.GenerateUniqueAssetPath(path); // another type sits there
            return Save((ConfigSection)ScriptableObject.CreateInstance(type), path);
        }

        // Saves a new asset at the path, making its folders first.
        public static T Save<T>(T asset, string path) where T : ScriptableObject
        {
            EnsureFolder(Path.GetDirectoryName(path)?.Replace('\\', '/'));
            AssetDatabase.CreateAsset(asset, path);
            return asset;
        }

        public static void EnsureFolder(string folder)
        {
            if (string.IsNullOrEmpty(folder) || AssetDatabase.IsValidFolder(folder))
                return;

            var parent = Path.GetDirectoryName(folder)?.Replace('\\', '/');
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }
    }
}