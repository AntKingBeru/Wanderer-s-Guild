// Plans the config split from GameConfig.cs: each section to its own ConfigSection script, plain classes alongside, structs
// into their Structs file, and GameConfig.cs cut down to its class. Text only — reading existing files goes through a callback.
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigSplitPlanner
    {
        private const string GameConfigName = "GameConfig";

        /// <param name="source"></param>
        /// <param name="sectionNames">The section type names from the export manifest (short names).</param>
        /// <param name="readExisting">A project file's text, or null when it doesn't exist.</param>
        public static ConfigSplitPlan Build(ConfigSource source, ISet<string> sectionNames, Func<string, string> readExisting)
        {
            var plan = new ConfigSplitPlan();
            var found = new HashSet<string>();
            ConfigSourceBlock gameConfig = null;

            foreach (var block in source.Blocks)
            {
                if (block.Name == GameConfigName && block.Keyword == "class")
                {
                    gameConfig = block;
                    continue;
                }

                switch (block.Keyword)
                {
                    case "struct":
                        PlanStruct(plan, source, block, readExisting);
                        break;
                    case "class":
                        if (PlanClass(plan, source, block, sectionNames, readExisting) && sectionNames.Contains(block.Name))
                            found.Add(block.Name);
                        break;
                    default:
                        plan.Problems.Add($"{block.Keyword} {block.Name} is in GameConfig.cs — enums go in Enums.cs, interfaces in Interfaces/.");
                        break;
                }
            }

            foreach (var name in sectionNames.Where(name => !found.Contains(name)))
                plan.Problems.Add($"Section {name} (in sections.txt) wasn't found as a class in GameConfig.cs.");

            if (gameConfig == null)
                plan.Problems.Add("The GameConfig class wasn't found.");
            else
            {
                plan.Files[ConfigSplitRules.GameConfigPath] = ConfigFileComposer.GameConfigOnly(source, gameConfig, sectionNames, out var fields);
                if (fields != sectionNames.Count)
                    plan.Notes.Add($"GameConfig: {fields} section fields lost their '= new()' (expected {sectionNames.Count}) — " +
                                   "harmless, the new GameConfig.cs replaces it.");
            }

            plan.Sections = found.Count;
            return plan;
        }

        private static bool PlanClass(ConfigSplitPlan plan, ConfigSource source, ConfigSourceBlock block, ISet<string> sectionNames,
                                      Func<string, string> readExisting)
        {
            var path = ConfigSplitRules.ScriptPath(block.Region, block.Name);
            if (plan.Files.ContainsKey(path) || readExisting(path) != null)
            {
                plan.Problems.Add($"{path} already exists (or two types make it).");
                return false;
            }

            if (!sectionNames.Contains(block.Name))
            {
                plan.Files[path] = ConfigFileComposer.Plain(source, block);
                plan.Notes.Add($"{block.Name} moves as it is → {path}");
                return true;
            }

            if (block.IsStatic)
            {
                plan.Problems.Add($"Section {block.Name} is static — it can't become an asset.");
                return false;
            }

            var text = ConfigFileComposer.Section(source, block, plan.Problems);
            if (text == null)
                return false;
            plan.Files[path] = text;
            return true;
        }

        private static void PlanStruct(ConfigSplitPlan plan, ConfigSource source, ConfigSourceBlock block, Func<string, string> readExisting)
        {
            var path = ConfigSplitRules.StructsPath(block.Region);
            var existing = plan.Files.TryGetValue(path, out var planned) ? planned : readExisting(path);

            var text = existing == null
                ? ConfigFileComposer.NewStructsFile(source, block)
                : ConfigFileComposer.AddStruct(existing, source, block, plan.Problems);
            if (text == null)
                return;

            plan.Files[path] = text;
            plan.Notes.Add($"struct {block.Name} → {path}");
        }
    }
}