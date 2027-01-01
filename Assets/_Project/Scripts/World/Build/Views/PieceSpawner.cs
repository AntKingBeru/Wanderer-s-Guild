// Spawns build pieces where they belong: room parts on their edges (the guild door facing out), floor tiles on modules,
// pillars on vertices — the model when there is one, a placeholder otherwise.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class PieceSpawner
    {
        private readonly BuildWorldSpace _space;
        private readonly BuildViewSettings _settings;
        private readonly PlaceholderFactory _placeholders;

        public PieceSpawner(BuildWorldSpace space, BuildViewSettings settings)
        {
            _space = space;
            _settings = settings;
            _placeholders = new PlaceholderFactory(settings.PlaceholderMaterial);
        }

        // NOTE: The guild door's prefab must look outward along its local +Z (blue axis); it's turned round when the
        // outside is on the edge's first side.
        public PieceVisual SpawnPart(PlacedRoomPart part, RoomMap map, Transform parent)
        {
            var faceFirst = part.IsGuildEntrance && map.IsOutside(BuildGrid.SidesOf(part.Edge).first);
            var position = _space.EdgeCentre(part.Edge);
            var rotation = _space.EdgeRotation(part.Edge, faceFirst);
            var name = $"{part.Data.Id} #{part.Id}";

            var size = new Vector3(_space.Build.ModuleCells, _settings.WallHeight, _settings.WallThickness);
            return new PieceVisual(Spawn(part.Data.Prefab, name, size, position, rotation, parent));
        }

        public PieceVisual SpawnFloor(Vector2Int module, Transform parent)
        {
            var size = new Vector3(_space.Build.ModuleCells, 0.05f, _space.Build.ModuleCells);
            return new PieceVisual(Spawn(_settings.FloorPrefab, $"Floor {module}", size, _space.ModuleCentre(module),
                Quaternion.identity, parent));
        }

        public PieceVisual SpawnPillar(Vector2Int vertex, Transform parent)
        {
            var thickness = _settings.WallThickness;
            var size = new Vector3(thickness, _settings.WallHeight, thickness);
            return new PieceVisual(Spawn(_settings.PillarPrefab, $"Pillar {vertex}", size, _space.VertexPosition(vertex),
                Quaternion.identity, parent));
        }

        private GameObject Spawn(GameObject prefab, string name, Vector3 placeholderSize, Vector3 position, Quaternion rotation,
            Transform parent)
        {
            GameObject piece;
            if (prefab)
            {
                piece = Object.Instantiate(prefab, position, rotation, parent);
                piece.name = name;
            }
            else
            {
                piece = _placeholders.Create(name + " (placeholder)", placeholderSize, parent);
                piece.transform.SetPositionAndRotation(position, rotation);
            }
            return piece;
        }
    }
}