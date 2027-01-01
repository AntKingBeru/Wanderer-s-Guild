// Applies a reorganizer plan through the AssetDatabase (GUIDs kept, so no reference breaks), then removes emptied folders.
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ReorgApplier
    {
        private const string StopAt = "Assets/_Project";

        // Returns the errors; empty = everything moved and deleted.
        public static List<string> Apply(ReorgPlan plan)
        {
            var errors = new List<string>();

            // NOTE: Folders first, outside the batch — a folder made inside StartAssetEditing isn't reliably there for MoveAsset.
            foreach (var folder in plan.Moves.Select(move => ParentOf(move.To)).Distinct())
                EnsureFolder(folder);

            AssetDatabase.StartAssetEditing();
            try
            {
                errors.AddRange(from move in plan.Moves let error = AssetDatabase.MoveAsset(move.From, move.To)
                    where !string.IsNullOrEmpty(error) select $"{move.From}: {error}");
                errors.AddRange(from path in plan.Deletes where !AssetDatabase.DeleteAsset(path) select $"Couldn't delete {path}");
            }
            finally
            {
                AssetDatabase.StopAssetEditing(); // NOTE: Always — a batch left open freezes the AssetDatabase.
            }

            AssetDatabase.Refresh();
            RemoveEmptyFolders(plan.Moves.Select(move => ParentOf(move.From)));
            return errors;
        }

        private static void EnsureFolder(string folder)
        {
            if (AssetDatabase.IsValidFolder(folder))
                return;

            var parent = ParentOf(folder);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, Path.GetFileName(folder));
        }

        // NOTE: Deepest first, then up the parents while they hold nothing; never at or above Assets/_Project.
        private static void RemoveEmptyFolders(IEnumerable<string> folders)
        {
            foreach (var start in folders.Distinct().OrderByDescending(folder => folder.Length))
            {
                var folder = start;
                while (folder.Length > StopAt.Length && folder.StartsWith(StopAt) && AssetDatabase.IsValidFolder(folder) &&
                       AssetDatabase.FindAssets(string.Empty, new[] { folder }).Length == 0)
                {
                    AssetDatabase.DeleteAsset(folder);
                    folder = ParentOf(folder);
                }
            }
        }

        private static string ParentOf(string path) => Path.GetDirectoryName(path)?.Replace('\\', '/') ?? string.Empty;
    }
}