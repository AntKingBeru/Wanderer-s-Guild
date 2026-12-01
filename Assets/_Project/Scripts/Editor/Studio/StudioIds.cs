// Automatic IDs for the data studios — prefix + name with spaces as "_" ("class_Fighter"), unique among existing IDs — and
// the shared ID rule (letters, digits, _ or -, with a letter; the ID is also the asset's file name).
using System;
using System.Text;
using System.Text.RegularExpressions;

namespace WanderersGuild.EditorTools.Studio
{
    public static class StudioIds
    {
        private const int MaxSuffix = 999;
        private static readonly Regex Pattern = new("^(?=.*[A-Za-z])[A-Za-z0-9_-]+$");

        public static bool IsValid(string id) => Pattern.IsMatch(id ?? string.Empty);

        // NOTE: A taken ID gets "_2", "_3"… (isTaken is case-insensitive in AssetStore — Windows/macOS file names are).
        public static string FromName(string prefix, string name, Func<string, bool> isTaken)
        {
            var id = prefix + Body(name);
            if (!isTaken(id))
                return id;

            for (var suffix = 2; suffix <= MaxSuffix; suffix++)
            {
                var candidate = $"{id}_{suffix}";
                if (!isTaken(candidate))
                    return candidate;
            }
            return $"{id}_{Guid.NewGuid():N}";
        }

        // Spaces → "_"; anything but ASCII letters, digits, _ and - is dropped; case kept. Empty → "untitled".
        private static string Body(string name)
        {
            StringBuilder body = new();
            foreach (var c in (name ?? string.Empty).Trim())
            {
                switch (c)
                {
                    case ' ':
                        body.Append('_');
                        break;
                    case >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' or '_' or '-':
                        body.Append(c);
                        break;
                }
            }
            return body.Length > 0 ? body.ToString() : "untitled";
        }
    }
}