// A checked item change: allowed or why not, its net cost, the item layout it would produce, and the versions it was
// checked against.
namespace WanderersGuild
{
    // NOTE: The owner swaps its item layout for Preview — only while both its item layout and the building are still at the
    // versions checked against; otherwise it plans the Request again.
    public sealed class ItemPlan
    {
        public ItemPlan(ItemRequest request, BuildCheck check, int itemVersion, int buildingVersion, ItemLayout preview,
            PlacedItem item)
        {
            Request = request;
            Check = check;
            ItemVersion = itemVersion;
            BuildingVersion = buildingVersion;
            Preview = preview;
            Item = item;
        }

        public ItemRequest Request { get; }
        public BuildCheck Check { get; }
        public int ItemVersion { get; }
        public int BuildingVersion { get; }
        public ItemLayout Preview { get; }

        // The item as it would be after the change (placed / moved), or the one taken away (removed). Null when refused early.
        public PlacedItem Item { get; }

        public bool Allowed => Check.Allowed;
    }
}