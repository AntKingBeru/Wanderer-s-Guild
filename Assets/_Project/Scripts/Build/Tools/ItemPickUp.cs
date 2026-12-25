// Build mode with no tool in hand: the item under the pointer is named beside the cursor, and a click picks it up to move.
namespace WanderersGuild
{
    public sealed class ItemPickUp
    {
        private readonly BuildToolContext _context;

        public ItemPickUp(BuildToolContext context) => _context = context;

        // The item clicked this frame (null otherwise).
        public PlacedItem Tick(in BuildToolInput input)
        {
            if (!input.HasPoint || !ItemManager.HasInstance || !ItemPicker.TryAt(_context.Items.Items, input.Cell, out var item))
            {
                _context.Toolbar.HideCursor();
                return null;
            }

            _context.ShowLabel(input, BuildToolLabels.PickUp(item.Data), true);
            if (!input.Pressed)
                return null;
            _context.Toolbar.HideCursor();
            return item;
        }
    }
}