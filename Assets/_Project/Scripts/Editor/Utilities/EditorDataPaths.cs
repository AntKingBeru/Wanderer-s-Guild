// Where the studios keep their data: item folders and database assets under Assets/_Project/Data.
namespace WanderersGuild.EditorTools.Utilities
{
    // NOTE: Editor-only paths (GameConfig has no instance in Edit Mode). The folder names are the ones the old sheet importer
    // wrote, so existing assets open in the studios as they are.
    public static class EditorDataPaths
    {
        public const string DataRoot = "Assets/_Project/Data";
        public const string DatabasesFolder = DataRoot + "/Databases";

        // Folder for one kind of item asset, e.g. ItemFolder("Requests") → Assets/_Project/Data/Requests.
        public static string ItemFolder(string kind) => $"{DataRoot}/{kind}";

        // A database asset's path, e.g. DatabasePath("RequestDatabase") → Assets/_Project/Data/Databases/RequestDatabase.asset.
        public static string DatabasePath(string databaseName) => $"{DatabasesFolder}/{databaseName}.asset";
    }
}