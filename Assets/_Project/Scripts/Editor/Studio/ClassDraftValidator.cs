// Checks a class draft before saving (problems block saving) and points out what it would break in other classes (warnings).
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Studio
{
    public static class ClassDraftValidator
    {
        public static List<string> Problems(ClassDraft draft, string id, IReadOnlyList<ClassData> classes)
        {
            List<string> problems = new();

            var name = draft.DisplayName.Trim();
            if (name.Any(char.IsWhiteSpace))
                problems.Add("Name: no spaces.");
            NameLimit.Check(TextLimits.ClassName, name, problems);

            CheckGrowth(draft, problems);

            if (draft.MinRank >= draft.MaxRank)
                problems.Add("Ranks: the first must be below the second.");

            if (draft.Affinity == QuestCategory.Dungeon)
                problems.Add("Affinity: Dungeon can't be an affinity.");
            if (draft.HasSecondAffinity && draft.SecondAffinity == QuestCategory.Dungeon)
                problems.Add("Second affinity: Dungeon can't be an affinity.");
            else if (draft.HasSecondAffinity && draft.SecondAffinity == draft.Affinity)
                problems.Add("The two affinities must differ.");

            CheckUpgrade(draft, id, classes, problems);
            return problems;
        }

        // Classes that upgrade from this one but would no longer start above its last rank.
        public static List<string> Warnings(ClassDraft draft, IReadOnlyList<ClassData> classes) =>
            draft.IsNew
                ? new List<string>()
                : Dependents(draft.Id, classes).Where(other => other.MinRank <= draft.MaxRank)
                    .Select(other => $"{other.DisplayName} upgrades from this class but starts at rank {other.MinRank} — it must start " +
                                     $"above {draft.MaxRank}.").ToList();

        // The saved classes that upgrade from this id.
        public static List<ClassData> Dependents(string classId, IReadOnlyList<ClassData> classes) =>
            classes.Where(data => data && !data.IsBaseClass && string.Equals(data.UpgradesFromId, classId, StringComparison.Ordinal))
                   .ToList();

        public static ClassData Find(string classId, IReadOnlyList<ClassData> classes) =>
            classes.FirstOrDefault(data => data && string.Equals(data.Id, classId, StringComparison.Ordinal));

        // NOTE: The spread must use exactly the class's own points per level (1–9).
        private static void CheckGrowth(ClassDraft draft, List<string> problems)
        {
            var points = draft.GrowthPoints;
            if (points < DataStudioConfig.MinGrowthPoints || points > DataStudioConfig.MaxGrowthPoints)
                problems.Add($"Points per level must be {DataStudioConfig.MinGrowthPoints}–{DataStudioConfig.MaxGrowthPoints}.");

            var growth = draft.Growth;
            if (StatBlock.Order.Any(stat => growth[stat] < 0))
                problems.Add("Growth: no negative points.");
            if (growth.Total != points)
                problems.Add($"Growth uses {growth.Total} of {points} points.");
        }

        private static void CheckUpgrade(ClassDraft draft, string id, IReadOnlyList<ClassData> classes, List<string> problems)
        {
            if (string.IsNullOrEmpty(draft.UpgradesFromId))
                return;

            var from = Find(draft.UpgradesFromId, classes);
            if (from == null)
                problems.Add($"Upgrades from '{draft.UpgradesFromId}', which doesn't exist.");
            else if (string.Equals(from.Id, id, StringComparison.Ordinal))
                problems.Add("A class can't upgrade from itself.");
            else if (from.MaxRank >= draft.MinRank)
                problems.Add($"Upgrades from {from.DisplayName}, which reaches rank {from.MaxRank} — this class must start above it.");
        }
    }
}