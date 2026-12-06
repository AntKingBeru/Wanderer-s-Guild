// Draws the studio card like the game's request on paper: the card, its rows and gaps, ink text and show-only buttons.
// Sizes are UI px and follow the preview zoom through CardScaler.
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public static class CardStyle
    {
        // The paper card: border, padding, a fixed width in UI px (UI Toolkit sizes are border-box), lines aligned by LineAlign.
        public static VisualElement Card(CardScaler scaler, float width)
        {
            VisualElement card = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Column,
                    flexShrink = 0,
                    alignItems = RequestStudioConfig.LineAlign,
                    backgroundColor = RequestStudioConfig.Paper
                }
            };
            SetBorderColor(card.style, RequestStudioConfig.PaperEdge);
            scaler.Add(zoom =>
            {
                var padding = RequestStudioConfig.CardPadding * zoom;
                SetPadding(card.style, padding, padding);
                SetBorderWidth(card.style, RequestStudioConfig.CardBorder * zoom);
                card.style.width = width * zoom;
            });
            return card;
        }

        // One row of text, inset by half the OutlinedText gutter on each side like the game's text.
        public static VisualElement Line(CardScaler scaler, params VisualElement[] children)
        {
            VisualElement line = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexShrink = 0,
                    alignItems = Align.FlexStart
                }
            };
            scaler.Add(zoom => SetPadding(line.style, TextLimits.Gutter / 2f * zoom, 0f));
            foreach (var child in children)
                line.Add(child);
            return line;
        }

        public static VisualElement Gap(float height, CardScaler scaler)
        {
            VisualElement gap = new()
            {
                style =
                {
                    flexShrink = 0
                }
            };
            scaler.Add(zoom => gap.style.height = height * zoom);
            return gap;
        }

        // Static text, one line high.
        public static Label Text(string text, float fontSize, Color color, CardScaler scaler)
        {
            Label label = new(text);
            Bare(label);
            label.style.whiteSpace = WhiteSpace.NoWrap;
            label.style.flexShrink = 0;
            label.style.unityTextAlign = RequestStudioConfig.SingleLineTextAlign;
            Ink(label, fontSize, color, scaler);
            scaler.Add(zoom => label.style.height = TextFit.LineHeightAt(fontSize) * zoom);
            return label;
        }

        // One character of space before and/or after a text (instead of typed spaces, which a label may not measure).
        public static Label Spaced(Label label, float fontSize, bool before, bool after, CardScaler scaler)
        {
            scaler.Add(zoom =>
            {
                var space = TextFit.CharAdvanceAt(fontSize) * zoom;
                label.style.marginLeft = before ? space : 0f;
                label.style.marginRight = after ? space : 0f;
            });
            return label;
        }

        // A button for show only (the preview doesn't act on it): frame colors, centred label, an equal share of the row.
        public static Label FakeButton(string text, bool first, CardScaler scaler)
        {
            var size = TextLimits.SmallFontSize;
            var button = Text(text, size, RequestStudioConfig.ButtonText, scaler);
            button.tooltip = "Preview only.";
            button.style.flexGrow = 1;
            button.style.flexBasis = 0;
            button.style.unityTextAlign = TextAnchor.MiddleCenter;
            button.style.backgroundColor = RequestStudioConfig.ButtonFill;
            SetBorderColor(button.style, RequestStudioConfig.PaperEdge);
            scaler.Add(zoom =>
            {
                var border = RequestStudioConfig.CardBorder;
                SetBorderWidth(button.style, border * zoom);
                button.style.height = ButtonHeight * zoom;
                button.style.marginLeft = first ? 0f : RequestStudioConfig.ButtonSpacing * zoom;
            });
            return button;
        }

        // UI px height of a show-only button (one 8px line + padding + border).
        public static float ButtonHeight =>
            TextFit.LineHeightAt(TextLimits.SmallFontSize) + 2f * (RequestStudioConfig.ButtonPaddingY + RequestStudioConfig.CardBorder);

        // Strips editor chrome: margins, padding, borders, background and minimum sizes.
        public static void Bare(VisualElement element)
        {
            var style = element.style;
            style.marginLeft = 0;
            style.marginRight = 0;
            style.marginTop = 0;
            style.marginBottom = 0;
            SetPadding(style, 0f, 0f);
            SetBorderWidth(style, 0f);
            style.backgroundColor = Color.clear;
            style.minWidth = 0;
            style.minHeight = 0;
        }

        // The game's font, a color and a size (UI px × zoom).
        public static void Ink(VisualElement element, float fontSize, Color color, CardScaler scaler)
        {
            var font = GameFont.Asset;
            if (font)
                element.style.unityFontDefinition = new StyleFontDefinition(FontDefinition.FromSDFFont(font));
            element.style.color = color;
            scaler.Add(zoom => element.style.fontSize = fontSize * zoom);
        }

        private static void SetPadding(IStyle style, float x, float y)
        {
            style.paddingLeft = x;
            style.paddingRight = x;
            style.paddingTop = y;
            style.paddingBottom = y;
        }

        private static void SetBorderWidth(IStyle style, float width)
        {
            style.borderLeftWidth = width;
            style.borderRightWidth = width;
            style.borderTopWidth = width;
            style.borderBottomWidth = width;
        }

        private static void SetBorderColor(IStyle style, Color color)
        {
            style.borderLeftColor = color;
            style.borderRightColor = color;
            style.borderTopColor = color;
            style.borderBottomColor = color;
        }
    }
}