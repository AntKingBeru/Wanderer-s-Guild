// Reads ConfigExport/sections.txt ("fieldName|Full.Type.Name" per line), written by C1's Export Game Config tool.
using System.IO;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ConfigExportEntry
    {
        public ConfigExportEntry(string field, string typeName)
        {
            Field = field;
            TypeName = typeName;
        }

        // GameConfig's old field name — also the JSON file's name (scenes → ConfigExport/scenes.json).
        public string Field { get; }

        // Full name, e.g. "WanderersGuild.SceneSettings".
        public string TypeName { get; }

        public string ShortName => TypeName[(TypeName.LastIndexOf('.') + 1)..];
    }

    public static class ConfigExportManifest
    {
        /// <returns>The entries in file order; empty (with a problem added) when the file is missing or broken.</returns>
        public static List<ConfigExportEntry> Read(string folder, string fileName, List<string> problems)
        {
            var entries = new List<ConfigExportEntry>();
            var path = Path.Combine(folder, fileName);
            if (!File.Exists(path))
            {
                problems.Add($"{path} not found — it comes from C1's Export Game Config (committed in ConfigExport/).");
                return entries;
            }

            var lines = File.ReadAllLines(path);
            for (var i = 0; i < lines.Length; i++)
            {
                var line = lines[i].Trim();
                if (line.Length == 0)
                    continue;

                var parts = line.Split('|');
                if (parts.Length != 2 || parts[0].Length == 0 || parts[1].Length == 0)
                {
                    problems.Add($"{fileName} line {i + 1} isn't 'field|Type': {line}");
                    continue;
                }
                entries.Add(new ConfigExportEntry(parts[0].Trim(), parts[1].Trim()));
            }

            if (entries.Count == 0 && problems.Count == 0)
                problems.Add($"{path} lists no sections.");
            return entries;
        }
    }
}