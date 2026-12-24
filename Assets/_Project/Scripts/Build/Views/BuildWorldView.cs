// Keeps the world's build pieces (room parts, floor tiles, pillars) in step with a layout and its rooms — shared by the
// game (BuildWorldPresenter) and the design scene's preview.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class BuildWorldView
    {
        private readonly PieceSpawner _spawner;
        private readonly Transform _partsParent;
        private readonly Transform _floorsParent;
        private readonly Transform _pillarsParent;
        private readonly Dictionary<int, PlacedRoomPart> _partsById = new();

        public BuildWorldView(BuildWorldSpace space, BuildViewSettings settings, Transform partsParent, Transform floorsParent,
            Transform pillarsParent)
        {
            Space = space;
            _spawner = new PieceSpawner(space, settings);
            _partsParent = partsParent;
            _floorsParent = floorsParent;
            _pillarsParent = pillarsParent;
        }

        public BuildWorldSpace Space { get; }
        public PieceViewSet<int> Parts { get; } = new();
        public PieceViewSet<Vector2Int> Floors { get; } = new();
        public PieceViewSet<Vector2Int> Pillars { get; } = new();

        // NOTE: Parts are keyed by id — a replaced part (new id) gets a fresh object; untouched parts keep theirs.
        public void Sync(BuildingLayout layout, RoomMap map, bool withParts = true)
        {
            if (withParts)
            {
                _partsById.Clear();
                foreach (var part in layout.Parts)
                    _partsById[part.Id] = part;
                Parts.Sync(_partsById.Keys, id => _spawner.SpawnPart(_partsById[id], map, _partsParent));
            }

            Floors.Sync(BuildPieceLayout.FloorModules(map), module => _spawner.SpawnFloor(module, _floorsParent));
            Pillars.Sync(BuildPieceLayout.PillarVertices(layout), vertex => _spawner.SpawnPillar(vertex, _pillarsParent));
        }

        public void Clear()
        {
            Parts.Clear();
            Floors.Clear();
            Pillars.Clear();
        }
    }
}