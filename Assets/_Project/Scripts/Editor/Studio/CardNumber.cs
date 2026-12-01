// A whole number on the card (the reward) that hugs its digits — width = characters × advance, at least one character —
// following the typed text before the value is committed.
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardNumber
    {
        private readonly CardScaler _scaler;
        private readonly float _fontSize;

        public CardNumber(float fontSize, int maxDigits, CardScaler scaler)
        {
            _fontSize = fontSize;
            _scaler = scaler;

            Field = new IntegerField { isDelayed = true, maxLength = maxDigits };
            Input = Field.Q(className: CardFieldStyle.InputClass) ?? Field;
            CardFieldStyle.Dress(Field, Input, Input.Q<TextElement>(), fontSize, WhiteSpace.NoWrap,
                                 RequestStudioConfig.SingleLineTextAlign, scaler);
            CardFieldStyle.Caret(Field);
            Input.style.flexGrow = 1;
            Input.style.flexShrink = 0;

            // NOTE: The value only commits on Enter or leaving the field (isDelayed), so the width follows the typed text too.
            Field.RegisterCallback<InputEvent>(evt => Refit(evt.newData));
            Field.RegisterValueChangedCallback(_ => Refit(Field.text));
            scaler.Add(_ => Refit(Field.text));
        }

        public IntegerField Field { get; }

        // The box that shows the tints.
        public VisualElement Input { get; }

        // Shows a value without raising a change (binding a draft, or a clamped value) and resizes to it.
        public void SetValue(int value)
        {
            if (Field.value != value)
                Field.SetValueWithoutNotify(value);
            Refit(Field.text);
        }

        private void Refit(string text)
        {
            var zoom = _scaler.Zoom;
            var characters = Mathf.Max(1, (text ?? string.Empty).Length);
            Field.style.width = characters * TextFit.CharAdvanceAt(_fontSize) * zoom;
            Field.style.height = TextFit.LineHeightAt(_fontSize) * zoom;
        }
    }
}