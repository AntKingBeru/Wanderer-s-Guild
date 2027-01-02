// Reads GameConfig.cs line by line into a ConfigSource. It relies on the file's layout (types open at 4 spaces and close on a
// line that is exactly "    }") and refuses anything it can't place rather than guessing.
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigSourceReader
    {
        private const string Indent = "    ";
        private const string BlockEnd = "    }";

        // NOTE: A top-level declaration: modifiers, then the keyword and the name, at exactly 4 spaces.
        private static readonly Regex Declaration = new(
            @"^    (?<mods>(?:(?:public|internal|static|sealed|abstract|readonly|partial)\s+)*)(?<kind>class|struct|enum|interface)\s+(?<name>\w+)");

        /// <returns>Null when the file can't be read safely; the reasons are added to <paramref name="problems"/>.</returns>
        public static ConfigSource Read(string text, List<string> problems)
        {
            var newline = text.Contains("\r\n") ? "\r\n" : "\n";
            var lines = text.Replace("\r\n", "\n").Split('\n');

            var ns = Array.FindIndex(lines, line => line.StartsWith("namespace ", StringComparison.Ordinal));
            var close = Array.FindLastIndex(lines, line => line.TrimEnd() == "}");
            if (ns < 0 || ns + 1 >= lines.Length || lines[ns + 1].Trim() != "{" || close <= ns + 1)
            {
                problems.Add("Expected 'namespace X', then '{', and a closing '}' at the start of a line.");
                return null;
            }

            var usings = new List<string>();
            for (var i = 0; i < ns; i++)
            {
                if (lines[i].TrimStart().StartsWith("using ", StringComparison.Ordinal))
                    usings.Add(lines[i].Trim());
            }

            var blocks = ReadBlocks(lines, ns + 2, close, problems);
            return problems.Count == 0 ? new ConfigSource(newline, usings, lines[ns].TrimEnd(), blocks) : null;
        }

        // NOTE: Comment and attribute lines wait in 'pending' and join the next declaration; a region marker with lines still
        // pending is a problem (they'd be lost), and so is any other line outside a type.
        private static List<ConfigSourceBlock> ReadBlocks(string[] lines, int from, int to, List<string> problems)
        {
            var blocks = new List<ConfigSourceBlock>();
            var pending = new List<string>();
            var region = string.Empty;

            for (var i = from; i < to; i++)
            {
                var line = lines[i];
                var trimmed = line.Trim();

                if (trimmed.Length == 0)
                {
                    if (pending.Count > 0)
                        pending.Add(string.Empty);
                    continue;
                }

                if (trimmed.StartsWith("#region", StringComparison.Ordinal) || trimmed.StartsWith("#endregion", StringComparison.Ordinal))
                {
                    if (pending.Count > 0)
                        problems.Add($"Line {i + 1}: comment or attribute lines before it belong to no type.");
                    pending.Clear();
                    region = trimmed.StartsWith("#region", StringComparison.Ordinal) ? trimmed.Substring("#region".Length).Trim() : string.Empty;
                    continue;
                }

                var match = Declaration.Match(line);
                if (match.Success)
                {
                    var end = EndOf(lines, i, to);
                    if (end < 0)
                    {
                        problems.Add($"Line {i + 1}: '{match.Groups["name"].Value}' has no closing \"{BlockEnd}\" line.");
                        return blocks;
                    }

                    var body = new List<string>(TrimTrailingBlanks(pending));
                    for (var k = i; k <= end; k++)
                        body.Add(lines[k]);

                    blocks.Add(new ConfigSourceBlock(match.Groups["name"].Value, match.Groups["kind"].Value,
                        match.Groups["mods"].Value.Contains("static"), region, body));
                    pending.Clear();
                    i = end;
                    continue;
                }

                // NOTE: Outside a type any comment or attribute line leads the next one; it's re-indented to 4 spaces.
                if (trimmed.StartsWith("//", StringComparison.Ordinal) || trimmed.StartsWith("[", StringComparison.Ordinal))
                {
                    pending.Add(Indent + trimmed);
                    continue;
                }

                problems.Add($"Line {i + 1}: code outside a type: {trimmed}");
            }

            if (pending.Count > 0)
                problems.Add("Comment or attribute lines at the end of the namespace belong to no type.");
            return blocks;
        }

        // The declaration's closing line: the same line for a one-line type, else the first "    }" after it.
        private static int EndOf(string[] lines, int declaration, int limit)
        {
            var first = lines[declaration].TrimEnd();
            if (first.Contains("{") && first.EndsWith("}", StringComparison.Ordinal))
                return declaration;

            for (var k = declaration + 1; k < limit; k++)
            {
                if (lines[k].TrimEnd() == BlockEnd)
                    return k;
            }
            return -1;
        }

        // NOTE: A blank between a comment and its type is kept, but blanks right before the declaration aren't needed.
        private static IEnumerable<string> TrimTrailingBlanks(List<string> pending)
        {
            var count = pending.Count;
            while (count > 0 && pending[count - 1].Length == 0)
                count--;
            return pending.GetRange(0, count);
        }
    }
}