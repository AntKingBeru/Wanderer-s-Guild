// Editor-only settings for the Class and Species studios: menus, where their assets live, ID prefixes, new-class defaults,
// stat range, form layout and colors.
using UnityEngine;
using WanderersGuild.EditorTools.Database;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Like RequestStudioConfig — GameConfig has no instance in Edit Mode, so editor tools keep their settings here. Name
    // limits are in TextLimits (ClassName / SpeciesName), shared with the text validator.
    public static class DataStudioConfig
    {
        public const string ClassMenuPath = "Tools/Wanderer's Guild/Studio/Class Studio";
        public const string SpeciesMenuPath = "Tools/Wanderer's Guild/Studio/Species Studio";

        // NOTE: The folders and databases the sheet importer wrote, so existing classes and species open as they are.
        public static string ClassFolder => DatabaseImportConfig.ItemFolder("Classes");
        public static string ClassDatabasePath => DatabaseImportConfig.DatabasePath("ClassDatabase");
        public static string SpeciesFolder => DatabaseImportConfig.ItemFolder("Species");
        public static string SpeciesDatabasePath => DatabaseImportConfig.DatabasePath("SpeciesDatabase");

        // Equipment still comes from its sheet; the Class Studio only reads it (starting gear choices).
        public static string EquipmentFolder => DatabaseImportConfig.ItemFolder("Equipment");

        // Automatic IDs: prefix + the name with spaces as underscores ("class_Fighter", "species_Wood_Elf").
        public const string ClassIdPrefix = "class_";
        public const string SpeciesIdPrefix = "species_";

        // New classes: unlocked from guild rank F, adventurer rank cap D (the base-class cap in the Classes sheet guide).
        public const GuildRank DefaultUnlockRank = GuildRank.F;
        public const GuildRank DefaultMaxRank = GuildRank.D;

        // Stat entry range. NOTE: Species stats may be negative; the game raises every final stat to at least 1.
        public const int MinStat = -99;
        public const int MaxStat = 99;

        // Layout (editor px).
        public const float ListWidth = 240f;
        public const float FieldLabelWidth = 150f;
        public const float StatLabelWidth = 28f;
        public const float ChoiceWidth = 180f;
        public const float FormPadding = 8f;
        public const float DescriptionHeight = 54f;

        // NOTE: Width of the "7/10" counter beside a limited name field.
        public const float UsageWidth = 48f;

        public static readonly Color FaintText = new(0.6f, 0.6f, 0.6f);
        public static readonly Color OverLimit = new(0.85f, 0.30f, 0.25f);
    }
}