// Stat names for display — short ("STR") and full ("Strength") — and "STR 7  AGI 6  VIT 6" lines, in StatType order.
using System.Text;

namespace WanderersGuild
{
    public static class StatLabels
    {
        public static string Short(StatType stat) => stat switch
        {
            StatType.Strength => "STR",
            StatType.Agility => "AGI",
            StatType.Vitality => "VIT",
            StatType.Intelligence => "INT",
            StatType.Faith => "FAI",
            StatType.Charm => "CHA",
            _ => "?"
        };

        public static string Full(StatType stat) => stat switch
        {
            StatType.Strength => "Strength",
            StatType.Agility => "Agility",
            StatType.Vitality => "Vitality",
            StatType.Intelligence => "Intelligence",
            StatType.Faith => "Faith",
            StatType.Charm => "Charm",
            _ => stat.ToString()
        };

        // "STR 7  AGI 6  VIT 6": <paramref name="count"/> stats from position <paramref name="first"/> of StatBlock.Order.
        public static string Line(StatBlock stats, int first, int count)
        {
            StringBuilder text = new();
            var order = StatBlock.Order;
            var end = System.Math.Min(order.Count, first + count);
            for (var i = System.Math.Max(0, first); i < end; i++)
            {
                if (text.Length > 0)
                    text.Append("  ");
                text.Append(Short(order[i])).Append(' ').Append(stats[order[i]]);
            }
            return text.ToString();
        }
    }
}