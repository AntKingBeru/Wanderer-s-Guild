// Move-item tool: the item picked up (and what stands on it) follows the pointer as a ghost while its model hides; R turns
// it; click to put it down there (free). Esc or right-click puts it back where it was.
using System.Collections.Generic;

namespace WanderersGuild
{
    public sealed class MoveItemTool : IBuildTool, IRotatableTool
    {
        private readonly BuildToolContext _context;
        private readonly ItemAimer _aim;
        private readonly List<PlacedItem> _tops = new();
        private readonly List<PlacedItem> _carried = new();
        private readonly List<int> _hide = new();
        private int _itemId;

        public MoveItemTool(BuildToolContext context)
        {
            _context = context;
            _aim = new ItemAimer(context);
        }

        public BuildToolKind Kind => BuildToolKind.MoveItem;

        // True after a move went through — the controller then puts the tool down.
        public bool Done { get; private set; }

        // The item to pick up (set by the controller before entering).
        public void Hold(PlacedItem item)
        {
            _itemId = item?.Id ?? 0;
            _aim.Reset(item?.Placement.Rotation ?? 0);
        }

        public void Enter() => Done = false;

        // NOTE: Leaving without a move (Esc, right-click, another tool) is "put it back": nothing changed, the model shows again.
        public void Exit()
        {
            _itemId = 0;
            _context.HideAll();
        }

        public void Rotate() => _aim.Turn();

        public void Tick(in BuildToolInput input)
        {
            if (Done || !_context.Items.Items.TryGet(_itemId, out var item))
            {
                Done = true;
                return;
            }

            // NOTE: Over the UI it's still held — the ghost goes, the model stays hidden.
            if (!input.HasPoint)
            {
                _aim.Invalidate();
                _context.ItemPreview.HideGhosts();
                _context.Toolbar.HideCursor();
                return;
            }

            if (_aim.Aim(input.Cell, item.Data, item))
                Show(item);

            var plan = _aim.Plan;
            _context.ShowLabel(input, plan.Allowed ? $"{item.Data.DisplayName} · {BuildToolLabels.Cost(0)}" : plan.Check.Reason,
                plan.Allowed);
            if (input.Pressed && plan.Allowed && _context.Items.TryCommit(plan))
                Done = true;
        }

        public bool Cancel() => false;

        // NOTE: The tops follow the ghost even when the spot is refused (the plan then carries nothing) — same maths.
        private void Show(PlacedItem item)
        {
            var items = _context.Items.Items;
            var moved = item.MovedTo(_aim.Placement);
            PlacedItem host = null;
            if (moved.Placement.Surface == ItemSurface.OnItem)
                items.TryGet(moved.Placement.HostId, out host);

            ItemCarry.CollectTops(items, item.Id, _tops);
            _carried.Clear();
            _hide.Clear();
            _hide.Add(item.Id);
            foreach (var top in _tops)
            {
                _carried.Add(top.MovedTo(ItemCarry.Follow(top, item.Rect, item.Placement.Rotation, moved.Rect, moved.Placement.Rotation)));
                _hide.Add(top.Id);
            }
            _context.ItemPreview.ShowItems(moved, host, _carried, _context.Tint(_aim.Plan.Allowed), _hide);
        }
    }
}