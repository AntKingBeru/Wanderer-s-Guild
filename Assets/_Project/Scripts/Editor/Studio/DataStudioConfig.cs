// Editor-only settings for the Data Studio's card tabs (Classes, Species): asset and sprite folders, ID prefixes, new-class
// defaults, growth points, stat range, sprite sizes, card width and the list column.
using UnityEngine;
using WanderersGuild.EditorTools.Database;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Like RequestStudioConfig — GameConfig has no instance in Edit Mode. Name limits are in TextLimits (ClassName /
    // SpeciesName), shared with the text validator; card colors and spacing come from RequestStudioConfig.
    public static class DataStudioConfig
    {
        public const string MenuPath = "Tools/Wanderer's Guild/Data Studio";

        // NOTE: The folders and databases the classes and species already live in.
        public static string ClassFolder => DatabaseImportConfig.ItemFolder("Classes");
        public static string ClassDatabasePath => DatabaseImportConfig.DatabasePath("ClassDatabase");
        public static string SpeciesFolder => DatabaseImportConfig.ItemFolder("Species");
        public static string SpeciesDatabasePath => DatabaseImportConfig.DatabasePath("SpeciesDatabase");
        public static string EquipmentFolder => DatabaseImportConfig.ItemFolder("Equipment");
        public static string EquipmentDatabasePath => DatabaseImportConfig.DatabasePath("EquipmentDatabase");

        // Picture boxes: the folder each picker lists and the box sizes (UI px). Avatars are two layers — the species' sheet with
        // the class's sheet drawn over it — each in its own folder.
        public const string ClassIconsFolder = "Assets/_Project/Art/2D/UI/Icons/ClassIcons";
        public const string SpeciesSheetFolder = "Assets/_Project/Art/2D/Characters/Species";
        public const string ClassSheetFolder = "Assets/_Project/Art/2D/Characters/Classes";
        public const string EquipmentIconsFolder = "Assets/_Project/Art/2D/Characters/EquipmentIcons";
        public const int IconSize = 16;
        public static Vector2Int IconBox => new(IconSize, IconSize);
        public static readonly Vector2Int FallbackFrameSize = new(48, 52);

        // Automatic IDs: prefix + the name with spaces as underscores ("class_Fighter", "species_Elf").
        public const string ClassIdPrefix = "class_";
        public const string SpeciesIdPrefix = "species_";
        public const string EquipmentIdPrefix = "equipment_";

        // New classes: ranks F to D, good at Combat.
        public const GuildRank DefaultMinRank = GuildRank.F;
        public const GuildRank DefaultMaxRank = GuildRank.D;
        public const QuestCategory DefaultAffinity = QuestCategory.Combat;

        // A class's points per level: a new class's default, and the range (one digit on the card; ClassData's [Range]).
        public const int DefaultGrowthPoints = 3;
        public const int MinGrowthPoints = 1;
        public const int MaxGrowthPoints = 9;

        // Species stat boost range. NOTE: The game raises every final stat to at least 1.
        public const int MinStat = -99;
        public const int MaxStat = 99;
        
        public const int ClassCardChars = 29;
        public const int SpeciesCardChars = 25;

        // Space above a card's sprite box (UI px).
        public const float SpriteGap = 2f;

        // List column width (editor px).
        public const float ListWidth = 240f;

        public static readonly Color FaintText = new(0.6f, 0.6f, 0.6f);
        public static readonly Color OverLimit = new(0.85f, 0.30f, 0.25f);
    }
}