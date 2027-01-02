// One section in the Game Config window: its asset, group (folder under Data/Config), title and, read on first search,
// its fields.
using System.Collections.Generic;
using UnityEditor;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class ConfigEntry
    {
        private List<ConfigField> _fields;

        public ConfigEntry(ConfigSection section, string group)
        {
            Section = section;
            Group = group;
            Title = TitleOf(section.GetType().Name);
            SearchText = $"{Title} {section.GetType().Name} {group}".ToLowerInvariant();
        }

        public ConfigSection Section { get; }
        public string Group { get; }
        public string Title { get; }
        public string SearchText { get; }

        // NOTE: Lazy — an empty search never reads them.
        public IReadOnlyList<ConfigField> Fields => _fields ??= ConfigFieldReader.Read(Section);

        // "BuildViewSettings" → "Build View", "PlayerSettingsConfig" → "Player Settings".
        private static string TitleOf(string typeName)
        {
            var title = ObjectNames.NicifyVariableName(typeName);
            foreach (var suffix in new[] { " Settings", " Config" })
            {
                if (title.EndsWith(suffix) && title.Length > suffix.Length)
                    return title[..^suffix.Length];
            }
            return title;
        }
    }
}