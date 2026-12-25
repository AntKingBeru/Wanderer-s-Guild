// One extra rule an item change must pass (Chain of Responsibility — ItemPlanner asks each in turn; first refusal wins).
namespace WanderersGuild
{
    // NOTE: For 3e's room rules (stations of one room name per room, room size limits).
    public interface IItemChangeValidator
    {
        // item: the item as it would stand after the change (or the one removed). Null or empty = allowed.
        string Check(in ItemRequest request, PlacedItem item, ItemSiteContext site);
    }
}