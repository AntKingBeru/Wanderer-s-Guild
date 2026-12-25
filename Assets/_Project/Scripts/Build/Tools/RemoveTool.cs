// Remove mode: the wall or door nearest the pointer is ghosted in the remove color with its refund (or why it can't
// go). Click to remove.
namespace WanderersGuild
{
    public sealed class RemoveTool : IBuildTool
    {
        private readonly BuildToolContext _context;
        private (int partId, int version) _key;
        private bool _hasKey;
        private RoomPartPlan _plan;

        public RemoveTool(BuildToolContext context) => _context = context;

        public BuildToolKind Kind => BuildToolKind.Remove;

        public void Enter() => _hasKey = false;

        public void Exit()
        {
            _hasKey = false;
            _context.HideAll();
        }

        public void Tick(in BuildToolInput input)
        {
            var manager = _context.Manager;
            var distance = float.MaxValue;
            var edge = input.HasPoint ? BuildPicker.NearestEdge(input.Cell, _context.Grid, out distance) : default;
            if (distance > _context.Settings.RemovePickDistance || !manager.Layout.TryGet(edge, out var part))
            {
                _hasKey = false;
                _context.HideAll();
                return;
            }

            var key = (part.Id, manager.Layout.Version);
            if (!_hasKey || key != _key)
            {
                _key = key;
                _hasKey = true;
                var change = RoomPartPlanner.Remove(manager.Layout, part, out var reason);
                _plan = manager.Plan(change, reason);
                if (_plan.Change != null)
                    _context.Preview.ShowPlan(_plan, manager.Rooms, true);
                else
                    _context.Preview.ShowRefusedRemoval(part, manager.Rooms);
            }

            _context.ShowLabel(input, _plan.Allowed ? BuildToolLabels.Cost(_plan.Check.NetCost) : _plan.Check.Reason, _plan.Allowed);
            if (input.Pressed && _plan.Allowed && manager.TryCommit(_plan))
                _hasKey = false;
        }

        public bool Cancel() => false;
    }
}