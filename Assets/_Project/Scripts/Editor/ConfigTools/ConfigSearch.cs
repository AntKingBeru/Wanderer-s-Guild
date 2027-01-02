// Turns the search text into the window's rows: every word must appear in a section's name (the section is listed) or in a
// field's label, name or parents together with its section's name (the field is listed under its section).
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public static class ConfigSearch
    {
        private const int MaxFieldsPerSection = 40;

        public static List<ConfigRow> Rows(ConfigCatalog catalog, string query)
        {
            var words = (query ?? string.Empty).ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var rows = new List<ConfigRow>();
            string group = null;

            foreach (var entry in catalog.Entries)
            {
                // NOTE: A section whose name matches is listed alone; only otherwise are its fields searched.
                var sectionHit = words.All(word => entry.SearchText.Contains(word));
                var fields = sectionHit ? null : entry.Fields.Where(field => Matches(field, entry, words)).ToList();
                if (!sectionHit && fields.Count == 0)
                    continue;

                if (entry.Group != group)
                {
                    group = entry.Group;
                    rows.Add(ConfigRow.Group(group));
                }

                rows.Add(ConfigRow.Section(entry));
                if (fields != null)
                    rows.AddRange(fields.Take(MaxFieldsPerSection).Select(field => ConfigRow.FieldOf(entry, field)));
            }
            return rows;
        }

        private static bool Matches(ConfigField field, ConfigEntry entry, string[] words) =>
            words.All(word => field.SearchText.Contains(word) || entry.SearchText.Contains(word));
    }
}