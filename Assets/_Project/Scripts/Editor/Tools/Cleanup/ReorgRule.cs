// One rule of the project reorganizer: a source folder (ending in '/') or file, and the folder it moves into.
namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ReorgRule
    {
        public ReorgRule(string source, string destinationFolder)
        {
            Source = source;
            DestinationFolder = destinationFolder.EndsWith("/") ? destinationFolder : destinationFolder + "/";
        }

        // "Assets/_Project/Scripts/Quests/" (a folder: everything under it) or ".../Quests/InjuryManager.cs" (one asset).
        public string Source { get; }

        // Always ends in '/'. A folder rule keeps the path below its source; a file rule drops the file straight in.
        public string DestinationFolder { get; }

        public bool IsFolder => Source.EndsWith("/");
    }
}