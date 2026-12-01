// A one-line name field with a character limit (a TextLimits box): typing past it is refused, and a "7/10" counter beside it
// reads "max 10" when that happens and turns red while an older, over-long name is shown.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class LimitedNameField
    {
        private readonly TextBox _box;
        private readonly Label _usage;

        public LimitedNameField(string label, TextBox box, Action<string> onChanged)
        {
            _box = box;

            Field = new TextField(label)
            {
                style =
                {
                    flexGrow = 1
                }
            };
            StudioForm.AlignLabel(Field);

            // NOTE: The guard is the field's only writer to the draft — a second value callback would pass a refused name on
            // before the guard undoes it. Every character counts while typing, spaces included.
            TextLimitGuard.Attach(Field, Clean, text => text.Length, box.CharsPerLine,
                text =>
                {
                    ShowUsage(text);
                    onChanged(text);
                },
                ShowRefused);

            _usage = new Label
            {
                style =
                {
                    width = DataStudioConfig.UsageWidth,
                    unityTextAlign = TextAnchor.MiddleRight,
                    color = DataStudioConfig.FaintText
                }
            };

            Root = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };
            Root.Add(Field);
            Root.Add(_usage);
        }

        public VisualElement Root { get; }
        public TextField Field { get; }

        // Shows a name without raising a change (binding a draft).
        public void SetValue(string value)
        {
            if (Field.value != value)
                Field.SetValueWithoutNotify(value);
            ShowUsage(value);
        }

        public void Focus() => Field.schedule.Execute(() => Field.Focus());

        // NOTE: Counts the trimmed name — what's saved, and what NameLimit checks.
        private void ShowUsage(string text)
        {
            var fits = _box.Fits((text ?? string.Empty).Trim(), out var used);
            _usage.text = $"{used}/{_box.CharsPerLine}";
            _usage.style.color = fits ? DataStudioConfig.FaintText : DataStudioConfig.OverLimit;
        }

        // Stays until the next accepted edit puts the counter back.
        private void ShowRefused()
        {
            _usage.text = $"max {_box.CharsPerLine}";
            _usage.style.color = DataStudioConfig.OverLimit;
        }

        // NOTE: One line — pasted line breaks and tabs become spaces.
        private static string Clean(string text) =>
            text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
    }
}