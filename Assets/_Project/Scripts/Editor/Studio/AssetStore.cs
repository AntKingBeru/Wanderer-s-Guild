// Reads and writes one data folder's assets (file name = ID) and keeps its database asset in step: list, check IDs, save
// (create or update in place), update several, delete several. Used by the Class and Species studios.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using WanderersGuild.EditorTools.Database;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Repository — windows never touch AssetDatabase themselves. The database is rebuilt from the folder after every
    // change, so it always lists exactly the assets that exist.
    public sealed class AssetStore<TAsset> where TAsset : ScriptableObject
    {
        private readonly string _folder;
        private readonly Action<TAsset[]> _writeDatabase;
        private readonly Comparison<TAsset> _order;
        private readonly List<TAsset> _assets = new();
        private readonly HashSet<string> _ids = new(StringComparer.OrdinalIgnoreCase);

        public AssetStore(string folder, Action<TAsset[]> writeDatabase, Comparison<TAsset> order)
        {
            _folder = folder;
            _writeDatabase = writeDatabase;
            _order = order;
        }

        // Sorted by the studio's order.
        public IReadOnlyList<TAsset> Assets => _assets;

        // NOTE: Case-insensitive — "Class_A" and "class_a" are the same file on Windows and macOS.
        public bool Exists(string id) => !string.IsNullOrEmpty(id) && _ids.Contains(id);

        public TAsset Find(string id)
        {
            return _assets.FirstOrDefault(asset => asset && string.Equals(asset.name, id, StringComparison.OrdinalIgnoreCase));
        }

        public void Reload()
        {
            _assets.Clear();
            _ids.Clear();
            foreach (var asset in FolderAssets.Load<TAsset>(_folder))
            {
                _assets.Add(asset);
                _ids.Add(asset.name);
            }
            _assets.Sort(_order);
        }

        // Creates or updates {folder}/{id}.asset in place (an existing asset keeps its GUID), then rebuilds the database.
        public TAsset Save(string id, Action<TAsset> apply)
        {
            ImportAssets.EnsureFolder(_folder);
            var asset = ImportAssets.LoadOrCreate<TAsset>($"{_folder}/{id}.asset");
            apply(asset);
            Commit(asset);

            Reload();
            WriteDatabase();
            return asset;
        }

        // Edits several saved assets at once (e.g. removing a deleted class from others' upgrades).
        public void Update(IEnumerable<TAsset> assets, Action<TAsset> apply)
        {
            foreach (var asset in assets)
            {
                if (!asset)
                    continue;
                apply(asset);
                Commit(asset);
            }

            Reload();
            WriteDatabase();
        }

        // Deletes these assets in one go, then rebuilds the database once. Returns the IDs deleted.
        public List<string> DeleteMany(IEnumerable<TAsset> assets)
        {
            var deleted = AssetDeletion.Delete(assets);
            if (deleted.Count > 0)
            {
                Reload();
                WriteDatabase();
            }
            return deleted;
        }

        // A database writer for the constructor. NOTE: LoadOrCreate keeps the database's GUID, so GameConfig stays assigned.
        public static Action<TAsset[]> DatabaseWriter<TDatabase>(string path, Action<TDatabase, TAsset[]> set)
            where TDatabase : ScriptableObject =>
            assets =>
            {
                ImportAssets.EnsureFolder(DatabaseImportConfig.DatabasesFolder);
                var database = ImportAssets.LoadOrCreate<TDatabase>(path);
                set(database, assets);
                EditorUtility.SetDirty(database);
                AssetDatabase.SaveAssetIfDirty(database);
            };

        private void WriteDatabase() => _writeDatabase(_assets.ToArray());

        private static void Commit(TAsset asset)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }
    }
}