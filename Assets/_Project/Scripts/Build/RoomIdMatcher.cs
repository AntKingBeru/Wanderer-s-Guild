// Gives a fresh map's rooms the ids of the rooms they overlap most in the previous map, so splits and merges keep ids.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomIdMatcher
    {
        // previousOwners: module → previous room id (RoomMap.OwnerIds of the live map, or a save's room anchors).
        // nextId: the first id not used yet. Sets every room's ID and the map's NextRoomId.
        // NOTE: Greedy by overlap — biggest overlap first; ties go to the lower old id, then the lower room index, so the
        // same layout always gets the same ids. Each old id goes to one room; the rest get new ids in room order.
        public static void Assign(RoomMap map, IReadOnlyDictionary<Vector2Int, int> previousOwners, int nextId)
        {
            var candidates = new List<(int count, int oldId, int room)>();
            var counts = new Dictionary<int, int>();

            foreach (var room in map.Rooms)
            {
                counts.Clear();
                if (previousOwners != null)
                    foreach (var module in room.Modules)
                        if (previousOwners.TryGetValue(module, out var oldId) && oldId > 0)
                            counts[oldId] = counts.TryGetValue(oldId, out var n) ? n + 1 : 1;

                candidates.AddRange(counts.Select(pair => (pair.Value, pair.Key, room.Index)));
            }

            candidates.Sort((a, b) =>
                a.count != b.count ? b.count.CompareTo(a.count) :
                a.oldId != b.oldId ? a.oldId.CompareTo(b.oldId) :
                a.room.CompareTo(b.room));

            var usedIds = new HashSet<int>();
            var highest = 0;
            foreach (var room in map.Rooms)
                room.Id = 0;

            foreach (var candidate in candidates)
            {
                var room = map.Rooms[candidate.room];
                if (room.Id != 0 || !usedIds.Add(candidate.oldId))
                    continue;
                room.Id = candidate.oldId;
                highest = Mathf.Max(highest, candidate.oldId);
            }

            // NOTE: Never below an id already handed out, even if the caller's counter lags (a damaged save).
            nextId = Mathf.Max(Mathf.Max(nextId, 1), highest + 1);
            foreach (var room in map.Rooms)
                if (room.Id == 0)
                    room.Id = nextId++;

            map.NextRoomId = nextId;
        }
    }
}