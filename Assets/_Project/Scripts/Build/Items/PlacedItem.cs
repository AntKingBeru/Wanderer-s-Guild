// One item standing in the guild: what it is, where, what was paid for it, and the cells it covers.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Immutable — item layout copies (previews) share these objects. Moving makes a new object with the same id.
    public sealed class PlacedItem
    {
        public PlacedItem(int id, PlaceableData data, ItemPlacement placement, long paid)
        {
            Id = id;
            Data = data;
            Placement = placement;
            Paid = paid < 0 ? 0 : paid;
            Rect = ItemFootprint.Rect(data, placement);
        }

        public int Id { get; }
        public PlaceableData Data { get; }
        public ItemPlacement Placement { get; }

        // NOTE: Items from the starting layout were free (0), so removing them returns nothing.
        public long Paid { get; }

        // The cells it covers (a hanging wall item: the row of cells in front of its wall).
        public RectInt Rect { get; }

        public bool BlocksFloor => ItemFootprint.BlocksFloor(Data, Placement);

        public PlacedItem MovedTo(ItemPlacement placement) => new(Id, Data, placement, Paid);

        public override string ToString() => $"{(Data ? Data.Id : "?")} #{Id} {Placement.Surface}@{Placement.Origin}";
    }
}