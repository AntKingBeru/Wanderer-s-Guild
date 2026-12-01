// What else uses a class, so deleting it can warn and tidy up: classes that upgrade to it (cleaned on delete), equipment that
// lists it in CLASSES (the Equipment sheet), and the GameConfig prefab (Starting Party).
using System;
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassReferences
    {
        private ClassReferences(List<ClassData> upgradingFrom, List<EquipmentData> equipment, bool inGameConfig)
        {
            UpgradingFrom = upgradingFrom;
            Equipment = equipment;
            InGameConfig = inGameConfig;
        }

        public IReadOnlyList<ClassData> UpgradingFrom { get; }
        public IReadOnlyList<EquipmentData> Equipment { get; }
        public bool InGameConfig { get; }

        public static ClassReferences Find(ClassData target, IReadOnlyList<ClassData> classes, IReadOnlyList<EquipmentData> equipment)
        {
            List<ClassData> upgradingFrom = classes.Where(data => data && data != target)
                .Where(data => data.AdvancesToIds.Any(upgrade => string.Equals(upgrade, target.name, StringComparison.OrdinalIgnoreCase))).ToList();

            List<EquipmentData> listing = equipment.Where(item => item)
                .Where(item => item.ClassIds.Any(classId => classId == target.name)).ToList();

            return new ClassReferences(upgradingFrom, listing, GameConfigReferences.References(target));
        }

        // The delete prompt's lines, one per kind of reference.
        public string Describe()
        {
            List<string> lines = new();
            if (UpgradingFrom.Count > 0)
                lines.Add($"• It's removed from the upgrades of: {Names(UpgradingFrom)}.");
            if (Equipment.Count > 0)
                lines.Add($"• Equipment that lists it in CLASSES (fix in the Equipment sheet): {Names(Equipment)}.");
            if (InGameConfig)
                lines.Add("• The GameConfig prefab uses it (e.g. Starting Party) — reassign it there.");
            lines.Add("• Saved adventurers of this class can't be loaded and are dropped.");
            return string.Join("\n", lines);
        }

        private static string Names(IReadOnlyList<ClassData> classes)
        {
            List<string> names = classes.Select(data => data.DisplayName).ToList();
            return string.Join(", ", names);
        }

        private static string Names(IReadOnlyList<EquipmentData> items)
        {
            List<string> names = items.Select(item => item.DisplayName).ToList();
            return string.Join(", ", names);
        }
    }
}