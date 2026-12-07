// The Species tab's preview card, edited in place: name, stat boost, affinity, base sheet and icon go into the bound draft.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpeciesCardView
    {
        // NOTE: Dungeon is never an affinity (Dungeon requests aren't random).
        private static readonly QuestCategory[] Categories =
            ((QuestCategory[])Enum.GetValues(typeof(QuestCategory))).Where(category => category != QuestCategory.Dungeon).ToArray();

        private readonly CardScaler _scaler = new();
        private readonly SpeciesCardLayout _layout;
        private readonly Action _onChanged;
        private readonly List<EditableTint> _tints = new();
        private SpeciesDraft _draft;

        public SpeciesCardView(Action onChanged, Action<string> onStatus)
        {
            _onChanged = onChanged;
            _layout = new SpeciesCardLayout(_scaler);
            _layout.Affinity.SetChoices(Categories.Select(category => category.ToString()).ToList());

            var nameBox = TextLimits.SpeciesName;
            TextLimitGuard.Attach(_layout.Name, CleanName, text => text.Length, nameBox.CharsPerLine,
                text => Edit(draft => draft.DisplayName = text),
                () => onStatus($"Name: at most {nameBox.CharsPerLine} characters."));

            _layout.Stats.Changed += boost => Edit(draft => draft.StatBoost = boost);
            _layout.Affinity.Field.RegisterValueChangedCallback(_ => PickAffinity(_layout.Affinity.Field.index));
            _layout.BaseSheet.Picked += item =>
            {
                var sheet = item as Texture2D;
                _layout.BaseSheet.SetItem(sheet);
                Edit(draft => draft.BaseSheet = sheet);
            };
            _layout.Icon.Picked += item =>
            {
                var sprite = item as Sprite;
                _layout.Icon.SetItem(sprite);
                Edit(draft => draft.Icon = sprite);
            };

            AddTints();
        }

        public VisualElement Root => _layout.Root;

        public void SetZoom(int zoom) => _scaler.SetZoom(zoom);

        public void FocusName() => _layout.Name.schedule.Execute(() => _layout.Name.Focus());

        public void Bind(SpeciesDraft draft)
        {
            _draft = draft;
            if (_draft == null)
                return;

            if (_layout.Name.value != draft.DisplayName)
                _layout.Name.SetValueWithoutNotify(draft.DisplayName);
            _layout.Stats.SetValue(draft.StatBoost);
            _layout.Affinity.SetValue(draft.Affinity.ToString());
            _layout.BaseSheet.SetItem(draft.BaseSheet);
            _layout.Icon.SetItem(draft.Icon);
            RefreshTints();
        }

        private void PickAffinity(int index)
        {
            if (index >= 0 && index < Categories.Length)
                Edit(draft => draft.Affinity = Categories[index]);
        }

        private void Edit(Action<SpeciesDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            RefreshTints();
            _onChanged?.Invoke();
        }

        // NOTE: Everything editable rests on a visible fill, except the name, which only tints while empty.
        private void AddTints()
        {
            var fill = RequestStudioConfig.DropdownFill;
            _tints.Add(new EditableTint(_layout.Name, _layout.NameInput, Color.clear, () => string.IsNullOrEmpty(_layout.Name.value)));
            foreach (var number in _layout.Stats.Numbers)
                _tints.Add(new EditableTint(number.Field, number.Input, fill));
            _tints.Add(new EditableTint(_layout.Affinity.Field, _layout.Affinity.Input, fill));
            _tints.Add(new EditableTint(_layout.BaseSheet.Root, _layout.BaseSheet.Root, fill));
            _tints.Add(new EditableTint(_layout.Icon.Root, _layout.Icon.Root, fill));
        }

        private void RefreshTints()
        {
            foreach (var tint in _tints)
                tint.Refresh();
        }

        // NOTE: One line in the game — pasted line breaks and tabs become spaces (spaces are allowed in species names).
        private static string CleanName(string text) =>
            text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');
    }
}