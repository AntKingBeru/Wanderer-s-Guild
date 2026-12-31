// Editor-only data paths (item folders and database assets) for the studios, and the default party size by rank.
using UnityEngine;

namespace WanderersGuild.EditorTools.Database
{
    // NOTE: GameConfig is a scene singleton that doesn't exist in Edit Mode, so the studios' paths live in this one
    // editor-only file instead.
    public static class DatabaseImportConfig
    {
        public const string DataRoot = "Assets/_Project/Data";
        public const string DatabasesFolder = DataRoot + "/Databases";

        // Folder for one sheet's item assets, e.g. Assets/_Project/Data/Requests.
        public static string ItemFolder(string sheetName) => $"{DataRoot}/{sheetName}";

        // Path of a sheet's database asset, e.g. Assets/_Project/Data/Databases/RequestDatabase.asset.
        public static string DatabasePath(string databaseName) => $"{DatabasesFolder}/{databaseName}.asset";

        // NOTE: The Requests Studio's starting party size. Index = GuildRank: F, E, D, C, B, A, S, National.
        private static readonly int[] PartySizeByRank = { 2, 2, 3, 3, 4, 4, 5, 5 };

        public static int DefaultPartySize(GuildRank rank) =>
            PartySizeByRank[Mathf.Clamp((int)rank, 0, PartySizeByRank.Length - 1)];
    }
}