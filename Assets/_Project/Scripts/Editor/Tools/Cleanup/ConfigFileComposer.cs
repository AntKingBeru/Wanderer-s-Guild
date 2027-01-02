// Writes the text of each file the config split makes: a section (now a ConfigSection asset class), a plain type moved as
// it is, a struct added to its Structs file, and GameConfig.cs cut down to its class.
using System;
using System.Linq;
using System.Text;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigFileComposer
    {
        // NOTE: "[SerializeField] private XSettings x = new();" → no initializer: a ScriptableObject must not be made with
        // 'new' (Unity warns), and GameConfig.cs is replaced by the new version right after the split anyway.
        private static readonly Regex SectionField = new(@"^(?<keep>\s*\[SerializeField\]\s*private\s+(?<type>\w+)\s+\w+)\s*=\s*new\(\);");

        /// <returns>Null (with a problem added) when the declaration already has a base type.</returns>
        public static string Section(ConfigSource source, ConfigSourceBlock block, List<string> problems)
        {
            var lines = new List<string>();
            var declared = false;
            var declaration = new Regex($@"^\s*(?:(?:public|internal|sealed|abstract|partial)\s+)*class\s+{Regex.Escape(block.Name)}\b");

            foreach (var line in block.Lines)
            {
                switch (declared)
                {
                    case false when line.Trim() == "[Serializable]":
                        continue; // NOTE: Only on the attribute lines before the declaration.
                    case false when declaration.IsMatch(line):
                    {
                        declared = true;
                        var match = declaration.Match(line);
                        var after = line[(match.Index + match.Length)..];
                        if (after.TrimStart().StartsWith(":", StringComparison.Ordinal))
                        {
                            problems.Add($"{block.Name} already has a base type — move it by hand.");
                            return null;
                        }
                        lines.Add(line.Insert(match.Index + match.Length, $" : {ConfigSplitRules.BaseClass}"));
                        continue;
                    }
                    default:
                        lines.Add(line);
                        break;
                }
            }

            var header = $"// Config section for {block.Region}: its values are the {block.Name} asset in " +
                         $"{ConfigSplitRules.DataPath(block.Region).Replace("Assets/_Project/", string.Empty)}, edited in the Game Config window.";
            return File(source, header, lines);
        }

        public static string Plain(ConfigSource source, ConfigSourceBlock block)
        {
            var region = block.Region.Length > 0 ? block.Region : "no region";
            return File(source, $"// Moved out of GameConfig.cs with the config split ({region}) — unchanged.", block.Lines);
        }

        // NOTE: Added before the file's last #endregion; GameConfig.cs's usings it lacks are added too (Rider's cleanup can
        // drop unused ones later). Null (with a problem) when the file has no #endregion.
        public static string AddStruct(string structsText, ConfigSource source, ConfigSourceBlock block, List<string> problems)
        {
            var newline = structsText.Contains("\r\n") ? "\r\n" : "\n";
            var lines = structsText.Replace("\r\n", "\n").Split('\n').ToList();

            var end = lines.FindLastIndex(line => line.Trim() == "#endregion");
            if (end < 0)
            {
                problems.Add($"No #endregion to add {block.Name} before.");
                return null;
            }
            lines.Insert(end, string.Empty);
            lines.InsertRange(end + 1, block.Lines);

            var present = new HashSet<string>(lines.Where(IsUsing).Select(line => line.Trim()));
            var missing = source.Usings.Where(line => !present.Contains(line)).ToList();
            if (missing.Count > 0)
            {
                var lastUsing = lines.FindLastIndex(IsUsing);
                lines.InsertRange(lastUsing >= 0 ? lastUsing + 1 : 0, missing);
            }
            return string.Join(newline, lines);
        }

        // A new Structs.<Region>.cs in C1's format, for a struct whose region has no Structs file yet.
        public static string NewStructsFile(ConfigSource source, ConfigSourceBlock block)
        {
            var region = block.Region.Length > 0 ? block.Region : ConfigSplitRules.FileSafe(block.Region);
            var body = new List<string> { $"    #region {region}" };
            body.AddRange(block.Lines);
            body.Add("    #endregion");
            return File(source, $"// Structs for the {region} system (Core/Structs/ holds one file per system).", body);
        }

        // GameConfig.cs with only its class; the sections' '= new()' initializers dropped. Counts them in 'fields'.
        public static string GameConfigOnly(ConfigSource source, ConfigSourceBlock block, ISet<string> sectionNames, out int fields)
        {
            var count = 0;
            var lines = block.Lines.Select(line =>
            {
                var match = SectionField.Match(line);
                if (!match.Success || !sectionNames.Contains(match.Groups["type"].Value))
                    return line;
                count++;
                return match.Groups["keep"].Value + ";";
            }).ToList();

            fields = count;
            return File(source, null, lines);
        }

        private static bool IsUsing(string line) => line.TrimStart().StartsWith("using ", StringComparison.Ordinal);

        // NOTE: Header (1 line), the usings, the namespace, the lines (already 4-space indented), the closing brace.
        private static string File(ConfigSource source, string header, IEnumerable<string> body)
        {
            var nl = source.Newline;
            var text = new StringBuilder();
            if (header != null)
                text.Append(header).Append(nl);
            foreach (var line in source.Usings)
                text.Append(line).Append(nl);
            if (source.Usings.Count > 0)
                text.Append(nl);

            text.Append(source.NamespaceLine).Append(nl).Append('{').Append(nl);
            foreach (var line in body)
                text.Append(line.TrimEnd()).Append(nl);
            text.Append('}').Append(nl);
            return text.ToString();
        }
    }
}