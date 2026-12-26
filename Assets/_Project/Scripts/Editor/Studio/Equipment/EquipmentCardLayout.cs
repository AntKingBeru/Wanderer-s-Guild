// Builds the preview card in the request's order — name, rank, party size, category · origin, gap, description, gap, reward,
// Accept / Decline / Close — sized from TextLimits and centred in the view. RequestCardView binds the fields.

using System.Collections.Generic;
using Unity.VisualScripting.YamlDotNet.Core.Events;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class EquipmentCardLayout
    {
        // NOTE: Separator of stats
        private const string Separator = "|";
        private const int StatDigits = 3;
        
        public EquipmentCardLayout(CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            var ink = EquipmentStudioConfig.Ink;
            Root = CardBackdrop.Build(out var content);

            var card = CardStyle.Card(scaler, CardWidth);
            content.Add(card);

            MaxBudget = new CardNumber(small, 3, scaler);
            UsedBudget = new CardNumber(small, 3, scaler);
            List<VisualElement> budgetRow = new();
            budgetRow.Add(UsedBudget.Field);
            budgetRow.Add(Label("/", false, small, scaler, true));
            budgetRow.Add(MaxBudget.Field);
            card.Add(CardStyle.Line(scaler, budgetRow.ToArray()));
            
            
            Name = new TextField();
            NameInput = CardFieldStyle.TextInput(Name, TextLimits.EquipmentName, scaler);
            card.Add(CardStyle.Line(scaler, Name));
            
            // First row
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            Stats = new CardStatGrid(small, DataStudioConfig.MinStat, DataStudioConfig.MaxStat, StatDigits, 0, scaler, "+", "|");
            foreach (var row in Stats.Rows)
                card.Add(row);
            
            card.Add(CardStyle.Gap(EquipmentStudioConfig.MediumGap, scaler));
            
            Type = new CardDropdown(small, scaler);
            List<VisualElement> typeRow = new();
            typeRow.Add(Label("Type", false, small, scaler, true));
            typeRow.Add(SeparatorLabel(Separator, small, scaler));
            typeRow.Add(CardStyle.Line(scaler, Type.Field));
            card.Add(CardStyle.Line(scaler, typeRow.ToArray()));
            
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            
            // Two handed
            TwoHanded = new Toggle();
            TwoHandedLabel = Label("Two Handed", false, small, scaler, true);
            List<VisualElement> twoHandedRow = new();
            TwoHanded.style.translate = new StyleTranslate(new Translate(-5, 6));
            TwoHanded.SetEnabled(false);
            twoHandedRow.Add(TwoHanded);
            twoHandedRow.Add(TwoHandedLabel);
            card.Add(CardStyle.Line(scaler, twoHandedRow.ToArray()));
            
            TwoHanded.style.display = DisplayStyle.None;
            TwoHandedLabel.style.display = DisplayStyle.None;
            
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            
            // Unlock rank
            Rank = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Rank.Field));
            
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            
            // Icon
            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            Icon = new CardPictureBox(new SpriteSource(DataStudioConfig.EquipmentIconsFolder, DataStudioConfig.IconBox), "Equipment icon", scaler);
            card.Add(Icon.Root);
            
            card.Add(CardStyle.Gap(EquipmentStudioConfig.SmallGap, scaler));
            
            // Price
            Price = new CardNumber(small, EquipmentStudioConfig.PriceDigits, scaler);
            var priceLabel = CardStyle.Spaced(CardStyle.Text("Price:", small, ink, scaler), small, false, true, scaler);
            card.Add(CardStyle.Line(scaler, priceLabel, Price.Field, CardStyle.Text("g", small, ink, scaler)));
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
        
        public static Vector2 CardSize => new(CardWidth, CardHeight);

        public VisualElement Root { get; }
        public TextField Name { get; }
        public CardPictureBox Icon { get; }
        public CardDropdown Type { get; }
        public Toggle TwoHanded { get; }
        public CardStatGrid Stats { get; }
        public CardNumber Price { get; }
        public CardDropdown Rank { get; }
        public Label TwoHandedLabel { get; }
        public CardNumber MaxBudget { get; }
        
        public CardNumber UsedBudget { get; }
        
        

        // The text fields' input boxes, which show the edit tints (dropdowns and the number expose their own).
        public VisualElement NameInput { get; }
        
        private static Label Label(string text, bool notFirst, float fontSize, CardScaler scaler, bool attachToNext = false)
        {
            var label = CardStyle.Text(text, fontSize, EquipmentStudioConfig.Ink, scaler);
            scaler.Add(zoom =>
            {
                var space = TextFit.CharAdvanceAt(fontSize) * zoom;
                label.style.marginLeft = notFirst ? 2f * space : 0f;
                label.style.marginRight = attachToNext ? 0f : space;
            });
            return label;
        }
        
        private static Label SeparatorLabel(string text, float fontSize, CardScaler scaler)
        {
            var label = CardStyle.Text(text, fontSize, EquipmentStudioConfig.Ink, scaler);
            scaler.Add(zoom =>
            {
                var space = TextFit.CharAdvanceAt(fontSize) * zoom;
                label.style.marginLeft = space;
                label.style.marginRight = space - 7f;
            });
            return label;
        }
    }
}