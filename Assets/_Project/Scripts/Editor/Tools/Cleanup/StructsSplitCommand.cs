// Tools › Wanderer's Guild › Cleanup › Split Structs by Region: Core/Structs.cs → Core/Structs/Structs.<Region>.cs.
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class StructsSplitCommand
    {
        private const string Source = "Assets/_Project/Scripts/Core/Structs.cs";
        private const string Folder = "Assets/_Project/Scripts/Core/Structs";

        [MenuItem("Tools/Wanderer's Guild/Cleanup/Split Structs by Region")]
        private static void Run()
        {
            if (!File.Exists(Source))
            {
                Debug.LogWarning($"[Split] {Source} not found — already split?");
                return;
            }

            var parts = RegionSplitter.Split(File.ReadAllText(Source), "Structs", out var error);
            if (parts == null)
            {
                Debug.LogError($"[Split] Nothing written: {error}");
                return;
            }

            // NOTE: Every target is checked before anything is written, so a clash leaves the project untouched.
            foreach (var part in parts.Where(part => File.Exists($"{Folder}/{part.FileName}")))
            {
                Debug.LogError($"[Split] Nothing written: {Folder}/{part.FileName} already exists.");
                return;
            }

            if (!EditorUtility.DisplayDialog("Split Structs", $"Write {parts.Count} files to {Folder} and delete Structs.cs?",
                    "Split", "Cancel"))
                return;

            Directory.CreateDirectory(Folder);
            foreach (var part in parts)
                File.WriteAllText($"{Folder}/{part.FileName}", part.Content);

            AssetDatabase.DeleteAsset(Source);
            AssetDatabase.Refresh();
            Debug.Log($"[Split] Structs.cs → {parts.Count} files in {Folder}.");
        }
    }
}