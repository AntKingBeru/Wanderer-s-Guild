// Item type rules (pure): the slot each type belongs to, which types can be two-handed (Bows always are, Daggers never), and which
// one-handed weapons may also go in the off-hand.
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class EquipmentTypeRules
    {
        // The types of each slot, in enum order
        public static readonly IReadOnlyList<EquipmentType> ArmorTypes = new[]
        {
            EquipmentType.Robes, EquipmentType.LightArmor, EquipmentType.MediumArmor, EquipmentType.HeavyArmor
        };

        public static readonly IReadOnlyList<EquipmentType> WeaponTypes = new[]
        {
            EquipmentType.Sword, EquipmentType.Axe, EquipmentType.Hammer, EquipmentType.Staff, EquipmentType.Mace,
            EquipmentType.Bow, EquipmentType.Dagger
        };

        public static readonly IReadOnlyList<EquipmentType> OffhandTypes = new[]
        {
            EquipmentType.Shield, EquipmentType.Talisman
        };

        public static IReadOnlyList<EquipmentType> OfSlot(EquipmentSlot slot) => slot switch
        {
            EquipmentSlot.Armor => ArmorTypes,
            EquipmentSlot.Weapon => WeaponTypes,
            _ => OffhandTypes
        };
        
        // The slot an item of this type belongs in
        public static EquipmentSlot SlotOf(EquipmentType type) => type switch
        {
            EquipmentType.Robes or EquipmentType.LightArmor or EquipmentType.MediumArmor or EquipmentType.HeavyArmor =>
                EquipmentSlot.Armor,
            EquipmentType.Shield or EquipmentType.Talisman => EquipmentSlot.Offhand,
            _ => EquipmentSlot.Weapon
        };
        
        // Sword, Axe, Hammer, Staff, Mace (variant) and Bow (always)
        public static bool CanBeTwoHanded(EquipmentType type) => type is EquipmentType.Sword or EquipmentType.Axe
            or EquipmentType.Hammer or EquipmentType.Staff or EquipmentType.Mace or EquipmentType.Bow;
        
        // What the item really is - a Bow ignores the flag, a type without a two-handed variant ignores it too.
        public static bool IsTwoHanded(EquipmentType type, bool twoHandedVariant) =>
            type == EquipmentType.Bow || (twoHandedVariant && CanBeTwoHanded(type));
        
        // Offhand items, plus one-handed Swords, Axes, Hammers, Staffs and Daggers
        public static bool FitsOffhand(EquipmentType type, bool twoHanded) =>
            SlotOf(type) == EquipmentSlot.Offhand ||
            (!twoHanded && type is EquipmentType.Sword or EquipmentType.Axe or EquipmentType.Hammer
                or EquipmentType.Dagger);
        
        // Its own slot, or the offhand when it fits there
        public static bool Fits(EquipmentType type, bool twoHanded, EquipmentSlot slot) =>
            slot == SlotOf(type) || (slot == EquipmentSlot.Offhand && FitsOffhand(type, twoHanded));
    }
}