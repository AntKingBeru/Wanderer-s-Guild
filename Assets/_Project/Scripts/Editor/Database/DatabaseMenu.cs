// Editor menu for the remaining data sheets: Database › Load imports Facilities and Equipment; Database › Clean deletes them.
// Requests, classes and species are authored only in their studios.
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

        // NOTE: Equipment checks class ids against the class assets (authored in the Class Studio).
        [MenuItem(LoadPath)]
        private static void Load() =>
            Run("Load", new FacilitySheetImporter().ImportAsync, new EquipmentSheetImporter().ImportAsync);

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

        // NOTE: Requests, classes and species are kept — delete them in their studios. Deleting changes GUIDs, so GameConfig ›
        // Facilities / Equipment › Database and hand-assigned prefabs/icons/effects must be redone after a Clean.
        [MenuItem(CleanPath)]
        private static void Clean()
        {
            if (!EditorUtility.DisplayDialog("Clean database",
                    "Delete the imported facilities and equipment (and their databases)?\n\n" +
                    "Requests, classes and species are kept. References in GameConfig — and prefabs/icons/effects assigned on " +
                    "the assets — will need redoing.",
                    "Delete", "Cancel"))
                return;

            new FacilitySheetImporter().DeleteGenerated();
            new EquipmentSheetImporter().DeleteGenerated();
            AssetDatabase.Refresh();
        }
    }
}