using System;
using System.Threading.Tasks;
using WanderersGuild.EditorTools.Database;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Database
{
    public static class DatabaseMenu
    {
        private const string LoadPath = "Database/Load";
        private const string ImportRequestsPath = "Database/Requests/Import From Sheet (overwrites)";
        private const string CleanPath = "Database/Clean";

        private static bool _isLoading;

        // NOTE: Requests left Load — the sheet would overwrite studio edits and delete requests made in the studio.
        [MenuItem(LoadPath)]
        private static void Load() =>
            Run("Load", new SpeciesSheetImporter().ImportAsync, new ClassSheetImporter().ImportAsync);

        [MenuItem(ImportRequestsPath)]
        private static void ImportRequests()
        {
            if (!EditorUtility.DisplayDialog("Import requests from the sheet",
                    "Replace the requests with the Requests sheet?\n\n" +
                    "Requests edited in the Requests Studio are overwritten, and any that aren't in the sheet are deleted.",
                    "Import", "Cancel"))
                return;

            Run("Request import", new RequestSheetImporter().ImportAsync);
        }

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
        [MenuItem(ImportRequestsPath, true)]
        [MenuItem(CleanPath, true)]
        private static bool CanRun() => !_isLoading && !EditorApplication.isPlayingOrWillChangePlaymode;

        // NOTE: Requests are kept — delete them in the Requests Studio. Deleting changes GUIDs, so GameConfig › Adventurers ›
        // Class/Species Database need reassigning after a Clean.
        [MenuItem(CleanPath)]
        private static void Clean()
        {
            if (!EditorUtility.DisplayDialog("Clean database",
                    "Delete the imported species and classes (and their databases)?\n\n" +
                    "Requests are kept. References in GameConfig will need reassigning after the next Load.",
                    "Delete", "Cancel"))
                return;

            new SpeciesSheetImporter().DeleteGenerated();
            new ClassSheetImporter().DeleteGenerated();
            AssetDatabase.Refresh();
        }
    }
}