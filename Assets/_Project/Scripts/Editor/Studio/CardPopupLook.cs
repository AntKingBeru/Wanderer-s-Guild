// The card's dropdown look for any popup field (a choice or a multi-choice): a tinted box exactly as wide as its text (monospace),
// with the ink arrow hanging in the one-character space after it. CardDropdown and CardTypeChoice use it.
using System;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardPopupLook
    {
        // NOTE: Unity's class names for a popup's text and arrow.
        private const string PopupTextClass = "unity-base-popup-field__text";
        private const string PopupArrowClass = "unity-base-popup-field__arrow";

        private readonly VisualElement _field;
        private readonly Func<string> _text;
        private readonly CardScaler _scaler;
        private readonly float _fontSize;
        private readonly VisualElement _arrow;

        // text = what the box shows (its width follows it).
        public CardPopupLook(VisualElement field, float fontSize, CardScaler scaler, Func<string> text)
        {
            _field = field;
            _text = text;
            _scaler = scaler;
            _fontSize = fontSize;

            Input = field.Q(className: CardFieldStyle.InputClass) ?? field;
            var label = field.Q<TextElement>(className: PopupTextClass);
            _arrow = field.Q(className: PopupArrowClass);

            CardFieldStyle.Dress(field, Input, label, fontSize, WhiteSpace.NoWrap, RequestStudioConfig.SingleLineTextAlign, scaler);

            // NOTE: Editor styles give the input and its text no width of their own (they fill the field); with an auto-width
            // field they collapsed to nothing — the invisible dropdowns. The field gets an explicit width (Refit) they fill.
            Input.style.flexGrow = 1;
            Input.style.flexShrink = 0;
            Input.style.overflow = Overflow.Visible;
            if (label != null)
            {
                label.style.flexGrow = 1;
                label.style.flexShrink = 0;
                label.style.overflow = Overflow.Visible;
                label.style.textOverflow = TextOverflow.Clip;
            }
            StyleArrow();
            scaler.Add(_ => Refit());
        }

        // The box that shows the tints.
        public VisualElement Input { get; }

        // NOTE: Monospace — the box is characters × advance wide; the arrow is centred on the line.
        public void Refit()
        {
            var zoom = _scaler.Zoom;
            var lineHeight = TextFit.LineHeightAt(_fontSize);
            _field.style.width = (_text() ?? string.Empty).Length * TextFit.CharAdvanceAt(_fontSize) * zoom;
            _field.style.height = lineHeight * zoom;

            if (_arrow == null)
                return;

            var size = RequestStudioConfig.DropdownArrowSize;
            _arrow.style.width = size * zoom;
            _arrow.style.height = size * zoom;
            _arrow.style.top = (lineHeight - size) / 2f * zoom;
        }

        // NOTE: Positioned absolutely just past the text, so it takes no width in the line.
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
    }
}