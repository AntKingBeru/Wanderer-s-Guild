// One object found under the designer's pieces root: the room part it is (if any), the edge it stands on, and what's wrong.
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public sealed class ScannedPiece
    {
        public ScannedPiece(GameObject target, RoomPartData part)
        {
            Target = target;
            Part = part;
        }

        public GameObject Target { get; }

        // Null when the object isn't an instance of a room part's prefab.
        public RoomPartData Part { get; }

        public bool HasEdge { get; set; }
        public ModuleEdge Edge { get; set; }
        public float DistanceError { get; set; }
        public float AngleError { get; set; }

        // NOTE: Cells to move it by to reach its edge's center (ideal − actual) — the same for every piece when the whole
        // layout is off the grid.
        public Vector2 Offset { get; set; }

        // NOTE: Exact within 0.01 cell and 0.5° — anything else needs Snap first.
        public bool IsSnapped => HasEdge && DistanceError < 0.01f && AngleError < 0.5f;

        public string Problem { get; set; }
    }
}