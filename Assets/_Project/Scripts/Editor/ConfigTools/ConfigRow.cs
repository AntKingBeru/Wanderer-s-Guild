// One line of the Game Config window's list: a group heading, a section, or a field found by the search.
namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class ConfigRow
    {
        private const string ParentsColor = "#8A8A8A";

        private ConfigRow(string text, int indent, ConfigEntry entry, ConfigField field)
        {
            Text = text;
            Indent = indent;
            Entry = entry;
            Field = field;
        }

        public string Text { get; }
        public int Indent { get; }

        // Null on a group heading.
        public ConfigEntry Entry { get; }

        // Null unless the row is a field found by the search.
        public ConfigField Field { get; }

        public bool IsGroup => Entry == null;

        public static ConfigRow Group(string name) => new(name, 4, null, null);

        public static ConfigRow Section(ConfigEntry entry) => new(entry.Title, 14, entry, null);

        // NOTE: Rich text — the parents are greyed after the label ("Growth  Experience").
        public static ConfigRow FieldOf(ConfigEntry entry, ConfigField field) =>
            new(field.Parents.Length == 0 ? field.Label : $"{field.Label}  <color={ParentsColor}>{field.Parents}</color>", 28, entry, field);
    }
}