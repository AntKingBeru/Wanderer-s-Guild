// Place-item tool: the item picked in the item menu follows the pointer as a ghost (green, or red with why not); R turns
// it; click to buy and place it — the same item stays in hand for the next one.
namespace WanderersGuild
{
    public sealed class PlaceItemTool : IBuildTool, IRotatableTool
    {
        private readonly BuildToolContext _context;
        private readonly ItemAimer _aim;

        public PlaceItemTool(BuildToolContext context)
        {
            _context = context;
            _aim = new ItemAimer(context);
        }

        public BuildToolKind Kind => BuildToolKind.PlaceItem;

        // The item in hand (set by the controller before entering).
        public PlaceableData Item { get; set; }

        // NOTE: The turn is kept between visits — placing a row of the same item stays turned.
        public void Enter() => _aim.Invalidate();

        public void Exit() => _context.HideAll();

        public void Rotate() => _aim.Turn();

        public void Tick(in BuildToolInput input)
        {
            if (!input.HasPoint || !Item)
            {
                _aim.Invalidate();
                _context.HideAll();
                return;
            }

            if (_aim.Aim(input.Cell, Item, null))
                Show();

            var plan = _aim.Plan;
            _context.ShowLabel(input, plan.Allowed ? $"{Item.DisplayName} · {BuildToolLabels.Cost(plan.Check.NetCost)}" : plan.Check.Reason,
                plan.Allowed);
            if (input.Pressed && plan.Allowed && _context.Items.TryCommit(plan))
                _aim.Invalidate();
        }

        public bool Cancel() => false;

        private void Show()
        {
            var plan = _aim.Plan;
            var item = plan.Item ?? new PlacedItem(0, Item, _aim.Placement, 0);
            PlacedItem host = null;
            if (item.Placement.Surface == ItemSurface.OnItem)
                _context.Items.Items.TryGet(item.Placement.HostId, out host);
            _context.ItemPreview.ShowItems(item, host, null, _context.Tint(plan.Allowed), null);
        }
    }
}