// A card line's multi-choice of item types ("Weapons Sword, Bow"): a popup of one slot's types to tick, shown as a short list that
// fits the line — "None", "Any", or "3 types" when the names don't fit.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardTypeChoice
    {
        private const string PopupTextClass = "unity-base-popup-field__text";

        private readonly IReadOnlyList<EquipmentType> _types;
        private readonly int _maxChars;
        private readonly CardPopupLook _look;
        private readonly TextElement _text;

        public event Action Changed;

        // types = this row's types (bit i of the mask = types[i]); maxChars = what's left of the line for the list.
        public CardTypeChoice(IReadOnlyList<EquipmentType> types, int maxChars, float fontSize, CardScaler scaler)
        {
            _types = types;
            _maxChars = maxChars;

            // NOTE: MaskField's own text for several picks is replaced by the format callback (the list, or a count).
            var field = new MaskField(types.Select(EquipmentTypeLabels.Full).ToList(), 0,
                _ => Summary(0), item => item);
            Field = field;
            _text = Field.Q<TextElement>(className: PopupTextClass);
            _look = new CardPopupLook(Field, fontSize, scaler, () => Summary(Field.value));
            Field.RegisterValueChangedCallback(_ =>
            {
                ShowSummary();
                Changed?.Invoke();
            });
        }

        public MaskField Field { get; }

        // The box that shows the tints.
        public VisualElement Input => _look.Input;

        // The ticked types, in enum order.
        public List<EquipmentType> Selected => Picked(Field.value).ToList();

        // Ticks this row's share of a class's types (without raising Changed).
        public void SetValue(IEnumerable<EquipmentType> usable)
        {
            HashSet<EquipmentType> set = new(usable ?? Enumerable.Empty<EquipmentType>());
            var mask = 0;
            for (var i = 0; i < _types.Count; i++)
            {
                if (set.Contains(_types[i]))
                    mask |= 1 << i;
            }

            if (Field.value != mask)
                Field.SetValueWithoutNotify(mask);
            ShowSummary();
        }

        // NOTE: "Everything" can come back as -1 (every bit set) — only this row's bits count.
        private IEnumerable<EquipmentType> Picked(int mask)
        {
            for (var i = 0; i < _types.Count; i++)
            {
                if ((mask & (1 << i)) != 0)
                    yield return _types[i];
            }
        }

        private string Summary(int mask)
        {
            var picked = Picked(mask).ToList();
            if (picked.Count == 0)
                return "None";
            if (picked.Count == _types.Count)
                return "Any";

            var names = string.Join(", ", picked.Select(EquipmentTypeLabels.Short));
            return names.Length <= _maxChars ? names : $"{picked.Count} types";
        }

        private void ShowSummary()
        {
            if (_text != null)
                _text.text = Summary(Field.value);
            _look.Refit();
        }
    }
}