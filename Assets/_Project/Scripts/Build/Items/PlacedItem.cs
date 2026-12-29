// One item standing in the guild: what it is, where, its rank, what was paid for it, and the cells it covers.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Immutable — item layout copies (previews) share these objects. Moving or ranking up makes a new object with the
    // same id.
    public sealed class PlacedItem
    {
        // rank: null = the item's unlock rank (new and starting items). Never below the unlock rank.
        public PlacedItem(int id, PlaceableData data, ItemPlacement placement, long paid, GuildRank? rank = null)
        {
            Id = id;
            Data = data;
            Placement = placement;
            Paid = paid < 0 ? 0 : paid;
            Rect = ItemFootprint.Rect(data, placement);
            var unlock = data ? data.UnlockRank : GuildRank.F;
            var given = rank ?? unlock;
            Rank = (int)given < (int)unlock ? unlock : given;
        }

        public int Id { get; }
        public PlaceableData Data { get; }
        public ItemPlacement Placement { get; }

        // NOTE: The price plus every rank-up bought. Items from the starting layout were free (0), so removing them returns
        // only what their rank-ups cost.
        public long Paid { get; }

        // Starts at the item's unlock rank; rank-ups move it one letter each (ItemRanks).
        public GuildRank Rank { get; }

        // The cells it covers (a hanging wall item: the row of cells in front of its wall).
        public RectInt Rect { get; }

        public bool BlocksFloor => ItemFootprint.BlocksFloor(Data, Placement);

        public PlacedItem MovedTo(ItemPlacement placement) => new PlacedItem(Id, Data, placement, Paid, Rank);

        public PlacedItem RankedUp(GuildRank rank, long cost) => new PlacedItem(Id, Data, Placement, Paid + cost, rank);

        public override string ToString() => $"{(Data ? Data.Id : "?")} #{Id} {Placement.Surface}@{Placement.Origin} {Rank}";
    }
}