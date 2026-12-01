// Builds the preview card in the request's order — name, rank, party size, category · origin, gap, description, gap, reward,
// Accept / Decline / Close — sized from TextLimits and centred in the view. RequestCardView binds the fields.
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class RequestCardLayout
    {
        // NOTE: Separator of the category · origin line — the same as RequestFormatter.CategoryAndSource.
        private const string Separator = "·";

        public RequestCardLayout(CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            var ink = RequestStudioConfig.Ink;
            Root = BuildBackdrop(out var content);

            var card = CardStyle.Card(scaler);
            content.Add(card);

            // 1–2: name and rank at 12px.
            Name = new TextField();
            NameInput = CardFieldStyle.TextInput(Name, TextLimits.RequestTitle, scaler);
            card.Add(CardStyle.Line(scaler, Name));

            Rank = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Rank.Field));

            // 3–4: party size, then "Category · Origin", at 8px.
            Party = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Party.Field));

            Category = new CardDropdown(small, scaler);
            Source = new CardDropdown(small, scaler);
            var dot = CardStyle.Spaced(CardStyle.Text(Separator, small, ink, scaler), small, true, true, scaler);
            card.Add(CardStyle.Line(scaler, Category.Field, dot, Source.Field));

            // 5–7: gap, description (4 lines of 24 at 8px), gap.
            card.Add(CardStyle.Gap(RequestStudioConfig.SmallGap, scaler));
            Description = new TextField { multiline = true };
            DescriptionInput = CardFieldStyle.TextInput(Description, TextLimits.RequestObjective, scaler);
            card.Add(CardStyle.Line(scaler, Description));
            card.Add(CardStyle.Gap(RequestStudioConfig.SmallGap, scaler));

            // 8: reward in gold.
            Reward = new CardNumber(small, RequestStudioConfig.RewardDigits, scaler);
            var rewardLabel = CardStyle.Spaced(CardStyle.Text("Reward:", small, ink, scaler), small, false, true, scaler);
            card.Add(CardStyle.Line(scaler, rewardLabel, Reward.Field, CardStyle.Text("g", small, ink, scaler)));

            // 9: Accept, Decline, Close sharing the card's full width.
            card.Add(Buttons(scaler));
        }

        // The widest line sets the card's content width: name 59, description 77, category · origin 89 (UI px, gutters included).
        public static float ContentWidth => Mathf.Max(TextLimits.RequestTitle.Width,
                                                      Mathf.Max(TextLimits.RequestObjective.Width, TextLimits.RequestMeta.Width));

        // The whole card in UI px, border included — what Fit zoom fits into the view.
        public static float CardWidth => ContentWidth + 2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder);

        // NOTE: Added up from the rows built above rather than measured (measuring would refit after every zoom). Update it
        // when a row is added or removed.
        public static float CardHeight =>
            2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder)
            + 2f * TextFit.LineHeightAt(TextLimits.BaseFontSize) // Name, rank.
            + 3f * TextFit.LineHeightAt(TextLimits.SmallFontSize) // Party, category · origin, reward.
            + 2f * RequestStudioConfig.SmallGap
            + TextLimits.RequestObjective.Height
            + RequestStudioConfig.ButtonRowGap + CardStyle.ButtonHeight;

        public VisualElement Root { get; }
        public TextField Name { get; }
        public CardDropdown Rank { get; }
        public CardDropdown Party { get; }
        public CardDropdown Category { get; }
        public CardDropdown Source { get; }
        public TextField Description { get; }
        public CardNumber Reward { get; }

        // The text fields' input boxes, which show the edit tints (dropdowns and the number expose their own).
        public VisualElement NameInput { get; }
        public VisualElement DescriptionInput { get; }

        // NOTE: flex-basis 0 → the preview's size follows only the window, never the card (Fit zoom relies on that). The
        // content is at least the view's size, so the card sits in its center and scrolls only when bigger.
        private static ScrollView BuildBackdrop(out VisualElement content)
        {
            ScrollView backdrop = new(ScrollViewMode.VerticalAndHorizontal)
            {
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    flexBasis = 0,
                    minHeight = 0,
                    backgroundColor = RequestStudioConfig.Backdrop
                }
            };

            content = backdrop.contentContainer;
            content.style.minWidth = Length.Percent(100);
            content.style.minHeight = Length.Percent(100);
            content.style.alignItems = Align.Center;
            content.style.justifyContent = Justify.Center;
            var margin = RequestStudioConfig.PreviewMargin;
            content.style.paddingLeft = margin;
            content.style.paddingRight = margin;
            content.style.paddingTop = margin;
            content.style.paddingBottom = margin;
            return backdrop;
        }

        // NOTE: Stretched explicitly — centred lines shrink to their content, and the buttons have no width of their own.
        private static VisualElement Buttons(CardScaler scaler)
        {
            VisualElement row = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexShrink = 0,
                    alignSelf = Align.Stretch
                }
            };
            scaler.Add(zoom => row.style.marginTop = RequestStudioConfig.ButtonRowGap * zoom);
            row.Add(CardStyle.FakeButton("Accept", true, scaler));
            row.Add(CardStyle.FakeButton("Decline", false, scaler));
            row.Add(CardStyle.FakeButton("Close", false, scaler));
            return row;
        }
    }
}