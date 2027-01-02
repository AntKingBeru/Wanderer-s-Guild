// Editor-only settings for the Requests Studio: menu path, storage, game font lookup, ID format, new-request defaults, value
// limits, zoom, card layout, alignment and color.
using UnityEngine;
using UnityEngine.UIElements;
using WanderersGuild.EditorTools.Utilities;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: GameConfig is a scene singleton (no instance in Edit Mode), so the studio's settings live here. Card text sizes
    // come from TextLimits, so the preview and the game share one set of limits.
    public static class RequestStudioConfig
    {
        // The studio's stylesheet (caret and selection color), found by file name anywhere in the project.
        public const string StyleSheetName = "RequestStudio";

        // NOTE: The game font is the one this theme stylesheet's text rule uses (found by file name); the font asset's name is
        // the fallback. Moving either asset doesn't break the studio.
        public const string GameThemeName = "PixelTheme";
        public const string GameFontAssetName = "monogram-sdf";

        // NOTE: The same folder and database the sheet importer wrote, so existing requests open in the studio as they are.
        public static string RequestsFolder => EditorDataPaths.ItemFolder("Requests");
        public static string DatabasePath => EditorDataPaths.DatabasePath("RequestDatabase");

        // Automatic IDs: this prefix + the name with spaces as underscores ("request_Wolves_at_Mill").
        public const string IdPrefix = "request_";

        // New requests (Settlement, not Kingdom: Kingdom/Nobility only appear at Respected reputation).
        public const GuildRank DefaultRank = GuildRank.F;
        public const QuestCategory DefaultCategory = QuestCategory.Combat;
        public const RequestSource DefaultSource = RequestSource.Settlement;
        public const int DefaultReward = 0;
        public const int DefaultDurationDays = 7;

        // Value limits.
        public const int MaxReward = 99999;
        public const int RewardDigits = 5;
        public const int MaxDurationDays = 99;

        // NOTE: RequestData's [Range(1, 7)] — ApplyImport clamps party size to it whatever GameConfig allows.
        public const int MaxPartySize = 7;
        // NOTE: A new request's starting party size by rank (PartySizeRules keeps it within Quest Settings' limits).
        // Index = GuildRank: F, E, D, C, B, A, S, National.
        private static readonly int[] PartySizeByRank = { 2, 2, 3, 3, 4, 4, 5, 5 };

        // Window: list width (px), preview zoom (screen px per UI px; whole numbers only) and the space around the card (px).
        public const float ListWidth = 260f;
        public const int MinZoom = 1;
        public const int MaxZoom = 8;
        public const int DefaultZoom = 3;
        public const float PreviewMargin = 16f;

        // Card layout in UI px. NOTE: RequestCardLayout.CardHeight adds these up — keep it in step with the card's rows.
        public const float CardPadding = 4f;
        public const float CardBorder = 1f;
        public const float SmallGap = 3f;
        public const float ButtonRowGap = 2f;
        public const float ButtonPaddingY = 2f;
        public const float ButtonSpacing = 2f;

        // NOTE: Dropdown arrow size in UI px — one 8px character wide, so it fits the space after a label without moving text.
        public const float DropdownArrowSize = 3f;

        // Alignment: each line centred on the card, text centred inside its box (doesn't change where lines break).
        public const Align LineAlign = Align.Center;
        public const TextAnchor SingleLineTextAlign = TextAnchor.MiddleCenter;
        public const TextAnchor MultiLineTextAlign = TextAnchor.UpperCenter;

        // Color (frame color match PixelTheme.uss).
        public static readonly Color Backdrop = new(0.118f, 0.110f, 0.102f);
        public static readonly Color Paper = new(0.910f, 0.863f, 0.745f);
        public static readonly Color PaperEdge = new(0.376f, 0.314f, 0.227f);

        // NOTE: RequestStudio.uss repeats this color (rgb 52, 40, 30) for the caret and selection — change both together.
        public static readonly Color Ink = new(0.204f, 0.157f, 0.118f);
        public static readonly Color ButtonFill = new(0.149f, 0.118f, 0.086f);
        public static readonly Color ButtonText = new(0.941f, 0.910f, 0.839f);

        // Edit tints, weakest to strongest: empty text field, a dropdown at rest, hovered, focused.
        public static readonly Color EmptyTint = new(0.204f, 0.157f, 0.118f, 0.06f);
        public static readonly Color DropdownFill = new(0.204f, 0.157f, 0.118f, 0.10f);
        public static readonly Color HoverTint = new(0.204f, 0.157f, 0.118f, 0.16f);
        public static readonly Color FocusTint = new(0.204f, 0.157f, 0.118f, 0.22f);
        public static readonly Color OverLimit = new(0.85f, 0.30f, 0.25f);
        
        public static int DefaultPartySize(GuildRank rank) =>
            PartySizeByRank[Mathf.Clamp((int)rank, 0, PartySizeByRank.Length - 1)];
    }
}