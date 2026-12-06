// One-time migration for the class rework: turns each class's old "advances to" list into the upgraded class's "upgrades
// from", then empties the old lists.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Migrations
{
    // NOTE: Runs by itself once (recorded in MigrationLog), like QuestCategoryMigration. A class claimed by two others keeps the
    // first link; the conflict is logged.
    [InitializeOnLoad]
    public static class ClassUpgradesMigration
    {
        private const string Id = "class-upgrades-from-v1";

        static ClassUpgradesMigration() => EditorApplication.delayCall += RunWhenReady;

        private static void RunWhenReady()
        {
            if (Application.isBatchMode || MigrationLog.HasRun(Id))
                return;

            if (EditorApplication.isCompiling || EditorApplication.isUpdating || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.delayCall += RunWhenReady;
                return;
            }

            Run();
        }

        private static void Run()
        {
            var classes = AssetDatabase.FindAssets("t:ClassData")
                .Select(guid => AssetDatabase.LoadAssetAtPath<ClassData>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(data => data != null).ToList();
            var byId = classes.Where(data => !string.IsNullOrEmpty(data.Id))
                .GroupBy(data => data.Id).ToDictionary(group => group.Key, group => group.First());

            var linked = 0;
            List<string> conflicts = new();
            foreach (var from in classes)
            {
                foreach (var targetId in from.LegacyAdvancesToIds)
                {
                    if (string.IsNullOrEmpty(targetId) || !byId.TryGetValue(targetId, out var target) || target == from)
                        continue;

                    if (target.IsBaseClass)
                    {
                        target.SetUpgradesFrom(from.Id);
                        EditorUtility.SetDirty(target);
                        linked++;
                    }
                    else if (target.UpgradesFromId != from.Id)
                    {
                        conflicts.Add($"{target.Id} keeps '{target.UpgradesFromId}' (also listed by '{from.Id}')");
                    }
                }
            }

            foreach (var data in classes.Where(data => data.LegacyAdvancesToIds.Count > 0))
            {
                data.ClearLegacyAdvancesTo();
                EditorUtility.SetDirty(data);
            }

            AssetDatabase.SaveAssets();
            MigrationLog.Record(Id);

            var summary = $"{linked} upgrade link(s) set." + (conflicts.Count > 0 ? $" {conflicts.Count} conflict(s) — see the Console." : string.Empty);
            Debug.Log($"[Migration] Class upgrades: {summary}" + (conflicts.Count > 0 ? "\n" + string.Join("\n", conflicts) : string.Empty));
            EditorUtility.DisplayDialog("Class upgrades migrated",
                $"{summary}\n\nCommit the class assets with ProjectSettings/WanderersGuildMigrations.txt. Growth needs re-entering " +
                "(3 points per class) and species need an affinity.", "OK");
        }
    }
}