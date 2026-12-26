using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class RequestMetaPane
    {
        private const float Spacing = 4f;

        private readonly TextField _id;
        private readonly IntegerField _duration;
        private readonly Label _nameUsage;
        private readonly Label _descriptionUsage;
        private readonly HelpBox _configNote;
        private readonly HelpBox _playModeNote;
        private readonly HelpBox _problems;
        private readonly Label _status;
        private readonly Button _save;
        private readonly Button _revert;
        private readonly Button _delete;
        private RequestDraft _draft;

        public VisualElement Root { get; }

        public RequestMetaPane(Action onEdited, Action onSave, Action onRevert, Action onDelete)
        {
            Root = new VisualElement
            {
                style =
                {
                    flexShrink = 0,
                    paddingLeft = 8,
                    paddingRight = 8,
                    paddingTop = 6,
                    paddingBottom = 6
                }
            };

            _id = new TextField("ID")
            {
                tooltip = "Saves refer to the request by this ID, so it's fixed once saved. Leave empty for an automatic one.",
                style =
                {
                    flexGrow = 1
                }
            };
            _id.RegisterValueChangedCallback(evt => Edit(draft => draft.Id = evt.newValue, onEdited));

            _duration = new IntegerField("Duration (days)")
            {
                isDelayed = true,
                tooltip = "In-game days from when the request arrives until it runs out (−2 reputation). It keeps running after " +
                          "the request is posted as a quest.",
                style = { width = 210 }
            };
            _duration.RegisterValueChangedCallback(evt =>
            {
                var days = Mathf.Clamp(evt.newValue, 1, RequestStudioConfig.MaxDurationDays);
                if (days != evt.newValue)
                    _duration.SetValueWithoutNotify(days);
                Edit(draft => draft.DurationDays = days, onEdited);
            });
            Root.Add(Row(_id, _duration));

            _nameUsage = new Label();
            _descriptionUsage = new Label
            {
                style =
                {
                    marginLeft = 12
                }
            };
            var usage = Row(_nameUsage, _descriptionUsage);
            usage.style.marginTop = Spacing;
            Root.Add(usage);

            _configNote = new HelpBox("No GameConfig prefab found — party sizes use the default limits (1–5, or 1–7 from rank B).",
                                      HelpBoxMessageType.Info);
            _playModeNote = new HelpBox("Saving and deleting are off in Play Mode.", HelpBoxMessageType.Info);
            _problems = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            _status = new Label
            {
                style =
                {
                    whiteSpace = WhiteSpace.Normal,
                    marginTop = Spacing
                }
            };
            Root.Add(_configNote);
            Root.Add(_playModeNote);
            Root.Add(_problems);
            Root.Add(_status);

            _delete = new Button(onDelete) { text = "Delete", tooltip = "Deletes the asset and removes it from RequestDatabase." };
            _revert = new Button(onRevert) { text = "Revert", tooltip = "Back to the last saved state." };
            _save = new Button(onSave) { text = "Save", tooltip = "Writes the request asset and updates RequestDatabase." };
            VisualElement spacer = new()
            {
                style =
                {
                    flexGrow = 1
                }
            };
            var buttons = Row(_delete, spacer, _revert, _save);
            buttons.style.marginTop = Spacing;
            Root.Add(buttons);

            SetStatus(string.Empty);
        }

        // savedId = the ID a save would use (shown as the placeholder while automatic).
        public void Show(RequestDraft draft, string savedId, IReadOnlyList<string> problems, bool dirty, bool canWrite, bool hasConfig)
        {
            _draft = draft;

            if (_id.value != draft.Id)
                _id.SetValueWithoutNotify(draft.Id);
            _id.SetEnabled(draft.IsNew);
            _id.textEdition.placeholder = draft.IsNew && string.IsNullOrEmpty(draft.Id) ? $"Auto: {savedId}" : string.Empty;

            if (_duration.value != draft.DurationDays)
                _duration.SetValueWithoutNotify(draft.DurationDays);

            ShowUsage(_nameUsage, TextLimits.RequestTitle, draft.DisplayName.Trim());
            ShowUsage(_descriptionUsage, TextLimits.RequestObjective, draft.Description);

            Display(_configNote, !hasConfig);
            Display(_playModeNote, !canWrite);
            _problems.text = string.Join("\n", problems);
            Display(_problems, problems.Count > 0);

            _save.SetEnabled(canWrite && dirty && problems.Count == 0);
            _revert.SetEnabled(dirty);
            _delete.SetEnabled(canWrite && !draft.IsNew);
        }

        public void SetStatus(string text)
        {
            _status.text = text ?? string.Empty;
            Display(_status, !string.IsNullOrEmpty(text));
        }

        private void Edit(Action<RequestDraft> apply, Action onEdited)
        {
            if (_draft == null)
                return;

            apply(_draft);
            onEdited();
        }

        private static void ShowUsage(Label label, TextBox box, string text)
        {
            var fits = box.Fits(text, out var used);
            label.text = $"{box.Label}: {box.Usage(used)}";
            label.style.color = fits ? new StyleColor(StyleKeyword.Null) : new StyleColor(RequestStudioConfig.OverLimit);
        }

        private static VisualElement Row(params VisualElement[] children)
        {
            VisualElement row = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };
            foreach (var child in children)
                row.Add(child);
            return row;
        }

        private static void Display(VisualElement element, bool show) =>
            element.style.display = show ? DisplayStyle.Flex : DisplayStyle.None;
    }
}