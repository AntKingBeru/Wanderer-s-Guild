// Builds the Species tab's preview card — name, stat boost (two rows of three), affinity, the base sheet's first frame, the icon —
// sized in UI px and centred in the view. SpeciesCardView binds it to a draft.
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpeciesCardLayout
    {
        // NOTE: "-99" — the widest a boost can be typed.
        private const int StatDigits = 3;

        public SpeciesCardLayout(CardScaler scaler)
        {
            var small = TextLimits.SmallFontSize;
            Root = CardBackdrop.Build(out var content);

            var card = CardStyle.Card(scaler, CardWidth);
            content.Add(card);

            // Name (12px), then — no gaps — the boost rows and the affinity.
            Name = new TextField();
            NameInput = CardFieldStyle.TextInput(Name, TextLimits.SpeciesName, scaler);
            card.Add(CardStyle.Line(scaler, Name));

            Stats = new CardStatGrid(small, DataStudioConfig.MinStat, DataStudioConfig.MaxStat, StatDigits, 0, scaler);
            foreach (var row in Stats.Rows)
                card.Add(row);

            Affinity = new CardDropdown(small, scaler);
            card.Add(CardStyle.Line(scaler, Affinity.Field));

            // The base sheet (one frame), then the icon.
            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            BaseSheet = new CardPictureBox(new SheetFrameSource(DataStudioConfig.AvatarSheetFolder, AvatarFrame.Size),
                                           "Base sheet", scaler);
            card.Add(BaseSheet.Root);

            card.Add(CardStyle.Gap(DataStudioConfig.SpriteGap, scaler));
            Icon = new CardPictureBox(new SpriteSource(DataStudioConfig.IconFolder, DataStudioConfig.IconBox), "Species icon", scaler);
            card.Add(Icon.Root);
        }

        // The widest of: the name box, a boost row (DataStudioConfig.SpeciesCardChars at 8px), the frame box.
        public static float ContentWidth =>
            Mathf.Max(Mathf.Max(TextLimits.SpeciesName.Width,
                                TextLimits.Gutter + DataStudioConfig.SpeciesCardChars * TextFit.CharAdvanceAt(TextLimits.SmallFontSize)),
                      CardPictureBox.OuterSize(AvatarFrame.Size).x);

        public static float CardWidth => ContentWidth + 2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder);

        // NOTE: Added up from the rows built above — update it when a row is added or removed.
        public static float CardHeight =>
            2f * (RequestStudioConfig.CardPadding + RequestStudioConfig.CardBorder)
            + TextFit.LineHeightAt(TextLimits.BaseFontSize) // Name.
            + 3f * TextFit.LineHeightAt(TextLimits.SmallFontSize) // Two boost rows, affinity.
            + 2f * DataStudioConfig.SpriteGap
            + CardPictureBox.OuterSize(AvatarFrame.Size).y
            + CardPictureBox.OuterSize(DataStudioConfig.IconBox).y;

        public static Vector2 CardSize => new(CardWidth, CardHeight);

        public VisualElement Root { get; }
        public TextField Name { get; }
        public VisualElement NameInput { get; }
        public CardStatGrid Stats { get; }
        public CardDropdown Affinity { get; }
        public CardPictureBox BaseSheet { get; }
        public CardPictureBox Icon { get; }
    }
}