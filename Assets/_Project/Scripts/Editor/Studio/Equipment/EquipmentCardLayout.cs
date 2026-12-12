// Builds the preview card in the request's order — name, rank, party size, category · origin, gap, description, gap, reward,
// Accept / Decline / Close — sized from TextLimits and centred in the view. RequestCardView binds the fields.
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class EquipmentCardLayout
    {
        // NOTE: Separator of the category · origin line — the same as RequestFormatter.CategoryAndSource.
        private const string Separator = "·";

        // [TODO] - Build layout
        public EquipmentCardLayout(CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            var ink = EquipmentStudioConfig.Ink;
            Root = CardBackdrop.Build(out var content);

            var card = CardStyle.Card(scaler, CardWidth);
            content.Add(card);

            // 1–2: name and rank at 12px.
            Name = new TextField();
            NameInput = CardFieldStyle.TextInput(Name, TextLimits.RequestTitle, scaler);
            card.Add(CardStyle.Line(scaler, Name));

            UnlockRank = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, UnlockRank.Field));
            
            Slot = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Slot.Field));
            
            ArmoryLevel = new CardNumber(small,  EquipmentStudioConfig.ArmoryLevelDigits, scaler);
            var armoryLevelLabel = CardStyle.Spaced(CardStyle.Text("ArmoryLevel:", small, ink, scaler), small, false, true, scaler);
            card.Add(CardStyle.Line(scaler, armoryLevelLabel, ArmoryLevel.Field));
            
            Stock = new CardNumber(small,  EquipmentStudioConfig.StockDigits, scaler);
            var stockLabel = CardStyle.Spaced(CardStyle.Text("Stock:", small, ink, scaler), small, false, true, scaler);
            card.Add(CardStyle.Line(scaler, stockLabel, Stock.Field));

            
            // 5–7: gap, description (4 lines of 24 at 8px), gap.
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            Description = new TextField { multiline = true };
            DescriptionInput = CardFieldStyle.TextInput(Description, TextLimits.RequestObjective, scaler);
            card.Add(CardStyle.Line(scaler, Description));
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));

            // 8: reward in gold.
            Price = new CardNumber(small, EquipmentStudioConfig.PriceDigits, scaler);
            var priceLabel = CardStyle.Spaced(CardStyle.Text("Price:", small, ink, scaler), small, false, true, scaler);
            card.Add(CardStyle.Line(scaler, priceLabel, Price.Field, CardStyle.Text("g", small, ink, scaler)));

            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            Icon = new CardPictureBox(new SpriteSource(DataStudioConfig.EquipmentIconsFolder, DataStudioConfig.IconBox), "Equipment icon", scaler);
            card.Add(Icon.Root);
        }

        // The widest line sets the card's content width: name 59, description 77, category · origin 89 (UI px, gutters included).
        public static float ContentWidth => Mathf.Max(TextLimits.RequestTitle.Width,
                                                      Mathf.Max(TextLimits.RequestObjective.Width, TextLimits.RequestMeta.Width));

        // The whole card in UI px, border included — what Fit zoom fits into the view.
        public static float CardWidth => ContentWidth + 2f * (EquipmentStudioConfig.CardPadding + EquipmentStudioConfig.CardBorder);

        // NOTE: Added up from the rows built above rather than measured (measuring would refit after every zoom). Update it
        // when a row is added or removed.
        public static float CardHeight =>
            2f * (EquipmentStudioConfig.CardPadding + EquipmentStudioConfig.CardBorder)
            + 2f * TextFit.LineHeightAt(TextLimits.BaseFontSize) // Name, rank.
            + 3f * TextFit.LineHeightAt(TextLimits.SmallFontSize) // Party, category · origin, reward.
            + 2f * EquipmentStudioConfig.SmallGap
            + TextLimits.RequestObjective.Height
            + EquipmentStudioConfig.ButtonRowGap + CardStyle.ButtonHeight;

        public VisualElement Root { get; }
        public TextField Name { get; }
        public TextField Description { get; }
        public CardDropdown UnlockRank { get; }
        public CardNumber Price { get; }
        public CardDropdown Slot { get; }
        public CardNumber ArmoryLevel { get; }
        // [TODO] - Switch to checkbox
        public CardNumber TwoHanded { get; }
        public CardPictureBox Icon { get; }
        public CardNumber Stock { get; }

        // The text fields' input boxes, which show the edit tints (dropdowns and the number expose their own).
        public VisualElement NameInput { get; }
        public VisualElement DescriptionInput { get; }
    }
}