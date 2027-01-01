// Splits a C# file's top-level #regions (inside its one namespace) into one file each — text only, no file access.
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class RegionSplitter
    {
        // One output file: its name and full text.
        public sealed class Part
        {
            public Part(string fileName, string content)
            {
                FileName = fileName;
                Content = content;
            }

            public string FileName { get; }
            public string Content { get; }
        }

        /// <param name="source">The whole file.</param>
        /// <param name="prefix">File name prefix and header word, e.g. "Structs" → Structs.Build.cs.</param>
        /// <param name="error">Why it can't be split; null when the parts came back.</param>
        // NOTE: Refuses rather than guesses: code outside a region, nested regions or a missing namespace stop it.
        public static List<Part> Split(string source, string prefix, out string error)
        {
            error = null;
            var newline = source.Contains("\r\n") ? "\r\n" : "\n";
            var lines = source.Replace("\r\n", "\n").Split('\n');

            var ns = Array.FindIndex(lines, line => line.StartsWith("namespace ", StringComparison.Ordinal));
            var close = Array.FindLastIndex(lines, line => line.TrimEnd() == "}");
            if (ns < 0 || ns + 1 >= lines.Length || lines[ns + 1].Trim() != "{" || close <= ns + 1)
            {
                error = "Expected 'namespace X', then '{', and a closing '}'.";
                return null;
            }

            var usings = new StringBuilder();
            for (var i = 0; i < ns; i++)
            {
                if (lines[i].TrimStart().StartsWith("using ", StringComparison.Ordinal))
                    usings.Append(lines[i]).Append(newline);
            }

            var parts = new List<Part>();
            var fileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            List<string> body = null;
            string region = null;

            for (var i = ns + 2; i < close; i++)
            {
                var line = lines[i];
                var trimmed = line.Trim();

                if (trimmed.StartsWith("#region", StringComparison.Ordinal))
                {
                    if (body != null)
                    {
                        error = $"Nested region at line {i + 1}.";
                        return null;
                    }
                    region = trimmed.Substring("#region".Length).Trim();
                    body = new List<string> { line };
                    continue;
                }

                if (trimmed.StartsWith("#endregion", StringComparison.Ordinal))
                {
                    if (body == null)
                    {
                        error = $"#endregion without #region at line {i + 1}.";
                        return null;
                    }
                    body.Add(line);

                    var fileName = $"{prefix}.{FileSafe(region)}.cs";
                    if (!fileNames.Add(fileName))
                    {
                        error = $"Two regions make {fileName}.";
                        return null;
                    }
                    parts.Add(new Part(fileName, Compose(prefix, region, usings.ToString(), lines[ns], body, newline)));
                    body = null;
                    continue;
                }

                if (body != null)
                    body.Add(line);
                else if (trimmed.Length > 0)
                {
                    error = $"Code outside a region at line {i + 1}.";
                    return null;
                }
            }

            if (body != null)
                error = $"Region '{region}' never ends.";
            else if (parts.Count == 0)
                error = "No regions found.";
            return error == null ? parts : null;
        }

        // NOTE: Letters and digits only — "Scene Management" → "SceneManagement".
        private static string FileSafe(string region)
        {
            var name = new StringBuilder();
            foreach (var c in region.Where(char.IsLetterOrDigit))
            {
                name.Append(c);
            }
            return name.Length > 0 ? name.ToString() : "Unnamed";
        }

        private static string Compose(string prefix, string region, string usings, string namespaceLine, List<string> body,
                                      string newline)
        {
            var text = new StringBuilder();
            text.Append($"// {prefix} for the {region} system (Core/{prefix}/ holds one file per system).").Append(newline);
            if (usings.Length > 0)
                text.Append(usings).Append(newline);
            text.Append(namespaceLine.TrimEnd()).Append(newline).Append('{').Append(newline);
            foreach (var line in body)
                text.Append(line).Append(newline);
            text.Append('}').Append(newline);
            return text.ToString();
        }
    }
}