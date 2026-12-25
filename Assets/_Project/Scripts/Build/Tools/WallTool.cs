// Wall tool: press on a vertex, drag along a line, release to build (the whole line or nothing). Esc cancels the drag.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class WallTool : IBuildTool
    {
        private readonly BuildToolContext _context;
        private bool _dragging;
        private Vector2Int _start;
        private (Vector2Int end, int version, long gold) _key;
        private bool _hasKey;
        private RoomPartPlan _plan;

        public WallTool(BuildToolContext context) => _context = context;

        public BuildToolKind Kind => BuildToolKind.Wall;

        public void Enter() => Reset();

        public void Exit()
        {
            Reset();
            _context.HideAll();
        }

        public void Tick(in BuildToolInput input)
        {
            var wall = _context.Manager.PlainWall;
            if (!wall)
            {
                _context.Preview.Clear();
                if (input.HasPoint)
                    _context.ShowLabel(input, "No plain wall is set (GameConfig › Build).", false);
                return;
            }

            // NOTE: A release over the UI (or off the floor) cancels the drag rather than building.
            if (_dragging && input.Released)
            {
                if (input.HasPoint && _plan is { Allowed: true })
                    _context.Manager.TryCommit(_plan);
                Reset();
                _context.HideAll();
                return;
            }

            if (!input.HasPoint)
            {
                _hasKey = false;
                _context.HideAll();
                return;
            }

            var vertex = BuildPicker.NearestVertex(input.Cell, _context.Grid);
            if (!_dragging)
            {
                if (!input.Pressed)
                {
                    _context.Preview.ShowMarker(vertex, true);
                    _context.ShowLabel(input, $"Wall · {BuildToolLabels.Cost(wall.Cost)} each", true);
                    return;
                }
                _dragging = true;
                _start = vertex;
                _hasKey = false;
            }

            var end = BuildPicker.StraightEnd(_start, vertex);
            var key = (end, _context.Manager.Layout.Version, _context.Gold);
            if (!_hasKey || key != _key)
            {
                _key = key;
                _hasKey = true;
                Replan(wall, end);
            }
            ShowDrag(input, end);
        }

        public bool Cancel()
        {
            if (!_dragging)
                return false;
            Reset();
            _context.HideAll();
            return true;
        }

        private void Replan(RoomPartData wall, Vector2Int end)
        {
            if (end == _start)
            {
                _plan = null;
                _context.Preview.ShowMarker(_start, true);
                return;
            }

            var change = RoomPartPlanner.Drag(_context.Manager.Layout, _context.Grid, wall, _start, end, out var reason);
            _plan = _context.Manager.Plan(change, reason);
            if (_plan.Change != null)
                _context.Preview.ShowPlan(_plan, _context.Manager.Rooms, false);
            else
                _context.Preview.ShowMarker(_start, false);
        }

        private void ShowDrag(in BuildToolInput input, Vector2Int end)
        {
            if (end == _start)
                _context.ShowLabel(input, "Drag to draw a wall", true);
            else if (_plan.Allowed)
                _context.ShowLabel(input, BuildToolLabels.Walls(_plan.Change.Additions.Count, _plan.Check.NetCost), true);
            else
                _context.ShowLabel(input, _plan.Check.Reason, false);
        }

        private void Reset()
        {
            _dragging = false;
            _hasKey = false;
            _plan = null;
        }
    }
}