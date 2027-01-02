// Tools › Wanderer's Guild › Cleanup › Import Game Config: one asset per section in Data/Config/<Group> filled from
// ConfigExport/, each checked against its JSON; then the Config Set is filled and linked to the GameConfig prefab.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using WanderersGuild.EditorTools.ConfigTools;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigImportCommand
    {
        [MenuItem("Tools/Wanderer's Guild/Cleanup/Import Game Config")]
        private static void Run()
        {
            var problems = new List<string>();
            var entries = ConfigExportManifest.Read(ConfigExporter.Folder, ConfigExporter.Manifest, problems);
            var types = ResolveTypes(entries, problems);
            if (problems.Count > 0)
            {
                Report(problems, "Nothing imported");
                return;
            }

            var existing = AssetDatabase.LoadAssetAtPath<ConfigSet>(ConfigAssets.SetPath);
            var question = existing
                ? "A Config Set exists already. Fill every section asset again from ConfigExport/? Edits made since the first import are replaced."
                : $"Make {entries.Count} section assets in {ConfigAssets.Root} from ConfigExport/ and link them to the GameConfig prefab?";
            if (!EditorUtility.DisplayDialog("Import Game Config", question, "Import", "Cancel"))
                return;

            var sections = new List<ConfigSection>();
            var mismatched = 0;
            foreach (var entry in entries)
            {
                var section = ImportOne(entry, types[entry.TypeName], problems, out var differences);
                if (!section)
                    continue;

                sections.Add(section);
                if (differences is { Count: > 0 })
                {
                    mismatched++;
                    Debug.LogWarning($"[Config Import] {section.name}: {string.Join(", ", differences)} didn't come through the same — " +
                                     "check them against ConfigExport/" + entry.Field + ".json.", section);
                }
            }

            var set = ConfigSetWriter.LoadOrCreate();
            ConfigSetWriter.Add(set, sections);
            AssetDatabase.SaveAssets();

            var linked = GameConfigPrefabLink.TryLink(set, out var link);
            if (!linked)
                problems.Add(link);

            Report(problems, "Import finished with problems");
            Debug.Log($"[Config Import] {sections.Count} sections in {ConfigAssets.SetPath} ({mismatched} mismatched)" +
                      (linked ? $"; linked to {link}." : "; NOT linked to the prefab."), set);
        }

        // NOTE: By full name, among ConfigSection types — a miss means the split or the new GameConfig.cs isn't in yet.
        private static Dictionary<string, Type> ResolveTypes(List<ConfigExportEntry> entries, List<string> problems)
        {
            var known = TypeCache.GetTypesDerivedFrom<ConfigSection>().Where(type => !type.IsAbstract)
                .ToDictionary(type => type.FullName ?? type.Name);

            var types = new Dictionary<string, Type>();
            foreach (var entry in entries)
            {
                if (known.TryGetValue(entry.TypeName, out var type))
                    types[entry.TypeName] = type;
                else
                    problems.Add($"{entry.TypeName} isn't a ConfigSection — run Split Game Config and paste the new GameConfig.cs first.");
            }
            return types;
        }

        // An existing asset at the section's path is filled again (GUID kept); otherwise a new one is made.
        private static ConfigSection ImportOne(ConfigExportEntry entry, Type type, List<string> problems, out List<string> differences)
        {
            differences = null;
            var jsonPath = Path.Combine(ConfigExporter.Folder, entry.Field + ".json");
            var json = File.Exists(jsonPath) ? File.ReadAllText(jsonPath) : null;
            if (json == null)
                problems.Add($"{jsonPath} missing — {type.Name} keeps its code defaults.");

            var path = ConfigAssets.PathFor(type);
            var section = AssetDatabase.LoadMainAssetAtPath(path);
            if (section && section.GetType() != type)
            {
                problems.Add($"{path} holds a {section.GetType().Name}, not a {type.Name} — skipped.");
                return null;
            }

            var asset = section ? (ConfigSection)section : (ConfigSection)ScriptableObject.CreateInstance(type);
            if (json != null)
                ConfigJson.Fill(asset, json);

            if (section)
                EditorUtility.SetDirty(asset);
            else
                ConfigAssets.Save(asset, path);

            if (json != null)
                differences = ConfigJson.Differences(asset, json);
            return asset;
        }

        private static void Report(List<string> problems, string title)
        {
            foreach (var problem in problems)
                Debug.LogError($"[Config Import] {problem}");
            if (problems.Count > 0)
                Debug.LogError($"[Config Import] {title} — {problems.Count} problem(s).");
        }
    }
}