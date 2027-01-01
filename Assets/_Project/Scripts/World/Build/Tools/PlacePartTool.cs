// Door / guild door tool: the part goes on the edge nearest the pointer — on an empty edge next to a wall, or over a
// wall part (hidden while the ghost shows). Placing the guild door again moves it. Click to build.
using System;

namespace WanderersGuild
{
    public sealed class PlacePartTool : IBuildTool
    {
        private readonly BuildToolContext _context;
        private readonly Func<RoomPartData> _part;
        private (ModuleEdge edge, int version, long gold, RoomPartData part) _key;
        private bool _hasKey;
        private RoomPartPlan _plan;

        // part: looked up each frame, so a part assigned while playing is picked up.
        public PlacePartTool(BuildToolContext context, BuildToolKind kind, Func<RoomPartData> part)
        {
            _context = context;
            Kind = kind;
            _part = part;
        }

        public BuildToolKind Kind { get; }

        public void Enter() => _hasKey = false;

        public void Exit()
        {
            _hasKey = false;
            _context.HideAll();
        }

        public void Tick(in BuildToolInput input)
        {
            if (!input.HasPoint)
            {
                _hasKey = false;
                _context.HideAll();
                return;
            }

            var part = _part();
            if (!part)
            {
                _context.Preview.Clear();
                _context.ShowLabel(input, Kind == BuildToolKind.GuildDoor
                    ? "No guild door part in the room part database."
                    : $"No '{_context.Settings.DoorPartId}' part (GameConfig › Build Tools).", false);
                return;
            }

            var edge = BuildPicker.NearestEdge(input.Cell, _context.Grid, out _);
            var key = (edge, _context.Manager.Layout.Version, _context.Gold, part);
            if (!_hasKey || key != _key)
            {
                _key = key;
                _hasKey = true;
                Replan(part, edge);
            }

            _context.ShowLabel(input, _plan.Allowed ? BuildToolLabels.Cost(_plan.Check.NetCost) : _plan.Check.Reason, _plan.Allowed);
            if (input.Pressed && _plan.Allowed && _context.Manager.TryCommit(_plan))
                _hasKey = false;
        }

        public bool Cancel() => false;

        private void Replan(RoomPartData part, ModuleEdge edge)
        {
            var manager = _context.Manager;
            var change = RoomPartPlanner.Place(manager.Layout, _context.Grid, part, edge, manager.PlainWall, out var reason);
            _plan = manager.Plan(change, reason);
            if (_plan.Change != null)
                _context.Preview.ShowPlan(_plan, manager.Rooms, false);
            else
                _context.Preview.ShowRefusedPart(part, edge, manager.Rooms);
        }
    }
}