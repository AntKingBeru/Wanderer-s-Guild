// Every item placed in the guild, by id — the source of truth for room stations, furniture, decorations and lights.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Like BuildingLayout, only copies get changes applied (ItemPlanner); the owner swaps the copy in.
    public sealed class ItemLayout
    {
        private readonly Dictionary<int, PlacedItem> _byId = new();
        private int _nextId = 1;

        public int Count => _byId.Count;
        public IEnumerable<PlacedItem> Items => _byId.Values;
        public int NextId => _nextId;

        // NOTE: Goes up on every add, move, rank-up and removal — a plan made against an older version is made again.
        public int Version { get; private set; }

        public bool TryGet(int id, out PlacedItem item) => _byId.TryGetValue(id, out item);

        // id ≤ 0 takes the next id (saves pass their own); rank null = the unlock rank. Null when the id is taken or there's
        // no item type.
        public PlacedItem Add(PlaceableData data, ItemPlacement placement, long paid, int id = 0, GuildRank? rank = null)
        {
            if (!data)
                return null;
            if (id <= 0)
                id = _nextId;
            if (_byId.ContainsKey(id))
                return null;

            _nextId = Mathf.Max(_nextId, id + 1);
            var item = new PlacedItem(id, data, placement, paid, rank);
            _byId.Add(id, item);
            Version++;
            return item;
        }

        // Same item (id, type, rank, what was paid), new place. Null when it isn't here.
        public PlacedItem Move(int id, ItemPlacement placement)
        {
            if (!_byId.TryGetValue(id, out var item))
                return null;
            item = item.MovedTo(placement);
            _byId[id] = item;
            Version++;
            return item;
        }

        // Same item, one rank higher, its rank-up cost added to what was paid. Null when it isn't here.
        public PlacedItem RankUp(int id, GuildRank rank, long cost)
        {
            if (!_byId.TryGetValue(id, out var item))
                return null;
            item = item.RankedUp(rank, cost);
            _byId[id] = item;
            Version++;
            return item;
        }

        public bool Remove(int id)
        {
            if (!_byId.Remove(id))
                return false;
            Version++;
            return true;
        }

        // Whether any item stands on top of this one.
        public bool HasItemsOn(int hostId) => _byId.Values.Any(item => item.Placement.Surface == ItemSurface.OnItem && item.Placement.HostId == hostId);

        // NOTE: Saves pass their counter so ids of removed items are never handed out again.
        public void ReserveIds(int nextId) => _nextId = Mathf.Max(_nextId, nextId);

        // A copy for previews: its own map, the same (immutable) items, the same version and next id.
        public ItemLayout Clone()
        {
            var copy = new ItemLayout { _nextId = _nextId, Version = Version };
            foreach (var pair in _byId)
                copy._byId.Add(pair.Key, pair.Value);
            return copy;
        }
    }
}