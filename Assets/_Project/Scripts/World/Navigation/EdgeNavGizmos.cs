// Debug view (build sandbox): the edge nav grid in Play mode — room cells, outside cells, furniture blocks, near-wall rings
// and the guild door's lane.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Gizmos only (Scene view, or Game view with Gizmos on) — no effect on the game. The outside is ~15,000 cells, so
    // it's off by default.
    public class EdgeNavGizmos : MonoBehaviour
    {
        [SerializeField] private bool showOutside;
        [SerializeField] private bool showOpenCells = true;
        [SerializeField] private Color openColor = new(0.3f, 1f, 0.4f, 0.3f);
        [SerializeField] private Color outsideColor = new(0.4f, 0.6f, 1f, 0.2f);
        [SerializeField] private Color nearColor = new(1f, 0.8f, 0.2f, 0.5f);
        [SerializeField] private Color blockedColor = new(1f, 0.25f, 0.2f, 0.7f);
        [SerializeField] private Color laneColor = new(1f, 0.3f, 0.25f, 1f);

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || !GuildNavigationHost.HasInstance)
                return;

            var host = GuildNavigationHost.Instance;
            var nav = host.NavGrid;
            var clearance = host.Navigator.Clearance;
            var size = new Vector3(0.9f, 0.02f, 0.9f);

            foreach (var cell in nav.Cells)
            {
                var outside = nav.IsOutside(cell);
                if (outside && !showOutside)
                    continue;

                Color color;
                if (clearance.IsBlocked(cell))
                    color = blockedColor;
                else
                {
                    var ring = clearance.DistanceToEdge(cell);
                    if (ring == 0 && !showOpenCells)
                        continue;
                    var open = outside ? outsideColor : openColor;
                    color = ring == 0 ? open : Color.Lerp(nearColor, open, (ring - 1) * 0.5f);
                }

                Gizmos.color = color;
                Gizmos.DrawCube(host.CellCentre(cell, 0.03f), size);
            }

            if (!host.HasDoorLane)
                return;

            var lane = host.DoorLane.Cells;
            var min = host.CellCentre(lane.min) - new Vector3(0.5f, 0f, 0.5f);
            var max = host.CellCentre(lane.max - Vector2Int.one) + new Vector3(0.5f, 0f, 0.5f);
            Gizmos.color = laneColor;
            Gizmos.DrawWireCube((min + max) * 0.5f + Vector3.up * 0.05f, new Vector3(max.x - min.x, 0.1f, max.z - min.z));
        }
    }
}