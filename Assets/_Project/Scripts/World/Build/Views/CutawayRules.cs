// Which room parts stand between the camera and a room (and so get cut away), from the camera's flat view direction.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class CutawayRules
    {
        // view: the camera's forward on the floor plane (x, z). A part is cut when the room on its far side is behind it
        // as seen from the camera — interior walls included (like The Sims' walls-down).
        // NOTE: Parts nearly parallel to the view (|cos| < threshold) are never cut, so rotating doesn't flicker them.
        public static bool ShouldCut(ModuleEdge edge, RoomMap map, Vector2 view, float threshold)
        {
            var normal = edge.Axis == EdgeAxis.X ? new Vector2(0f, 1f) : new Vector2(1f, 0f); // first → second side
            var length = view.magnitude;
            if (length < 1e-4f)
                return false;

            var facing = Vector2.Dot(view / length, normal);
            if (Mathf.Abs(facing) < threshold)
                return false;

            var (first, second) = BuildGrid.SidesOf(edge);
            return map.RoomOfModule(facing > 0f ? second : first) != null;
        }

        // Every part to cut, by edge.
        public static HashSet<ModuleEdge> CutEdges(BuildingLayout layout, RoomMap map, Vector2 view, float threshold)
        {
            var cut = new HashSet<ModuleEdge>();
            foreach (var part in layout.Parts)
                if (ShouldCut(part.Edge, map, view, threshold))
                    cut.Add(part.Edge);
            return cut;
        }

        // A pillar is cut when any part meeting at its vertex is.
        public static bool IsPillarCut(Vector2Int vertex, HashSet<ModuleEdge> cutEdges, List<ModuleEdge> scratch)
        {
            scratch.Clear();
            BuildGrid.EdgesAt(vertex, scratch);
            return scratch.Any(cutEdges.Contains);
        }

        // Changes only when the view crosses a threshold on either axis — the cut set can't change otherwise.
        public static int ViewKey(Vector2 view, float threshold)
        {
            var length = view.magnitude;
            if (length < 1e-4f)
                return 0;
            view /= length;
            return Bucket(view.x, threshold) * 3 + Bucket(view.y, threshold);
        }

        private static int Bucket(float value, float threshold) => value > threshold ? 2 : value < -threshold ? 0 : 1;
    }
}