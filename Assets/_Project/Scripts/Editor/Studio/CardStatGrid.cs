// Six stat numbers on a card in two rows of three ("STR 1  AGI 0  VIT 2"), edited in place; an optional points limit refuses an
// edit that would push the total past it.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardStatGrid
    {
        private const int PerRow = 3;

        private readonly CardNumber[] _numbers = new CardNumber[StatBlock.Count];
        private readonly int _min;
        private int _max;
        private int _totalLimit; // NOTE: 0 or less = no limit on the total.
        private StatBlock _value;

        // An accepted edit (the whole block); a refused one (why).
        public event Action<StatBlock> Changed;
        public event Action<string> Refused;

        // The card lines, top row first.
        public IReadOnlyList<VisualElement> Rows { get; }

        // The numbers in StatBlock.Order (for tints).
        public IReadOnlyList<CardNumber> Numbers => _numbers;

        public CardStatGrid(float fontSize, int min, int max, int maxDigits, int totalLimit, CardScaler scaler, string customTextAddition = "", string customSeparator = "")
        {
            _min = min;
            _max = max;
            _totalLimit = totalLimit;
            
            var hasSeparator = !string.IsNullOrEmpty(customSeparator);

            List<VisualElement> rows = new();
            for (var row = 0; row * PerRow < StatBlock.Count; row++)
            {
                List<VisualElement> parts = new();
                for (var column = 0; column < PerRow; column++)
                {
                    var index = row * PerRow + column;

                    if (column > 0 && hasSeparator)
                    {
                        parts.Add(Separator(customSeparator, fontSize, scaler));
                    }

                    // With a separator, it provides the spacing, so no extra left margin here
                    parts.Add(Label(StatLabels.Short(StatBlock.Order[index]), column > 0 && !hasSeparator, fontSize, scaler));

                    if (!string.IsNullOrEmpty(customTextAddition))
                    {
                        parts.Add(Label(customTextAddition, false, fontSize, scaler, attachToNext: true));
                    }

                    CardNumber number = new(fontSize, maxDigits, scaler);
                    number.Field.RegisterValueChangedCallback(evt => OnEdited(index, evt.newValue));
                    _numbers[index] = number;
                    parts.Add(number.Field);
                    
                }
                rows.Add(CardStyle.Line(scaler, parts.ToArray()));
            }
            Rows = rows;
        }

        public StatBlock Value => _value;

        // Shows a block without raising Changed.
        public void SetValue(StatBlock stats)
        {
            _value = stats;
            for (var i = 0; i < _numbers.Length; i++)
                _numbers[i].SetValue(stats[StatBlock.Order[i]]);
        }

        // New limits for later edits (a class's points per level). NOTE: Raises nothing and changes no value — numbers already
        // over a lowered limit stay until edited.
        public void SetLimits(int max, int totalLimit)
        {
            _max = max;
            _totalLimit = totalLimit;
        }

        // NOTE: One character of space after each label; every label after the first in a row has two before it.
        private static Label Label(string text, bool notFirst, float fontSize, CardScaler scaler, bool attachToNext = false)
        {
            var label = CardStyle.Text(text, fontSize, RequestStudioConfig.Ink, scaler);
            scaler.Add(zoom =>
            {
                var space = TextFit.CharAdvanceAt(fontSize) * zoom;
                label.style.marginLeft = notFirst ? 2f * space : 0f;
                label.style.marginRight = attachToNext ? 0f : space;
            });
            return label;
        }
        
        private static Label Separator(string text, float fontSize, CardScaler scaler)
        {
            var label = CardStyle.Text(text, fontSize, RequestStudioConfig.Ink, scaler);
            scaler.Add(zoom =>
            {
                var space = TextFit.CharAdvanceAt(fontSize) * zoom;
                label.style.marginLeft = space;
                label.style.marginRight = space;
            });
            return label;
        }

        // NOTE: Clamped to min…max; refused (old value back) only if it pushes the total past the limit AND raises it — lowering
        // over-limit data always works.
        private void OnEdited(int index, int typed)
        {
            var stat = StatBlock.Order[index];
            var value = Mathf.Clamp(typed, _min, _max);
            var next = _value.With(stat, value);

            if (_totalLimit > 0 && next.Total > _totalLimit && next.Total > _value.Total)
            {
                _numbers[index].SetValue(_value[stat]);
                Refused?.Invoke($"{_totalLimit} points in all — take one from another stat first.");
                return;
            }

            if (value != typed)
                _numbers[index].SetValue(value);
            _value = next;
            Changed?.Invoke(_value);
        }
    }
}