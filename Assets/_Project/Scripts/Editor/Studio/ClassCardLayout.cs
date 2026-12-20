// Builds the Classes tab's preview card — name, points per level, growth (two rows of three), ranks, affinities, usable item types,
// upgrades from, icon, class sheet — sized in UI px and centred in the view. ClassCardView binds it to a draft.
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassCardLayout
    {
        private const string AffinitySeparator = "·";

        public ClassCardLayout(CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            var gap = RequestStudioConfig.SmallGap;
            Root = CardBackdrop.Build(out var content);

            var card = CardStyle.Card(scaler, CardWidth);
            content.Add(card);

            // Name (12px), gap.
            Name = new TextField();
            NameInput = CardFieldStyle.TextInput(Name, TextLimits.ClassName, scaler);
            card.Add(CardStyle.Line(scaler, Name));
            card.Add(CardStyle.Gap(gap, scaler));

            // "Points per level 3", then the spread in two rows of three (limits follow the points — ClassCardView); gap.
            GrowthPoints = new CardNumber(small, 1, scaler);
            card.Add(CardStyle.Line(scaler, Word("Points per level", false, true, scaler), GrowthPoints.Field));

            var points = DataStudioConfig.DefaultGrowthPoints;
            Stats = new CardStatGrid(small, 0, points, 1, points, scaler);
            foreach (var row in Stats.Rows)
                card.Add(row);
            card.Add(CardStyle.Gap(gap, scaler));

            // "Ranks F to D", then "Combat · None".
            MinRank = new CardDropdown(small, scaler);
            MaxRank = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Word("Ranks", false, true, scaler), MinRank.Field, Word("to", true, true, scaler),
                                    MaxRank.Field));

            Affinity = new CardDropdown(small, scaler);
            SecondAffinity = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Affinity.Field, Word(AffinitySeparator, true, true, scaler), SecondAffinity.Field));

            // "Armor Light, Heavy", "Weapons Sword, Bow", "Off-hand Shield" — the item types the class can use.
            ArmorTypes = TypeRow("Armor", EquipmentSlot.Armor, card, scaler);
            WeaponTypes = TypeRow("Weapons", EquipmentSlot.Weapon, card, scaler);
            OffhandTypes = TypeRow("Off-hand", EquipmentSlot.Offhand, card, scaler);

            // Double gap, "Upgrades from None", the icon box, then the class sheet box (16×16, its first frame scaled to fit).
            card.Add(CardStyle.Gap(2f * gap, scaler));
            UpgradesFrom = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Word("Upgrades from", false, true, scaler), UpgradesFrom.Field));

            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            Icon = new CardPictureBox(new SpriteSource(DataStudioConfig.ClassIconsFolder, DataStudioConfig.IconBox), "Class icon", scaler);
            card.Add(Icon.Root);

            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            ClassSheet = new CardPictureBox(new SheetFrameSource(DataStudioConfig.ClassSheetFolder, AvatarFrame.Size,
                                                                 DataStudioConfig.IconBox), "Class sheet", scaler);
            card.Add(ClassSheet.Root);
        }

        // The widest line sets the content width: the name box, or the affinity line (DataStudioConfig.ClassCardChars at 8px).
        public static float ContentWidth =>
            Mathf.Max(TextLimits.ClassName.Width,
                      TextLimits.Gutter + DataStudioConfig.ClassCardChars * TextFit.CharAdvanceAt(TextLimits.SmallFontSize));

        public static float CardWidth => ContentWidth + 2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder);

        // NOTE: Added up from the rows built above — update it when a row is added or removed.
        public static float CardHeight =>
            2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder)
            + TextFit.LineHeightAt(TextLimits.BaseFontSize) // Name.
            + 9f * TextFit.LineHeightAt(TextLimits.SmallFontSize) // Points, two growth rows, ranks, affinities, 3 type rows, upgrades.
            + 4f * RequestStudioConfig.SmallGap // Gap, gap, double gap.
            + 2f * (DataStudioConfig.SpriteGap + CardPictureBox.OuterSize(DataStudioConfig.IconBox).y); // Icon, class sheet.

        public static Vector2 CardSize => new(CardWidth, CardHeight);

        public VisualElement Root { get; }
        public TextField Name { get; }
        public VisualElement NameInput { get; }
        public CardNumber GrowthPoints { get; }
        public CardStatGrid Stats { get; }
        public CardDropdown MinRank { get; }
        public CardDropdown MaxRank { get; }
        public CardDropdown Affinity { get; }
        public CardDropdown SecondAffinity { get; }
        public CardTypeChoice ArmorTypes { get; }
        public CardTypeChoice WeaponTypes { get; }
        public CardTypeChoice OffhandTypes { get; }
        public CardDropdown UpgradesFrom { get; }
        public CardPictureBox Icon { get; }
        public CardPictureBox ClassSheet { get; }

        // The three type rows, armor first.
        public IReadOnlyList<CardTypeChoice> TypeRows => new[] { ArmorTypes, WeaponTypes, OffhandTypes };

        // NOTE: The list gets what's left of the line after the word, its space and the arrow's space.
        private static CardTypeChoice TypeRow(string word, EquipmentSlot slot, VisualElement card, CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            CardTypeChoice choice = new(EquipmentTypeRules.OfSlot(slot), DataStudioConfig.ClassCardChars - word.Length - 2, small, scaler);
            card.Add(CardStyle.Line(scaler, Word(word, false, true, scaler), choice.Field));
            return choice;
        }

        // A fixed word on the card with a character of space before and/or after it.
        private static Label Word(string text, bool before, bool after, CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            return CardStyle.Spaced(CardStyle.Text(text, small, RequestStudioConfig.Ink, scaler), small, before, after, scaler);
        }
    }
}