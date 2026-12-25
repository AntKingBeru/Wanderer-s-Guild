// Display strings for the armory screen: title, row info, units, item details (slot, users, stats) and the restocking footer.
using System.Text;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class ArmoryFormatter
    {
        public static string Title(int tier) => tier > 0 ? $"Armory · Tier {tier}" : "Armory";

        // "Weapon · 7g".
        public static string RowInfo(EquipmentData item) => $"{item.Slot} · {item.Price:N0}g";

        public static string Units(int units, int max) => $"{units}/{max}";

        // "Sword · Two-handed", "Dagger · Either hand", "Shield · Off-hand", "Light Armor".
        public static string Slot(EquipmentData item)
        {
            var type = EquipmentTypeLabels.Full(item.Type);
            if (item.TwoHanded)
                return $"{type} · Two-handed";

            return item.Slot switch
            {
                EquipmentSlot.Weapon => item.FitsOffhand ? $"{type} · Either hand" : type,
                EquipmentSlot.Offhand => $"{type} · Off-hand",
                _ => type
            };
        }

        // "For: Archer, Fighter" — every class that uses the item's type — or "For: no class yet".
        public static string Users(EquipmentData item, IReadOnlyDictionary<string, ClassData> classes)
        {
            var users = classes.Values.Where(item.CanBeUsedBy).Select(data => data.DisplayName)
                .OrderBy(name => name, System.StringComparer.OrdinalIgnoreCase).ToList();
            return users.Count == 0 ? "For: no class yet" : $"For: {string.Join(", ", users)}";
        }

        // "STR +2  VIT +1" (non-zero bonuses only), or "No stat bonus".
        public static string Stats(StatBlock stats)
        {
            StringBuilder text = new();
            foreach (var stat in StatBlock.Order)
                Append(text, StatLabels.Short(stat), stats[stat]);
            return text.Length > 0 ? text.ToString() : "No stat bonus";
        }

        public static string Price(EquipmentData item) => $"Price: {item.Price:N0}g";

        public static string InStock(int units, int max) => $"In stock: {units} / {max}";

        // "Next restock 06:00 (in 5h) · 14g", or "Fully stocked".
        public static string Footer(long fullCost, long minutesUntilDawn, int dawnHour) =>
            fullCost <= 0
                ? "Fully stocked"
                : $"Next restock {dawnHour:00}:00 (in {RequestFormatter.TimeLeft(minutesUntilDawn)}) · {fullCost:N0}g";

        private static void Append(StringBuilder text, string label, int value)
        {
            if (value == 0)
                return;
            if (text.Length > 0)
                text.Append("  ");
            text.Append(label).Append(value > 0 ? " +" : " ").Append(value);
        }
    }
}