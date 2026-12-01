// Checks a class before saving. Problems (block): name over 10 characters, upgrades to missing classes or to itself. Warnings
// (don't): upgrade loops, no base class at rank F, and starting gear that's unknown, not for this class, or clashing.
using System;
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild.EditorTools.Studio
{
    public static class ClassDraftValidator
    {
        public static List<string> Problems(ClassDraft draft, string id, AssetStore<ClassData> classes)
        {
            List<string> problems = new();
            NameLimit.Check(TextLimits.ClassName, draft.DisplayName, problems);

            foreach (var upgrade in draft.Upgrades)
            {
                if (string.Equals(upgrade, id, StringComparison.OrdinalIgnoreCase))
                    problems.Add("A class can't upgrade to itself — untick it.");
                else if (!classes.Exists(upgrade))
                    problems.Add($"Upgrade '{upgrade}' isn't a class any more — untick it.");
            }
            return problems;
        }

        public static List<string> Warnings(ClassDraft draft, string id, ClassUpgradeGraph graph, IReadOnlyList<EquipmentData> equipment)
        {
            List<string> warnings = new();

            var loop = graph.FindLoop(id);
            if (loop != null)
                warnings.Add($"Upgrade loop: {string.Join(" → ", loop)}. Classes in a loop are never base classes, so nobody arrives as them.");

            if (!graph.AnyBaseUnlockedAt(GuildRank.F))
                warnings.Add("No base class unlocks at guild rank F — a new guild would get no arrivals.");

            AddGearWarnings(draft, id, equipment, warnings);
            return warnings;
        }

        // NOTE: Mirrors EquipmentData.CanBeUsedBy (an empty CLASSES list = any class; ids match exactly).
        private static void AddGearWarnings(ClassDraft draft, string id, IReadOnlyList<EquipmentData> equipment, List<string> warnings)
        {
            Dictionary<EquipmentSlot, EquipmentData> bySlot = new();
            EquipmentData twoHanded = null;

            foreach (var itemId in draft.StartingGear)
            {
                var item = Find(equipment, itemId);
                if (!item)
                {
                    warnings.Add($"Starting gear '{itemId}' isn't in the equipment database.");
                    continue;
                }

                if (item.ClassIds.Count > 0 && !Lists(item.ClassIds, id))
                    warnings.Add($"{item.DisplayName} doesn't list this class in its CLASSES (Equipment sheet).");

                if (bySlot.TryGetValue(item.Slot, out var other))
                    warnings.Add($"{other.DisplayName} and {item.DisplayName} both go in the {item.Slot} slot — they can't both be worn.");
                else
                    bySlot[item.Slot] = item;

                if (item.TwoHanded)
                    twoHanded = item;
            }

            if (twoHanded && bySlot.TryGetValue(EquipmentSlot.Offhand, out var offhand))
                warnings.Add($"{twoHanded.DisplayName} is two-handed, so {offhand.DisplayName} (offhand) can't be worn with it.");
        }

        private static EquipmentData Find(IReadOnlyList<EquipmentData> equipment, string itemId) =>
            equipment.FirstOrDefault(item => item && item.Id == itemId);

        private static bool Lists(IReadOnlyList<string> ids, string id) => ids.Any(item => item == id);
    }
}