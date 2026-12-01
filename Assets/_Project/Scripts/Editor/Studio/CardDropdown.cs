// A choice on the card drawn as a visible dropdown — tinted box and ink arrow — that keeps the card's text layout: the box is
// exactly as wide as its label (monospace) and the arrow hangs in the one-character space after it.
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardDropdown
    {
        // NOTE: Unity's class names for a popup's text and arrow.
        private const string PopupTextClass = "unity-base-popup-field__text";
        private const string PopupArrowClass = "unity-base-popup-field__arrow";

        private readonly CardScaler _scaler;
        private readonly float _fontSize;
        private readonly VisualElement _arrow;

        public CardDropdown(float fontSize, CardScaler scaler)
        {
            _fontSize = fontSize;
            _scaler = scaler;

            Field = new DropdownField();
            Input = Field.Q(className: CardFieldStyle.InputClass) ?? Field;
            var text = Field.Q<TextElement>(className: PopupTextClass);
            _arrow = Field.Q(className: PopupArrowClass);

            CardFieldStyle.Dress(Field, Input, text, fontSize, WhiteSpace.NoWrap, RequestStudioConfig.SingleLineTextAlign, scaler);

            // NOTE: Editor styles give the input and its text no width of their own (they fill the field); with an auto-width
            // field they collapsed to nothing — the invisible dropdowns. The field now has an explicit width (Refit) they fill.
            Input.style.flexGrow = 1;
            Input.style.flexShrink = 0;
            Input.style.overflow = Overflow.Visible;
            if (text != null)
            {
                text.style.flexGrow = 1;
                text.style.flexShrink = 0;
                text.style.overflow = Overflow.Visible;
                text.style.textOverflow = TextOverflow.Clip;
            }
            StyleArrow();

            Field.RegisterValueChangedCallback(_ => Refit());
            scaler.Add(_ => Refit());
        }

        public DropdownField Field { get; }

        // The box that shows the tints.
        public VisualElement Input { get; }

        public void SetChoices(List<string> choices) => Field.choices = choices;

        // Shows a value without raising a change (binding a draft) and resizes to it.
        public void SetValue(string value)
        {
            if (Field.value != value)
                Field.SetValueWithoutNotify(value);
            Refit();
        }

        // NOTE: Positioned absolutely just past the label, so it takes no width in the line (category · origin uses all 28).
        private void StyleArrow()
        {
            if (_arrow == null)
                return;

            CardStyle.Bare(_arrow);
            _arrow.style.display = DisplayStyle.Flex;
            _arrow.style.position = Position.Absolute;
            _arrow.style.left = Length.Percent(100);
            _arrow.style.unityBackgroundImageTintColor = RequestStudioConfig.Ink;
        }

        // NOTE: Monospace — the label is characters × advance wide. The arrow is centred on the line.
        private void Refit()
        {
            var zoom = _scaler.Zoom;
            var lineHeight = TextFit.LineHeightAt(_fontSize);
            Field.style.width = (Field.value ?? string.Empty).Length * TextFit.CharAdvanceAt(_fontSize) * zoom;
            Field.style.height = lineHeight * zoom;

            if (_arrow == null)
                return;

            var size = RequestStudioConfig.DropdownArrowSize;
            _arrow.style.width = size * zoom;
            _arrow.style.height = size * zoom;
            _arrow.style.top = (lineHeight - size) / 2f * zoom;
        }
    }
}