// An adventurer's worn gear: one item per slot (an item in its own slot, or a one-handed weapon in the off-hand), the hands rule,
// the combined stat bonus, and the saved form (ids by slot).
using System;
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public sealed class AdventurerEquipment
    {
        public static readonly int SlotCount = Enum.GetValues(typeof(EquipmentSlot)).Length;
        private readonly EquipmentData[] _slots = new EquipmentData[SlotCount];

        public EquipmentData this[EquipmentSlot slot] => _slots[(int)slot];

        // The sum of every worn item's stats.
        public StatBlock Bonus =>
            _slots.Where(item => item).Aggregate<EquipmentData, StatBlock>(default, (current, item) => current + item.Stats);

        public IEnumerable<EquipmentData> Worn => _slots.Where(item => item);

        // Puts an item in a slot (null clears it). NOTE: Callers check CanHold first (and sell back what it replaces).
        public void Set(EquipmentSlot slot, EquipmentData item) => _slots[(int)slot] = item;

        // NOTE: The item's type must allow the slot, and a two-handed weapon and an off-hand item never share the hands.
        public bool CanHold(EquipmentSlot slot, EquipmentData item)
        {
            if (!item || !item.Fits(slot))
                return false;

            var weapon = this[EquipmentSlot.Weapon];
            return slot switch
            {
                EquipmentSlot.Offhand => !weapon || !weapon.TwoHanded,
                EquipmentSlot.Weapon => !item.TwoHanded || !this[EquipmentSlot.Offhand],
                _ => true
            };
        }

        // Fills every slot from gear listed by slot index (starting gear, a save). NOTE: Slot order puts the weapon first, so the
        // off-hand check sees it. An item that can't sit where it's listed (old save, edited data) is dropped, never moved.
        public void Load(IReadOnlyList<EquipmentData> bySlot)
        {
            Array.Clear(_slots, 0, _slots.Length);
            if (bySlot == null)
                return;

            for (var i = 0; i < SlotCount && i < bySlot.Count; i++)
            {
                var slot = (EquipmentSlot)i;
                if (CanHold(slot, bySlot[i]))
                    _slots[i] = bySlot[i];
            }
        }

        // Item ids by slot index ("" = empty) — the saved form.
        public string[] ToIds()
        {
            var ids = new string[SlotCount];
            for (var i = 0; i < SlotCount; i++)
                ids[i] = _slots[i] ? _slots[i].Id : string.Empty;
            return ids;
        }
    }
}