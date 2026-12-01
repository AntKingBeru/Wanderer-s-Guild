// Editor menu for the data sheets: Database › Load imports Facilities and Equipment; requests, classes and species are authored
// in their studios (one-time, overwriting imports from their sheets). Database › Clean deletes Facilities and Equipment data.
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
        private const string ImportRoot = "Database/Import From Sheet (overwrites)/";
        private const string ImportRequestsPath = ImportRoot + "Requests";
        private const string ImportClassesPath = ImportRoot + "Classes";
        private const string ImportSpeciesPath = ImportRoot + "Species";
        private const string CleanPath = "Database/Clean";

        private static bool _isLoading;

        // NOTE: Requests, Classes and Species left Load — their sheets would overwrite studio edits and delete what the studios
        // made. Equipment checks class ids against the class assets, so it still runs after any class import.
        [MenuItem(LoadPath)]
        private static void Load() =>
            Run("Load", new FacilitySheetImporter().ImportAsync, new EquipmentSheetImporter().ImportAsync);

        [MenuItem(ImportRequestsPath)]
        private static void ImportRequests() => ImportOnce("requests", "Requests Studio", new RequestSheetImporter().ImportAsync);

        [MenuItem(ImportClassesPath)]
        private static void ImportClasses() => ImportOnce("classes", "Class Studio", new ClassSheetImporter().ImportAsync);

        [MenuItem(ImportSpeciesPath)]
        private static void ImportSpecies() => ImportOnce("species", "Species Studio", new SpeciesSheetImporter().ImportAsync);

        private static void ImportOnce(string what, string studio, Func<Task<bool>> import)
        {
            if (!EditorUtility.DisplayDialog($"Import {what} from the sheet",
                    $"Replace the {what} with the sheet?\n\n" +
                    $"Anything edited in the {studio} is overwritten, and any {what} that aren't in the sheet are deleted.",
                    "Import", "Cancel"))
                return;

            Run($"Import ({what})", import);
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
        [MenuItem(ImportClassesPath, true)]
        [MenuItem(ImportSpeciesPath, true)]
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