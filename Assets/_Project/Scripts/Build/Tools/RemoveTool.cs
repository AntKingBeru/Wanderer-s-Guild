// Remove mode: the item under the pointer — or else the wall or door nearest it — is ghosted in the remove color with its
// refund (or why it can't go). Click to remove.
namespace WanderersGuild
{
    public sealed class RemoveTool : IBuildTool
    {
        private readonly BuildToolContext _context;
        private (bool item, int id, int version, int itemVersion) _key;
        private bool _hasKey;
        private RoomPartPlan _partPlan;
        private ItemPlan _itemPlan;

        public RemoveTool(BuildToolContext context) => _context = context;

        public BuildToolKind Kind => BuildToolKind.Remove;

        public void Enter() => _hasKey = false;

        public void Exit()
        {
            _hasKey = false;
            _context.HideAll();
        }

        // NOTE: Items come first — a wall item is taken off before the wall behind it can be pointed at.
        public void Tick(in BuildToolInput input)
        {
            if (input.HasPoint && ItemPicker.TryAt(_context.Items.Items, input.Cell, out var item))
                TickItem(input, item);
            else
                TickPart(input);
        }

        public bool Cancel() => false;

        private void TickItem(in BuildToolInput input, PlacedItem item)
        {
            var items = _context.Items;
            var key = (true, item.Id, _context.Manager.Layout.Version, items.Items.Version);
            if (!_hasKey || key != _key)
            {
                _key = key;
                _hasKey = true;
                _itemPlan = items.Plan(ItemRequest.Remove(item.Id));
                PlacedItem host = null;
                if (item.Placement.Surface == ItemSurface.OnItem)
                    items.Items.TryGet(item.Placement.HostId, out host);
                _context.Preview.Clear();
                _context.ItemPreview.ShowRemoval(item, host,
                    _itemPlan.Allowed ? _context.Settings.RemoveColor : _context.Settings.InvalidColor);
            }

            _context.ShowLabel(input, _itemPlan.Allowed
                ? $"{item.Data.DisplayName} · {BuildToolLabels.Cost(_itemPlan.Check.NetCost)}"
                : _itemPlan.Check.Reason, _itemPlan.Allowed);
            if (input.Pressed && _itemPlan.Allowed && items.TryCommit(_itemPlan))
                _hasKey = false;
        }

        private void TickPart(in BuildToolInput input)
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

            var key = (false, part.Id, manager.Layout.Version, _context.Items.Items.Version);
            if (!_hasKey || key != _key)
            {
                _key = key;
                _hasKey = true;
                var change = RoomPartPlanner.Remove(manager.Layout, part, out var reason);
                _partPlan = manager.Plan(change, reason);
                _context.ItemPreview.Clear();
                if (_partPlan.Change != null)
                    _context.Preview.ShowPlan(_partPlan, manager.Rooms, true);
                else
                    _context.Preview.ShowRefusedRemoval(part, manager.Rooms);
            }

            _context.ShowLabel(input, _partPlan.Allowed ? BuildToolLabels.Cost(_partPlan.Check.NetCost) : _partPlan.Check.Reason,
                _partPlan.Allowed);
            if (input.Pressed && _partPlan.Allowed && manager.TryCommit(_partPlan))
                _hasKey = false;
        }
    }
}