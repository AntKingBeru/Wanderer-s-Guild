// One searchable field of a config section: its property path, inspector label, parent labels and search text.
namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class ConfigField
    {
        public ConfigField(string path, string label, string parents)
        {
            Path = path;
            Label = label;
            Parents = parents;

            var name = path[(path.LastIndexOf('.') + 1)..];
            SearchText = $"{label} {name} {parents}".ToLowerInvariant(); // NOTE: "Max Name Length" and "maxNameLength" both match.
        }

        // SerializedProperty path, e.g. "experience.growth".
        public string Path { get; }
        public string Label { get; }

        // "Experience" for experience.growth; empty for a top-level field.
        public string Parents { get; }
        public string SearchText { get; }
    }
}