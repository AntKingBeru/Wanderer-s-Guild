// The walkable cells avatars move on and which steps between them are allowed (Strategy: the facility grid until later,
// then the build system's edge nav grid).
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public interface INavGrid
    {
        int CellCount { get; }

        // Every walkable cell.
        IReadOnlyList<Vector2Int> Cells { get; }

        bool IsWalkable(Vector2Int cell);

        // The room id of a walkable cell; −1 when it isn't walkable. Cells with different ids have a wall or door between.
        int RoomOf(Vector2Int cell);

        // NOTE: Orthogonal neighbors only — whether walls and doors let someone step from one cell to the other.
        bool CanStep(Vector2Int from, Vector2Int to);

        // The orthogonal neighbors a step can reach (cleared first).
        void Neighbours(Vector2Int cell, List<Vector2Int> results);

        // The walkable cell nearest to this one (itself if walkable). False when nothing is walkable.
        bool TryNearest(Vector2Int from, out Vector2Int nearest);
    }
}