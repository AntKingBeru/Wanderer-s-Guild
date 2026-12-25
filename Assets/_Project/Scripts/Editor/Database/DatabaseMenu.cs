// Editor menu for the remaining data sheet: Database › Load imports Facilities; Database › Clean deletes them. Requests, classes,
// species and equipment are authored only in the Data Studio.
using System;
using System.Threading.Tasks;
using Editor;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Database
{
    public static class DatabaseMenu
    {
        private const string LoadPath = "Database/Load";
        private const string CleanPath = "Database/Clean";

        private static bool _isLoading;

        [MenuItem(LoadPath)]
        private static void Load() => Run("Load", new FacilitySheetImporter().ImportAsync);

        // NOTE: Imports run one after another; the refresh and the text check run once at the end.
        private static async void Run(string label, params Func<Task<bool>>[] imports)
        {
            if (_isLoading)
                return;
            _isLoading = true;

            try
            {
                var succeeded = true;
                foreach (var import in imports)
                    succeeded &= await import();

                Debug.Log(succeeded ? $"[Database] {label} finished." : $"[Database] {label} finished with errors (see above).");
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
            finally
            {
                _isLoading = false;
                AssetDatabase.Refresh();
                TextLengthValidator.Validate();
            }
        }

        [MenuItem(LoadPath, true)]
        [MenuItem(CleanPath, true)]
        private static bool CanRun() => !_isLoading && !EditorApplication.isPlayingOrWillChangePlaymode;

        // NOTE: Only the imported facilities go — everything else is deleted in its studio. Deleting changes GUIDs, so GameConfig ›
        // Facilities › Database and hand-assigned prefabs/icons/effects must be redone after a Clean.
        [MenuItem(CleanPath)]
        private static void Clean()
        {
            if (!EditorUtility.DisplayDialog("Clean database",
                    "Delete the imported facilities (and their database)?\n\nRequests, classes, species and equipment are kept. " +
                    "References in GameConfig — and prefabs/icons/effects assigned on the assets — will need redoing.",
                    "Delete", "Cancel"))
                return;

            new FacilitySheetImporter().DeleteGenerated();
            AssetDatabase.Refresh();
        }
    }
}