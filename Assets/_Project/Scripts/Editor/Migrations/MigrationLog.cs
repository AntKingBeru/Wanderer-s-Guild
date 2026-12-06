// The project's record of one-time data migrations (ProjectSettings/WanderersGuildMigrations.txt, one id per line, kept in
// version control), so each runs once per project rather than once per machine.
using System;
using System.IO;
using System.Linq;

namespace WanderersGuild.EditorTools.Migrations
{
    public static class MigrationLog
    {
        // NOTE: Relative to the project folder (the editor's working directory).
        private const string FilePath = "ProjectSettings/WanderersGuildMigrations.txt";

        public static bool HasRun(string id) =>
            File.Exists(FilePath) && File.ReadAllLines(FilePath).Any(line => line.Trim() == id);

        public static void Record(string id) => File.AppendAllText(FilePath, id + Environment.NewLine);
    }
}