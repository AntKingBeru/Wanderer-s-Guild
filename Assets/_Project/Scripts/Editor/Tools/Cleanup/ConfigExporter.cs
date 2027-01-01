// Tools › Wanderer's Guild › Cleanup › Export Game Config: writes every GameConfig section of the prefab to JSON in
// ConfigExport/ (next to Assets), so later we can fill the new config assets with today's values.
using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using WanderersGuild.EditorTools.Studio;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigExporter
    {
        public const string Folder = "ConfigExport"; // NOTE: Project root, outside Assets — never imported.
        public const string Manifest = "sections.txt"; // "fieldName|Full.Type.Name" per line, read by C2's importer.

        [MenuItem("Tools/Wanderer's Guild/Cleanup/Export Game Config")]
        private static void Run()
        {
            var config = GameConfigPrefab.Find();
            if (!config)
            {
                Debug.LogError("[Config Export] No GameConfig prefab found.");
                return;
            }

            Directory.CreateDirectory(Folder);
            var manifest = new StringBuilder();
            int written = 0, mismatched = 0;

            foreach (var field in ConfigSectionFields.Of(typeof(GameConfig)))
            {
                var section = field.GetValue(config);
                if (section == null)
                {
                    Debug.LogWarning($"[Config Export] {field.Name} is null — skipped.");
                    continue;
                }

                var json = EditorJsonUtility.ToJson(section, true);
                File.WriteAllText(Path.Combine(Folder, field.Name + ".json"), json);
                manifest.AppendLine($"{field.Name}|{field.FieldType.FullName}");
                written++;

                if (!RoundTrips(field.FieldType, json))
                {
                    mismatched++;
                    Debug.LogWarning($"[Config Export] {field.Name} didn't read back the same — check it by hand after C2.");
                }
            }

            File.WriteAllText(Path.Combine(Folder, Manifest), manifest.ToString());
            Debug.Log($"[Config Export] {written} sections written to {Path.GetFullPath(Folder)} ({mismatched} mismatched).");
            EditorUtility.RevealInFinder(Path.GetFullPath(Folder));
        }

        // NOTE: Reads the JSON back into a fresh section and writes it again; a difference means a value wouldn't survive C2.
        private static bool RoundTrips(Type type, string json)
        {
            try
            {
                var copy = Activator.CreateInstance(type);
                EditorJsonUtility.FromJsonOverwrite(json, copy);
                return EditorJsonUtility.ToJson(copy, true) == json;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Config Export] {type.Name}: {exception.Message}");
                return false;
            }
        }
    }
}