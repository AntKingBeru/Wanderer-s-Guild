// Tiny JSON helpers for the config import: a JSON object's top-level members (key → raw value text) and whitespace removal.
using System.Text;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class JsonMembers
    {
        /// <returns>Key → minified value text, in file order; null when the text isn't a JSON object.</returns>
        // NOTE: Only splits the top level — nested objects and arrays stay one raw value each (enough to compare sections).
        public static List<KeyValuePair<string, string>> Split(string json)
        {
            var members = new List<KeyValuePair<string, string>>();
            var i = SkipSpace(json, 0);
            if (i >= json.Length || json[i] != '{')
                return null;
            i++;

            while (true)
            {
                i = SkipSpace(json, i);
                if (i >= json.Length)
                    return null;
                switch (json[i])
                {
                    case '}':
                        return members;
                    case ',':
                        i++;
                        continue;
                }

                if (json[i] != '"')
                    return null;

                var keyEnd = StringEnd(json, i);
                if (keyEnd < 0)
                    return null;
                var key = json.Substring(i + 1, keyEnd - i - 1);

                i = SkipSpace(json, keyEnd + 1);
                if (i >= json.Length || json[i] != ':')
                    return null;

                var valueStart = SkipSpace(json, i + 1);
                var valueEnd = ValueEnd(json, valueStart);
                if (valueEnd < 0)
                    return null;

                members.Add(new KeyValuePair<string, string>(key, Minify(json.Substring(valueStart, valueEnd - valueStart))));
                i = valueEnd;
            }
        }

        // Removes every whitespace character outside strings.
        public static string Minify(string json)
        {
            var text = new StringBuilder(json.Length);
            var inString = false;
            for (var i = 0; i < json.Length; i++)
            {
                var c = json[i];
                if (inString)
                {
                    text.Append(c);
                    switch (c)
                    {
                        case '\\' when i + 1 < json.Length:
                            text.Append(json[++i]);
                            break;
                        case '"':
                            inString = false;
                            break;
                    }
                }
                else if (c == '"')
                {
                    inString = true;
                    text.Append(c);
                }
                else if (!char.IsWhiteSpace(c))
                    text.Append(c);
            }
            return text.ToString();
        }

        private static int SkipSpace(string json, int i)
        {
            while (i < json.Length && char.IsWhiteSpace(json[i]))
                i++;
            return i;
        }

        // Index of the quote closing the string that opens at 'start', or -1.
        private static int StringEnd(string json, int start)
        {
            for (var i = start + 1; i < json.Length; i++)
            {
                switch (json[i])
                {
                    case '\\':
                        i++;
                        break;
                    case '"':
                        return i;
                }
            }
            return -1;
        }

        // NOTE: Index just past the value starting at 'start' — the ',' or '}' that ends it at depth 0 isn't included.
        private static int ValueEnd(string json, int start)
        {
            var depth = 0;
            for (var i = start; i < json.Length; i++)
            {
                var c = json[i];
                switch (c)
                {
                    case '"':
                    {
                        i = StringEnd(json, i);
                        if (i < 0)
                            return -1;
                        break;
                    }
                    case '{' or '[':
                        depth++;
                        break;
                    case '}' or ']' when depth == 0:
                        return TrimEnd(json, start, i);
                    case '}' or ']':
                        depth--;
                        break;
                    case ',' when depth == 0:
                        return TrimEnd(json, start, i);
                }
            }
            return -1;
        }

        private static int TrimEnd(string json, int start, int end)
        {
            while (end > start && char.IsWhiteSpace(json[end - 1]))
                end--;
            return end;
        }
    }
}