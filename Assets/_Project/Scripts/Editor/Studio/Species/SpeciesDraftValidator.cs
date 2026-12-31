// Checks a species draft before saving (problems block saving) and points out what's missing or odd (warnings).
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild.EditorTools.Studio
{
    public static class SpeciesDraftValidator
    {
        public static List<string> Problems(SpeciesDraft draft)
        {
            List<string> problems = new();
            NameLimit.Check(TextLimits.SpeciesName, draft.DisplayName.Trim(), problems);

            var boost = draft.StatBoost;
            if (StatBlock.Order.Any(stat => boost[stat] < DataStudioConfig.MinStat || boost[stat] > DataStudioConfig.MaxStat))
                problems.Add($"Stat boosts must be {DataStudioConfig.MinStat} to {DataStudioConfig.MaxStat}.");

            if (draft.Affinity == QuestCategory.Dungeon)
                problems.Add("Affinity: Dungeon can't be an affinity.");
            return problems;
        }

        // NOTE: The sheet can be added later, so it never blocks saving — but one the avatars couldn't use is pointed out.
        public static List<string> Warnings(SpeciesDraft draft)
        {
            List<string> warnings = new();
            SheetFrames.Warn(draft.BaseSheet, "base sheet", AvatarFrame.Size, warnings);
            return warnings;
        }
    }
}