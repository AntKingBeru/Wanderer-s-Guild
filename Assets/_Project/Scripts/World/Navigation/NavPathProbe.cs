// Debug (build sandbox): finds and draws the avatars' path between two markers — move them in the Scene view in Play mode
// to try doors, the outside and the guild door.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Re-plans only when a marker changes cell or the navigation is rebuilt. Both ends snap like an avatar's would:
    // the start to the nearest walkable cell, the goal to the nearest free one.
    public class NavPathProbe : MonoBehaviour
    {
        [SerializeField] private Transform from;
        [SerializeField] private Transform to;
        [Tooltip("A* node cap. A path across the grounds can visit thousands of cells.")]
        [SerializeField, Min(100)] private int maxNodes = 20000;
        [SerializeField] private Color pathColor = new(0.2f, 0.9f, 1f, 1f);
        [SerializeField] private Color failedColor = new(1f, 0.25f, 0.2f, 1f);

        private readonly List<Vector2Int> _path = new();
        private Vector2Int _fromCell, _toCell, _start, _goal;
        private int _version = -1;
        private bool _found;

        private void Update()
        {
            if (!GuildNavigationHost.HasInstance || !from || !to)
                return;

            var host = GuildNavigationHost.Instance;
            var a = host.CellOf(from.position);
            var b = host.CellOf(to.position);
            if (a == _fromCell && b == _toCell && _version == host.Version)
                return;

            _fromCell = a;
            _toCell = b;
            _version = host.Version;

            var navigator = host.Navigator;
            _found = navigator.Grid.TryNearest(a, out _start) &&
                     navigator.TryNearestFree(b, _start, out _goal) &&
                     navigator.TryFindPath(_start, _goal, maxNodes, _path);
            if (!_found)
            {
                _path.Clear();
                Debug.Log($"[NavPathProbe] No path from {a} to {b}.", this);
            }
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || !GuildNavigationHost.HasInstance || !from || !to)
                return;

            var host = GuildNavigationHost.Instance;
            const float height = 0.15f;
            if (!_found)
            {
                Gizmos.color = failedColor;
                Gizmos.DrawLine(from.position, to.position);
                return;
            }

            Gizmos.color = pathColor;
            var previous = host.CellCentre(_start, height);
            Gizmos.DrawSphere(previous, 0.2f);
            foreach (var point in _path.Select(cell => host.CellCentre(cell, height)))
            {
                Gizmos.DrawLine(previous, point);
                previous = point;
            }
            Gizmos.DrawSphere(previous, 0.2f);
        }
    }
}