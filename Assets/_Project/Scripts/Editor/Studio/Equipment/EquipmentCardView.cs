// The preview card, edited in place: each change goes into the bound draft (name and description stay within their limits
// while typing; a rank change keeps the party size within its limits) and the window is told.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class EquipmentCardView
    {
        private static readonly GuildRank[] Ranks = (GuildRank[])Enum.GetValues(typeof(GuildRank));
        private static readonly EquipmentSlot[] EquipmentSlots = (EquipmentSlot[])Enum.GetValues(typeof(EquipmentSlot));
        
        private readonly CardScaler _scaler = new();
        private readonly EquipmentCardLayout _layout;
        private readonly Action _onChanged;
        private readonly List<EditableTint> _tints = new();
        private EquipmentDraft _draft;

        public VisualElement Root => _layout.Root;

        public EquipmentCardView(Action onChanged, Action<string> onRefused)
        {
            _onChanged = onChanged;
            _layout = new EquipmentCardLayout(_scaler);

            _layout.UnlockRank.SetChoices(Labels(Ranks, RankLabel));
            _layout.Slot.SetChoices(Labels(EquipmentSlots, EquipmentSlotLabel));
            
            GuardTexts(onRefused);
            ListenToPickers();
            AddTints();
        }

        public void SetZoom(int zoom) => _scaler.SetZoom(zoom);

        public void Bind(EquipmentDraft draft)
        {
            _draft = draft;
            Show();
        }

        // Puts the caret in the name (where a new request starts).
        public void FocusName() => _layout.Name.schedule.Execute(() => _layout.Name.Focus());

        private void Show()
        {
            if (_draft == null)
                return;

            SetText(_layout.Name, _draft.DisplayName);
            SetText(_layout.Description, _draft.Description);
            _layout.UnlockRank.SetValue(RankLabel(_draft.UnlockRank));
            _layout.Price.SetValue(_draft.Price);
            _layout.Slot.SetValue(EquipmentSlotLabel(_draft.Slot));
            _layout.ArmoryLevel.SetValue(_draft.ArmoryLevel);
            // [TODO] - fix this
            // _layout.TwoHanded.SetValue(_draft.TwoHanded);
            _layout.Stock.SetValue(_draft.Stock);
            
            RefreshTints();
        }

        private void GuardTexts(Action<string> onRefused)
        {
            var title = TextLimits.RequestTitle;
            TextLimitGuard.Attach(_layout.Name, CleanName, text => text.Length, title.CharsPerLine,
                text => Edit(draft => draft.DisplayName = text),
                () => onRefused($"Name: at most {title.CharsPerLine} characters."));

            var body = TextLimits.RequestObjective;
            TextLimitGuard.Attach(_layout.Description, CleanDescription, text => TextFit.CountLines(text, body.CharsPerLine),
                body.MaxLines,
                text => Edit(draft => draft.Description = text),
                () => onRefused($"Description: at most {body.MaxLines} lines of {body.CharsPerLine} characters."));
        }

        private void ListenToPickers()
        {
            _layout.UnlockRank.Field.RegisterValueChangedCallback(_ => PickUnlockRank(_layout.UnlockRank.Field.index));
            _layout.Price.Field.RegisterValueChangedCallback(evt =>
            {
                // [TODO] - Add some clamp and validators
                _draft.Price = evt.newValue;
            });
            
            _layout.Stock.Field.RegisterValueChangedCallback(evt =>
            {
                // [TODO] - Add some clamp and validators
                _draft.Stock = evt.newValue;
            });
            
            _layout.ArmoryLevel.Field.RegisterValueChangedCallback(evt =>
            {
                // [TODO] - Add some clamp and validators
                _draft.ArmoryLevel = evt.newValue;
            });
        }

        // NOTE: The party choices depend on the rank, so the size is clamped into the new limits and the list rebuilt before
        // the window re-validates.
        private void PickUnlockRank(int index)
        {
            if (_draft == null || index < 0 || index >= Ranks.Length)
                return;

            _draft.UnlockRank = Ranks[index];
            Changed();
        }

        private void Pick<T>(int index, T[] values, Action<EquipmentDraft, T> apply)
        {
            if (index >= 0 && index < values.Length)
                Edit(draft => apply(draft, values[index]));
        }

        private void Edit(Action<EquipmentDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            Changed();
        }

        private void Changed()
        {
            RefreshTints();
            _onChanged?.Invoke();
        }

        // NOTE: Dropdowns rest on a visible fill (they must read as dropdowns); text fields only tint while empty.
        private void AddTints()
        {
            var clear = Color.clear;
            var fill = RequestStudioConfig.DropdownFill;
            _tints.Add(new EditableTint(_layout.Name, _layout.NameInput, clear, () => string.IsNullOrEmpty(_layout.Name.value)));
            _tints.Add(new EditableTint(_layout.UnlockRank.Field, _layout.UnlockRank.Input, fill));
            _tints.Add(new EditableTint(_layout.Price.Field, _layout.Price.Input, fill));
            _tints.Add(new EditableTint(_layout.Slot.Field, _layout.Slot.Input, fill));
            _tints.Add(new EditableTint(_layout.ArmoryLevel.Field, _layout.ArmoryLevel.Input, fill));
            _tints.Add(new EditableTint(_layout.Description, _layout.DescriptionInput, clear,
                                        () => string.IsNullOrEmpty(_layout.Description.value)));
            _tints.Add(new EditableTint(_layout.Stock.Field, _layout.Stock.Input, clear));
        }

        private void RefreshTints()
        {
            foreach (var tint in _tints)
                tint.Refresh();
        }

        // NOTE: The name is one line (pasted breaks become spaces); the description keeps breaks in one style.
        private static string CleanName(string text) =>
            text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');

        private static string CleanDescription(string text) =>
            text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\t', ' ');

        private static string RankLabel(GuildRank rank) => $"Rank {rank}";
        private static string EquipmentSlotLabel(EquipmentSlot slot) => $"Slot {slot}";

        private static List<string> Labels<T>(T[] values, Func<T, string> label)
        {
            List<string> labels = new(values.Length);
            labels.AddRange(values.Select(label));
            return labels;
        }

        private static void SetText(BaseField<string> field, string value)
        {
            if (field.value != value)
                field.SetValueWithoutNotify(value);
        }
    }
}