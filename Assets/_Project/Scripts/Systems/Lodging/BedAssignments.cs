// Who sleeps in which bed: one adventurer per bed, one bed per adventurer, both ways looked up at once.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public sealed class BedAssignments
    {
        private readonly Dictionary<int, int> _bedOf = new(); // adventurer id → bed (item) id
        private readonly Dictionary<int, int> _sleeperOf = new(); // bed id → adventurer id

        public int Count => _bedOf.Count;

        // Their bed's item id; 0 = no bed.
        public int BedOf(int adventurerId) => _bedOf.GetValueOrDefault(adventurerId, 0);

        // Who sleeps in this bed; 0 = free.
        public int SleeperOf(int bedId) => _sleeperOf.GetValueOrDefault(bedId, 0);

        public bool IsTaken(int bedId) => _sleeperOf.ContainsKey(bedId);

        // NOTE: Takes them out of any bed they had first, and whoever slept in this bed out of it.
        public void Assign(int adventurerId, int bedId)
        {
            Release(adventurerId);
            var previous = SleeperOf(bedId);
            if (previous != 0)
                Release(previous);
            _bedOf[adventurerId] = bedId;
            _sleeperOf[bedId] = adventurerId;
        }

        // Frees their bed. False if they had none.
        public bool Release(int adventurerId)
        {
            if (!_bedOf.Remove(adventurerId, out var bed))
                return false;
            _sleeperOf.Remove(bed);
            return true;
        }

        // Frees a bed (it's gone). The sleeper's id, or 0 if it was free.
        public int ReleaseBed(int bedId)
        {
            var sleeper = SleeperOf(bedId);
            if (sleeper != 0)
                Release(sleeper);
            return sleeper;
        }

        public List<SavedBed> ToSaved()
        {
            var saved = new List<SavedBed>(_bedOf.Count);
            saved.AddRange(_bedOf.Select(pair => new SavedBed(pair.Key, pair.Value)));
            return saved;
        }
    }
}