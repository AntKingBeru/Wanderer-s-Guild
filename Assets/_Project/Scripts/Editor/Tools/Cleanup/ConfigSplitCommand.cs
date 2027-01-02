// Tools › Wanderer's Guild › Cleanup › Split Game Config: every GameConfig section becomes its own ConfigSection script in
// Core/Config/<Group>/, plain types move beside them, structs join their Structs file, and GameConfig.cs keeps only its class.
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigSplitCommand
    {
        [MenuItem("Tools/Wanderer's Guild/Cleanup/Split Game Config")]
        private static void Run()
        {
            var problems = new List<string>();
            var entries = ConfigExportManifest.Read(ConfigExporter.Folder, ConfigExporter.Manifest, problems);
            var source = problems.Count == 0 && File.Exists(ConfigSplitRules.GameConfigPath)
                ? ConfigSourceReader.Read(File.ReadAllText(ConfigSplitRules.GameConfigPath), problems)
                : null;
            if (source == null)
            {
                if (problems.Count == 0)
                    problems.Add($"{ConfigSplitRules.GameConfigPath} not found.");
                Report(problems);
                return;
            }

            var plan = ConfigSplitPlanner.Build(source, new HashSet<string>(entries.Select(entry => entry.ShortName)), ReadExisting);
            foreach (var note in plan.Notes)
                Debug.Log($"[Config Split] {note}");
            if (!plan.CanApply)
            {
                Report(plan.Problems);
                return;
            }

            if (!EditorUtility.DisplayDialog("Split Game Config",
                    $"Write {plan.Files.Count} files ({plan.Sections} section scripts) and cut GameConfig.cs down to its class? " +
                    "Commit first, so this is one clean diff.", "Split", "Cancel"))
                return;

            // NOTE: Plain file writes (UTF-8, the source's newlines); GameConfig.cs and Structs files keep their .meta and GUID.
            foreach (var file in plan.Files)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(file.Key) ?? ".");
                File.WriteAllText(file.Key, file.Value);
            }

            AssetDatabase.Refresh();
            Debug.Log($"[Config Split] Done — {plan.Sections} sections split. Next: paste the new GameConfig.cs (step 3).");
        }

        private static string ReadExisting(string path) => File.Exists(path) ? File.ReadAllText(path) : null;

        private static void Report(List<string> problems)
        {
            foreach (var problem in problems)
                Debug.LogError($"[Config Split] {problem}");
            Debug.LogError($"[Config Split] Nothing written — {problems.Count} problem(s).");
        }
    }
}