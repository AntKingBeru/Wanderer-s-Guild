// The controls under a studio form: the ID (automatic until the first save, then fixed), problems that block saving, warnings
// that don't, status, and Save / Revert / Delete.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StudioFooter
    {
        private const float Spacing = 4f;

        private readonly TextField _id;
        private readonly HelpBox _playModeNote;
        private readonly HelpBox _problems;
        private readonly HelpBox _warnings;
        private readonly Label _status;
        private readonly Button _save;
        private readonly Button _revert;
        private readonly Button _delete;

        public VisualElement Root { get; }

        public StudioFooter(string noun, Action<string> onIdEdited, Action onSave, Action onRevert, Action onDelete)
        {
            Root = new VisualElement
            {
                style =
                {
                    flexShrink = 0,
                    paddingLeft = 8,
                    paddingRight = 8,
                    paddingTop = 6,
                    paddingBottom = 6,
                    borderTopWidth = 1,
                    borderTopColor = new Color(0f, 0f, 0f, 0.4f)
                }
            };

            _id = new TextField("ID")
            {
                tooltip = $"Saves refer to the {noun} by this ID, so it's fixed once saved. Leave empty for an automatic one."
            };
            _id.RegisterValueChangedCallback(evt => onIdEdited(evt.newValue ?? string.Empty));
            Root.Add(_id);

            _playModeNote = new HelpBox("Saving and deleting are off in Play Mode.", HelpBoxMessageType.Info);
            _problems = new HelpBox(string.Empty, HelpBoxMessageType.Error);
            _warnings = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            _status = new Label
            {
                style =
                {
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = Spacing
                }
            };
            Root.Add(_playModeNote);
            Root.Add(_problems);
            Root.Add(_warnings);
            Root.Add(_status);

            _delete = new Button(onDelete) { text = "Delete" };
            _revert = new Button(onRevert) { text = "Revert", tooltip = "Back to the last saved state." };
            _save = new Button(onSave) { text = "Save", tooltip = "Writes the asset and updates its database." };
            VisualElement spacer = new()
            {
                style =
                {
                    flexGrow = 1
                }
            };

            VisualElement buttons = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    marginTop = Spacing
                }
            };
            buttons.Add(_delete);
            buttons.Add(spacer);
            buttons.Add(_revert);
            buttons.Add(_save);
            Root.Add(buttons);

            SetStatus(string.Empty);
        }
        
        public void Show(string id, bool isNew, string savedId, IReadOnlyList<string> problems, IReadOnlyList<string> warnings,
                         bool dirty, bool canWrite)
        {
            if (_id.value != id)
                _id.SetValueWithoutNotify(id);
            _id.SetEnabled(isNew);
            _id.textEdition.placeholder = isNew && string.IsNullOrEmpty(id) ? $"Auto: {savedId}" : string.Empty;

            Display(_playModeNote, !canWrite);
            ShowList(_problems, problems);
            ShowList(_warnings, warnings);

            _save.SetEnabled(canWrite && dirty && problems.Count == 0);
            _revert.SetEnabled(dirty);
            _delete.SetEnabled(canWrite && !isNew);
        }

        public void SetStatus(string text)
        {
            _status.text = text ?? string.Empty;
            Display(_status, !string.IsNullOrEmpty(text));
        }

        private static void ShowList(HelpBox box, IReadOnlyList<string> lines)
        {
            box.text = string.Join("\n", lines);
            Display(box, lines.Count > 0);
        }

        private static void Display(VisualElement element, bool show) =>
            element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }
}