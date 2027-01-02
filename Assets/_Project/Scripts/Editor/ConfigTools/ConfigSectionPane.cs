// The Game Config window's right side: the chosen section's inspector, with Ping / Select, scrolled to a field the search
// found (its foldouts opened and the field flashed).
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class ConfigSectionPane : VisualElement
    {
        private const int RevealTries = 20; // NOTE: × RevealEveryMs — how long to wait for the inspector to build.
        private const long RevealEveryMs = 50;
        private const long FlashMs = 1500;
        private static readonly Color FlashColor = new(1f, 0.8f, 0.25f, 0.3f);
        private static readonly Color PathColor = new(0.55f, 0.55f, 0.55f);

        private readonly Label _title;
        private readonly Label _path;
        private readonly VisualElement _buttons;
        private readonly ScrollView _scroll;
        private ConfigEntry _entry;
        private IVisualElementScheduledItem _reveal;

        public ConfigSectionPane()
        {
            style.flexGrow = 1;

            var header = new VisualElement { style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, paddingLeft = 6, paddingTop = 4 } };
            _title = new Label { style = { unityFontStyleAndWeight = FontStyle.Bold, fontSize = 14, flexGrow = 1 } };
            _buttons = new VisualElement { style = { flexDirection = FlexDirection.Row } };
            _buttons.Add(new Button(() => EditorGUIUtility.PingObject(_entry?.Section)) { text = "Ping" });
            _buttons.Add(new Button(() => Selection.activeObject = _entry?.Section) { text = "Select" });
            header.Add(_title);
            header.Add(_buttons);

            _path = new Label { style = { paddingLeft = 6, paddingBottom = 4, fontSize = 10, color = PathColor } };
            _scroll = new ScrollView(ScrollViewMode.Vertical) { style = { flexGrow = 1, paddingLeft = 4, paddingRight = 4 } };

            Add(header);
            Add(_path);
            Add(_scroll);
            Show(null, null);
        }

        // NOTE: Rebuilt on every call (cheap), so the field's foldouts are opened before the inspector is made.
        public void Show(ConfigEntry entry, string fieldPath)
        {
            _reveal?.Pause();
            _scroll.Clear();
            _entry = entry != null && entry.Section ? entry : null;

            _buttons.SetEnabled(_entry != null);
            _title.text = _entry?.Title ?? "Pick a section";
            _path.text = _entry != null ? AssetDatabase.GetAssetPath(_entry.Section) : "Search by section or field name on the left.";
            if (_entry == null)
                return;

            var serialized = new SerializedObject(_entry.Section);
            if (!string.IsNullOrEmpty(fieldPath))
                ExpandParents(serialized, fieldPath);
            _scroll.Add(new InspectorElement(serialized));

            if (!string.IsNullOrEmpty(fieldPath))
                RevealLater(fieldPath);
        }

        // "experience.growth" → opens "experience".
        private static void ExpandParents(SerializedObject serialized, string fieldPath)
        {
            for (var dot = fieldPath.IndexOf('.'); dot > 0; dot = fieldPath.IndexOf('.', dot + 1))
            {
                var parent = serialized.FindProperty(fieldPath[..dot]);
                if (parent != null)
                    parent.isExpanded = true;
            }
        }

        // NOTE: The inspector builds its fields after it's bound, so the field is looked for a few times.
        private void RevealLater(string fieldPath)
        {
            var tries = 0;
            _reveal = _scroll.schedule.Execute(() => tries = Reveal(fieldPath) ? RevealTries : tries + 1)
                .Every(RevealEveryMs).Until(() => tries >= RevealTries);
        }

        private bool Reveal(string fieldPath)
        {
            var field = _scroll.Query<PropertyField>().Where(candidate => candidate.bindingPath == fieldPath).First();
            if (field == null || float.IsNaN(field.layout.height) || field.layout.height <= 0f)
                return false;

            _scroll.ScrollTo(field);
            field.style.backgroundColor = FlashColor;
            field.schedule.Execute(() => field.style.backgroundColor = StyleKeyword.Null).ExecuteLater(FlashMs);
            return true;
        }
    }
}