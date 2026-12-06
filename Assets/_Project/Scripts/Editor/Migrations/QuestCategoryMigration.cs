// One-time migration for the reworked quest categories: remaps every QuestCategory value saved in the project's assets from the
// old order (Subjugation → Combat, Delivery → Escort) and removes the duplicates that merging leaves in category lists.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Migrations
{
    // NOTE: Runs by itself on the first editor load after the new enum compiles (before a studio can save a category with the
    // new numbers), then records itself in MigrationLog. Never run twice — values already in the new order would be remapped
    // again; that's why it has no menu item.
    [InitializeOnLoad]
    public static class QuestCategoryMigration
    {
        private const string Id = "quest-categories-v2";
        private static readonly string[] SearchFolders = { "Assets/_Project" };

        // Old value (index) → new category. Old order: Combat, Gathering, Escort, Delivery, Subjugation, Exploration,
        // Investigation, Dungeon.
        private static readonly QuestCategory[] OldToNew =
        {
            QuestCategory.Combat, QuestCategory.Gathering, QuestCategory.Escort, QuestCategory.Escort,
            QuestCategory.Combat, QuestCategory.Exploration, QuestCategory.Investigation, QuestCategory.Dungeon
        };

        static QuestCategoryMigration() => EditorApplication.delayCall += RunWhenReady;

        // NOTE: Waits out imports, compiles and Play Mode (re-queued for the next editor tick). Batch mode (CI) never runs it.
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
            var names = Enum.GetNames(typeof(QuestCategory));
            var values = 0;
            List<string> changedPaths = new();

            foreach (var path in AssetPaths())
            {
                var changedHere = false;
                foreach (var target in AssetDatabase.LoadAllAssetsAtPath(path))
                {
                    if (target == null)
                        continue; // A missing script.

                    var changed = Migrate(target, names, path);
                    if (changed == 0)
                        continue;

                    values += changed;
                    changedHere = true;
                    EditorUtility.SetDirty(target);
                }

                if (changedHere)
                    changedPaths.Add(path);
            }

            AssetDatabase.SaveAssets();
            MigrationLog.Record(Id);

            var summary = $"{values} value(s) in {changedPaths.Count} asset(s).";
            Debug.Log($"[Migration] Quest categories migrated: {summary}\n{string.Join("\n", changedPaths)}");
            EditorUtility.DisplayDialog("Quest categories migrated",
                $"{summary}\n\nCommit these assets together with ProjectSettings/WanderersGuildMigrations.txt.\n\n" +
                "Diplomacy is new: give it a category icon and a potion icon.", "OK");
        }

        private static IEnumerable<string> AssetPaths() =>
            AssetDatabase.FindAssets("t:ScriptableObject", SearchFolders)
                .Concat(AssetDatabase.FindAssets("t:Prefab", SearchFolders))
                .Select(AssetDatabase.GUIDToAssetPath)
                .Distinct();

        // Remaps one object's QuestCategory values; returns how many changed (remapped + duplicates removed).
        private static int Migrate(Object target, string[] names, string path)
        {
            using SerializedObject serialized = new(target);
            var inherits = PrefabUtility.IsPartOfPrefabInstance(target);
            List<string> lists = new();
            var changed = 0;

            var property = serialized.GetIterator();
            while (property.Next(true))
            {
                if (property.propertyType != SerializedPropertyType.Enum || !property.enumNames.SequenceEqual(names))
                    continue;

                // NOTE: A value inherited from a nested or base prefab is migrated in that prefab's own asset; remapping it
                // here too would remap it twice.
                if (inherits && !property.prefabOverride)
                    continue;

                var old = property.intValue;
                if (old < 0 || old >= OldToNew.Length)
                {
                    Debug.LogWarning($"[Migration] {path} › {property.propertyPath} holds {old}, not an old category; left as is.", target);
                    continue;
                }

                var mapped = (int)OldToNew[old];
                if (mapped != old)
                {
                    property.intValue = mapped;
                    changed++;
                }

                var list = ListPathOf(property.propertyPath);
                if (list != null && !lists.Contains(list))
                    lists.Add(list);
            }

            foreach (var list in lists)
                changed += RemoveDuplicates(serialized.FindProperty(list));

            if (changed > 0)
                serialized.ApplyModifiedPropertiesWithoutUndo();
            return changed;
        }

        // "categoryAffinities.Array.data[1]" → "categoryAffinities"; null when the value isn't itself a list element.
        private static string ListPathOf(string propertyPath)
        {
            const string marker = ".Array.data[";
            var index = propertyPath.LastIndexOf(marker, StringComparison.Ordinal);
            return index > 0 && propertyPath.EndsWith("]", StringComparison.Ordinal) ? propertyPath[..index] : null;
        }

        // Keeps the first of each value (merging Subjugation into Combat can list Combat twice).
        private static int RemoveDuplicates(SerializedProperty list)
        {
            if (list is not { isArray: true })
                return 0;

            HashSet<int> seen = new();
            var removed = 0;
            for (var i = 0; i < list.arraySize;)
            {
                if (seen.Add(list.GetArrayElementAtIndex(i).intValue))
                {
                    i++;
                    continue;
                }
                list.DeleteArrayElementAtIndex(i);
                removed++;
            }
            return removed;
        }
    }
}