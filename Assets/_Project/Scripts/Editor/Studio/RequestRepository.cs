using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using WanderersGuild.EditorTools.Database;
using UnityEditor;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Repository — the window never touches AssetDatabase itself. The database is rebuilt from the folder after every
    // change (like the importer), so it always lists exactly the request assets that exist.
    public sealed class RequestRepository
    {
        private readonly List<RequestData> _requests = new();
        private readonly HashSet<string> _ids = new(StringComparer.OrdinalIgnoreCase);

        // Sorted by rank, then name.
        public IReadOnlyList<RequestData> Requests => _requests;

        // NOTE: Case-insensitive — "Req_A" and "req_a" are the same file on Windows and macOS.
        public bool Exists(string id) => !string.IsNullOrEmpty(id) && _ids.Contains(id);

        // Re-reads the folder (direct children only, like the importer).
        public void Reload()
        {
            _requests.Clear();
            _ids.Clear();

            var folder = RequestStudioConfig.RequestsFolder;
            if (!AssetDatabase.IsValidFolder(folder))
                return;

            foreach (var guid in AssetDatabase.FindAssets($"t:{nameof(RequestData)}", new[] { folder }))
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetDirectoryName(path)?.Replace('\\', '/') != folder)
                    continue;

                var data = AssetDatabase.LoadAssetAtPath<RequestData>(path);
                if (data == null)
                    continue;

                _requests.Add(data);
                _ids.Add(Path.GetFileNameWithoutExtension(path));
            }

            _requests.Sort(Compare);
        }

        // Creates or updates {folder}/{id}.asset in place (an existing asset keeps its GUID), then rebuilds the database.
        public RequestData Save(in RequestImportRow row)
        {
            var folder = RequestStudioConfig.RequestsFolder;
            ImportAssets.EnsureFolder(folder);

            var asset = ImportAssets.LoadOrCreate<RequestData>($"{folder}/{row.Id}.asset");
            asset.ApplyImport(row);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);

            Reload();
            SyncDatabase();
            return asset;
        }

        public RequestData Find(string id) =>
            _requests.FirstOrDefault(data => data && string.Equals(data.name, id, StringComparison.OrdinalIgnoreCase));

        // Deletes these requests in one go, then rebuilds RequestDatabase once. Returns the IDs deleted.
        public List<string> DeleteMany(IEnumerable<RequestData> requests)
        {
            var deleted = AssetDeletion.Delete(requests);
            if (deleted.Count > 0)
            {
                Reload();
                SyncDatabase();
            }
            return deleted;
        }

        // NOTE: LoadOrCreate keeps the database's GUID, so GameConfig › Requests › Database stays assigned.
        private void SyncDatabase()
        {
            ImportAssets.EnsureFolder(DatabaseImportConfig.DatabasesFolder);
            var database = ImportAssets.LoadOrCreate<RequestDatabase>(RequestStudioConfig.DatabasePath);
            database.SetRequests(_requests.ToArray());
            EditorUtility.SetDirty(database);
            AssetDatabase.SaveAssetIfDirty(database);
        }

        private static int Compare(RequestData a, RequestData b)
        {
            var byRank = a.RecommendedRank.CompareTo(b.RecommendedRank);
            if (byRank != 0)
                return byRank;

            var byName = string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
            return byName != 0 ? byName : string.CompareOrdinal(a.name, b.name);
        }
    }
}