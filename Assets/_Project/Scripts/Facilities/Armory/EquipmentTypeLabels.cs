// Item type names for display: full ("Light Armor") and short for tight card lines ("Light").
namespace WanderersGuild
{
    public static class EquipmentTypeLabels
    {
        public static string Full(EquipmentType type) => type switch
        {
            EquipmentType.LightArmor => "Light Armor",
            EquipmentType.MediumArmor => "Medium Armor",
            EquipmentType.HeavyArmor => "Heavy Armor",
            _ => type.ToString()
        };
        
        // NOTE: The armor row already says "Armor"
        public static string Short(EquipmentType type) => type switch
        {
            EquipmentType.LightArmor => "Light",
            EquipmentType.MediumArmor => "Medium",
            EquipmentType.HeavyArmor => "Heavy",
            _ => type.ToString()
        };
    }
}