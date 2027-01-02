// Where each piece of GameConfig.cs goes: its #region picks the group folder under Core/Config (sections, plain classes) or
// the Structs file of that region (structs).
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigSplitRules
    {
        public const string GameConfigPath = "Assets/_Project/Scripts/Core/GameConfig.cs";
        public const string ConfigFolder = "Assets/_Project/Scripts/Core/Config";
        public const string StructsFolder = "Assets/_Project/Scripts/Core/Structs";
        public const string DataFolder = "Assets/_Project/Data/Config";
        public const string BaseClass = "ConfigSection";

        // NOTE: Region → group folder. "" = the Config root. A region missing here gets a folder of its own name.
        private static readonly Dictionary<string, string> Groups = new()
        {
            ["Scene Management"] = "App", ["Transitions"] = "App", ["Tweening"] = "App", ["Input"] = "App",
            ["Settings"] = "App", ["Save Slots"] = "App", ["Saving"] = "App", ["UI"] = "App", ["Audio"] = "App",
            ["Platform"] = "App",
            ["Bootstrap"] = "Front", ["Main Menu"] = "Front", ["Intro"] = "Front",
            ["Guild"] = "Guild",
            ["Time"] = "Time", ["Lighting"] = "Time",
            ["Quests"] = "Quests", ["Risks"] = "Quests", ["Quest Recall"] = "Quests",
            ["Adventurers"] = "Adventurers", ["Parties"] = "Adventurers", ["Advancement"] = "Adventurers",
            ["Satisfaction"] = "Adventurers",
            ["World"] = "World", ["Doors"] = "World", ["Interior"] = "World", ["Speech"] = "World",
            ["Attention Markers"] = "World", ["Processions"] = "World", ["Navigation"] = "World",
            ["Avatar Bob"] = "World", ["Avatar Sidestep"] = "World", ["Avatars"] = "World",
            ["Build"] = "Build",
            ["Equipment"] = "Equipment",
            ["Log Book"] = "LogBook",
            ["Text Limits"] = string.Empty
        };

        public static string GroupOf(string region) =>
            Groups.TryGetValue(region ?? string.Empty, out var group) ? group : FileSafe(region);

        // "Assets/.../Core/Config/Build/BuildSettings.cs" (or the root for the "" group).
        public static string ScriptPath(string region, string typeName)
        {
            var group = GroupOf(region);
            return group.Length == 0 ? $"{ConfigFolder}/{typeName}.cs" : $"{ConfigFolder}/{group}/{typeName}.cs";
        }

        public static string StructsPath(string region) => $"{StructsFolder}/Structs.{FileSafe(region)}.cs";

        // "Build" → "Data/Config/Build"; "" → "Data/Config".
        public static string DataPath(string region)
        {
            var group = GroupOf(region);
            return group.Length == 0 ? DataFolder : $"{DataFolder}/{group}";
        }

        // NOTE: Letters and digits only, like C1's region splitter ("Log Book" → "LogBook").
        public static string FileSafe(string text)
        {
            var name = new StringBuilder();
            foreach (var c in (text ?? string.Empty).Where(char.IsLetterOrDigit))
            {
                name.Append(c);
            }
            return name.Length > 0 ? name.ToString() : "Misc";
        }
    }
}