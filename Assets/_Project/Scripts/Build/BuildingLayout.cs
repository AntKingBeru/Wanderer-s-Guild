// Every room part of the guild by module edge (one per edge) — the source of truth the rooms are worked out from.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class BuildingLayout
    {
        private readonly Dictionary<ModuleEdge, PlacedRoomPart> _byEdge = new();
        private readonly List<ModuleEdge> _scratch = new(4);
        private int _nextId = 1;

        public int Count => _byEdge.Count;
        public IEnumerable<PlacedRoomPart> Parts => _byEdge.Values;

        // NOTE: Goes up on every add/remove — a plan made against an older version must be made again before it's applied.
        public int Version { get; private set; }

        public int NextId => _nextId;
        public PlacedRoomPart GuildDoor { get; private set; }

        public bool TryGet(ModuleEdge edge, out PlacedRoomPart part) => _byEdge.TryGetValue(edge, out part);
        public bool Has(ModuleEdge edge) => _byEdge.ContainsKey(edge);
        public bool Contains(PlacedRoomPart part) => part != null && _byEdge.TryGetValue(part.Edge, out var held) && held == part;

        // Whether any part ends at (or passes through) a vertex.
        public bool TouchesVertex(Vector2Int vertex)
        {
            _scratch.Clear();
            BuildGrid.EdgesAt(vertex, _scratch);
            return _scratch.Any(edge => _byEdge.ContainsKey(edge));
        }

        // Puts a part on a free edge. id ≤ 0 takes the next id (saves pass their own). Null when the edge is taken.
        public PlacedRoomPart Add(RoomPartData data, ModuleEdge edge, long paid, int id = 0)
        {
            if (!data || _byEdge.ContainsKey(edge))
                return null;

            if (id <= 0)
                id = _nextId;
            _nextId = Mathf.Max(_nextId, id + 1);

            var part = new PlacedRoomPart(id, data, edge, paid);
            _byEdge.Add(edge, part);
            if (part.IsGuildEntrance && GuildDoor == null)
                GuildDoor = part;
            Version++;
            return part;
        }

        public bool Remove(PlacedRoomPart part)
        {
            if (!Contains(part))
                return false;

            _byEdge.Remove(part.Edge);
            if (GuildDoor == part)
                GuildDoor = FindGuildDoor();
            Version++;
            return true;
        }
        
        // NOTE: Saves pass their counter so ids of removed parts are never handed out again.
        public void ReserveIds(int nextId) => _nextId = Mathf.Max(_nextId, nextId);

        public void Clear()
        {
            _byEdge.Clear();
            GuildDoor = null;
            _nextId = 1;
            Version++;
        }

        // Removals first, then additions (each new part pays its full cost and takes the next id). False when a removal
        // is missing or an addition's edge is taken — the layout is then half-changed.
        // NOTE: That's why only copies get changes applied (RoomChangeEvaluator); the real layout is swapped for the copy.
        public bool Apply(LayoutChange change)
        {
            if (change == null)
                return false;

            foreach (var part in change.Removals)
                if (!Remove(part))
                    return false;

            foreach (var addition in change.Additions)
                if (Add(addition.Data, addition.Edge, addition.Data != null ? addition.Data.Cost : 0) == null)
                    return false;

            return true;
        }

        // A copy for previews: its own edge map, the same (immutable) part objects, the same version and next id.
        public BuildingLayout Clone()
        {
            var copy = new BuildingLayout { _nextId = _nextId, Version = Version, GuildDoor = GuildDoor };
            foreach (var pair in _byEdge)
                copy._byEdge.Add(pair.Key, pair.Value);
            return copy;
        }

        // NOTE: Only reached when the tracked guild door goes; a second guild door only exists in a broken save.
        private PlacedRoomPart FindGuildDoor() => _byEdge.Values.FirstOrDefault(part => part.IsGuildEntrance);
    }
}