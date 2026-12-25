// Checks a class draft before saving (problems block saving) and points out what it would change or break in other classes
// (warnings). An upgraded class starts at the rank the class it upgrades from tops out at.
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

        // A missing or odd class sheet, and what saving does to the classes that upgrade from this one.
        public static List<string> Warnings(ClassDraft draft, IReadOnlyList<ClassData> classes)
        {
            List<string> warnings = new();
            SheetFrames.Warn(draft.ClassSheet, "class sheet", AvatarFrame.Size, warnings);
            if (draft.IsNew)
                return warnings;
            
            if (draft.UsableTypes.All(type => EquipmentTypeRules.SlotOf(type) != EquipmentSlot.Weapon))
                warnings.Add("Uses no weapon type yet — its adventurers start without a weapon and never buy one.");
            if (draft.UsableTypes.All(type => EquipmentTypeRules.SlotOf(type) != EquipmentSlot.Armor))
                warnings.Add("Uses no armor type yet — its adventurers start without armor and never buy any.");

            warnings.AddRange(Dependents(draft.Id, classes)
                .Where(other => other.MinRank != draft.MaxRank)
                .Select(other => other.MaxRank > draft.MaxRank
                    ? $"Saving moves {other.DisplayName} (it upgrades from this class) to start at rank {draft.MaxRank}."
                    : $"{other.DisplayName} upgrades from this class but tops out at rank {other.MaxRank} — it can't start at " + $"{draft.MaxRank}; fix its ranks after saving."));
            return warnings;
        }

        // The saved classes that upgrade from this id (directly).
        public static List<ClassData> Dependents(string classId, IReadOnlyList<ClassData> classes) =>
            classes.Where(data => data && !data.IsBaseClass && string.Equals(data.UpgradesFromId, classId, StringComparison.Ordinal))
                   .ToList();

        // Every saved class that upgrades from this one, directly or further down the chain. NOTE: Breadth-first; a loop in bad
        // data stops at classes already seen, and the class itself is never in the result.
        public static HashSet<string> Descendants(string classId, IReadOnlyList<ClassData> classes)
        {
            HashSet<string> found = new(StringComparer.Ordinal);
            Queue<string> next = new();
            next.Enqueue(classId);
            while (next.Count > 0)
            {
                foreach (var child in Dependents(next.Dequeue(), classes))
                {
                    if (found.Add(child.Id))
                        next.Enqueue(child.Id);
                }
            }

            found.Remove(classId);
            return found;
        }

        // Dependents to move when this class saves with this last rank: those not starting there whose own last rank is still
        // above it (the rest can't follow and are flagged on their own card).
        public static List<ClassData> ToRealign(string classId, GuildRank maxRank, IReadOnlyList<ClassData> classes) =>
            Dependents(classId, classes).Where(other => other.MinRank != maxRank && other.MaxRank > maxRank).ToList();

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
            else if (Descendants(id, classes).Contains(from.Id))
                problems.Add($"{from.DisplayName} already upgrades from this class (directly or further down) — that would loop.");
            else if (from.MaxRank != draft.MinRank)
                problems.Add($"Upgrades from {from.DisplayName}, which tops out at rank {from.MaxRank} — this class must start there.");
        }
    }
}