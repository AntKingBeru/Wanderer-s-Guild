// Finds the room parts placed under the designer's pieces root (instances of the room part assets' prefabs), works out
// the edge each stands on, and snaps them onto the grid — all together when the whole layout is off the same way.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class LayoutPieceScanner
    {
        // NOTE: Single pieces move up to half a module and 10° — further off than that, they're reported instead.
        private const float SnapAngle = 10f;
        private const float SameOffset = 0.01f;

        public static List<ScannedPiece> Scan(Transform root, BuildWorldSpace space, IReadOnlyList<RoomPartData> parts)
        {
            var byPrefab = new Dictionary<GameObject, RoomPartData>();
            foreach (var part in parts)
                if (part && part.Prefab)
                    byPrefab.TryAdd(part.Prefab, part);

            var found = new List<ScannedPiece>();
            if (root)
                for (var i = 0; i < root.childCount; i++)
                    Walk(root.GetChild(i), byPrefab, space, found);
            return found;
        }

        // Moves the pieces onto the grid (undoable) and says what it did. When every placed piece is off by the same amount,
        // they all move together by it (the layout keeps its shape); otherwise each piece near an edge snaps on its own.
        // NOTE: The pieces move, never the pieces root — the root stays where it is (normally the origin).
        public static string Snap(List<ScannedPiece> pieces, BuildWorldSpace space)
        {
            if (TryCommonOffset(pieces, out var offset))
            {
                var shift = space.CellPoint(offset) - space.CellPoint(Vector2.zero);
                foreach (var piece in pieces.Where(piece => piece.Part && piece.HasEdge))
                {
                    Undo.RecordObject(piece.Target.transform, "Snap Layout Pieces");
                    piece.Target.transform.position += shift;
                }
                return $"Moved the whole layout by ({offset.x:0.##}, {offset.y:0.##}) cells. Press Snap again if any piece is " +
                       "still turned, then Validate.";
            }

            var moved = 0;
            var halfModule = space.Build.ModuleCells * 0.5f;
            foreach (var piece in pieces)
            {
                if (!piece.Part || !piece.HasEdge || piece.IsSnapped)
                    continue;
                if (piece.DistanceError > halfModule || piece.AngleError > SnapAngle)
                    continue;

                var transform = piece.Target.transform;
                Undo.RecordObject(transform, "Snap Layout Pieces");
                // NOTE: Keeps whichever of the two facings the designer chose (doors are symmetric for the rules).
                var keepTurned = Vector3.Dot(transform.forward, space.SideDirection(piece.Edge.Axis)) < 0f;
                transform.SetPositionAndRotation(space.EdgeCentre(piece.Edge), space.EdgeRotation(piece.Edge, keepTurned));
                moved++;
            }
            return $"Snapped {moved} piece(s).";
        }

        // NOTE: Only room parts standing along a grid line count; at least one must be off, and all off the same way.
        private static bool TryCommonOffset(List<ScannedPiece> pieces, out Vector2 offset)
        {
            offset = default;
            var any = false;
            foreach (var piece in pieces.Where(piece => piece.Part && piece.HasEdge && !(piece.AngleError > SnapAngle)))
            {
                if (!any)
                {
                    offset = piece.Offset;
                    any = true;
                }
                else if (Vector2.Distance(offset, piece.Offset) > SameOffset)
                {
                    return false;
                }
            }
            return any && offset.magnitude > SameOffset;
        }

        // Prefab instance roots are pieces (their insides aren't walked); other objects with renderers aren't allowed;
        // plain group objects are walked into.
        private static void Walk(Transform node, Dictionary<GameObject, RoomPartData> byPrefab, BuildWorldSpace space,
            List<ScannedPiece> found)
        {
            var target = node.gameObject;
            if (PrefabUtility.IsOutermostPrefabInstanceRoot(target))
            {
                var source = PrefabUtility.GetCorrespondingObjectFromSource(target);
                byPrefab.TryGetValue(source ? source : target, out var part);
                var piece = new ScannedPiece(target, part);
                if (!part)
                    piece.Problem = $"'{target.name}' isn't a room part of the build system.";
                else
                    Locate(piece, space);
                found.Add(piece);
                return;
            }

            if (target.TryGetComponent<Renderer>(out _))
            {
                found.Add(new ScannedPiece(target, null) { Problem = $"'{target.name}' isn't a room part of the build system." });
                return;
            }

            for (var i = 0; i < node.childCount; i++)
                Walk(node.GetChild(i), byPrefab, space, found);
        }

        private static void Locate(ScannedPiece piece, BuildWorldSpace space)
        {
            var transform = piece.Target.transform;
            piece.HasEdge = space.TryEdgeAt(transform.position, transform.right, out var edge, out var distance, out var angle);
            piece.Edge = edge;
            piece.DistanceError = distance;
            piece.AngleError = angle;
            if (!piece.HasEdge)
            {
                piece.Problem = $"'{piece.Target.name}' isn't standing upright along a grid line.";
                return;
            }

            piece.Offset = space.ToCell(space.EdgeCentre(edge)) - space.ToCell(transform.position);
            if (!piece.IsSnapped)
                piece.Problem = $"'{piece.Target.name}' is off its edge {edge} by {distance:0.##} cells / {angle:0.#}° (use Snap).";
        }
    }
}