// The armory's units per item (pure state): take one, top up to the armory's capacity per item, clear, save/restore.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ArmoryStock
    {
        private readonly Dictionary<EquipmentData, int> _units = new();
        private int _capacity = 1;

        // Units of each item the armory holds at most. NOTE: Set from GameConfig before Restore (which clamps to it); the build
        // system will decide it later.
        public int Capacity
        {
            get => _capacity;
            set => _capacity = Mathf.Max(1, value);
        }

        public int Units(EquipmentData item) => item && _units.TryGetValue(item, out var units) ? units : 0;

        // Units needed to fill the item up (0 if full).
        public int Missing(EquipmentData item) => Mathf.Max(0, _capacity - Units(item));

        // Takes one unit. False (nothing taken) if sold out.
        public bool TryTake(EquipmentData item)
        {
            var units = Units(item);
            if (units <= 0)
                return false;

            _units[item] = units - 1;
            return true;
        }

        // Adds units, never past the capacity.
        public void Add(EquipmentData item, int units)
        {
            if (!item || units <= 0)
                return;
            _units[item] = Mathf.Min(_capacity, Units(item) + units);
        }

        public void Clear() => _units.Clear();

        public List<SavedStockItem> ToSaved() =>
            (from pair in _units where pair.Value > 0 select new SavedStockItem(pair.Key.Id, pair.Value)).ToList();

        // NOTE: Unknown ids (deleted items) are dropped with a warning; units are clamped to the capacity.
        public void Restore(IReadOnlyList<SavedStockItem> saved, IReadOnlyDictionary<string, EquipmentData> lookup)
        {
            _units.Clear();
            foreach (var entry in saved)
            {
                if (string.IsNullOrEmpty(entry.ItemId) || !lookup.TryGetValue(entry.ItemId, out var item))
                {
                    Debug.LogWarning($"[ArmoryStock] Saved stock of unknown item '{entry.ItemId}'; dropped.");
                    continue;
                }
                Add(item, entry.Units);
            }
        }
    }
}