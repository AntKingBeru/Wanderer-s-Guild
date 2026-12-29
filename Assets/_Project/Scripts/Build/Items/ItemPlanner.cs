// Turns an item request (place, move, remove, rank up) into a checked plan: unlock rank, gold, the fit rules, extra
// validators, and the item layout it would produce (a moved item takes what stands on it along).
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class ItemPlanner
    {
        public const string NothingToPlace = "Nothing to place.";
        public const string NotHere = "That item isn't here any more.";
        public const string HoldsItems = "Take the items off it first.";
        public const string NotEnoughGold = "Not enough gold.";

        // rank: the guild's rank (unlocks, rank-up cap). refundShare: GameConfig › Build › Item Refund.
        public static ItemPlan Plan(in ItemRequest request, ItemSiteContext site, GuildRank rank, long gold, float refundShare,
            IReadOnlyList<IItemChangeValidator> validators = null)
        {
            var items = site.Items;
            var preview = items.Clone();
            PlacedItem item;
            List<PlacedItem> carried = null;
            long cost;

            switch (request.Kind)
            {
                case ItemChangeKind.Place:
                    if (!request.Data)
                        return Refused(request, site, NothingToPlace);
                    if ((int)rank < (int)request.Data.UnlockRank)
                        return Refused(request, site, $"Unlocks at guild rank {request.Data.UnlockRank}.");
                    var placeProblem = ItemChecker.Problem(site, request.Data, request.Placement);
                    if (placeProblem != null)
                        return Refused(request, site, placeProblem, request.Data.Cost);
                    cost = request.Data.Cost;
                    item = preview.Add(request.Data, request.Placement, cost);
                    break;

                case ItemChangeKind.Move:
                    if (!items.TryGet(request.ItemId, out var moving))
                        return Refused(request, site, NotHere);
                    var moveProblem = ItemChecker.Problem(site, moving.Data, request.Placement, moving.Id);
                    if (moveProblem != null)
                        return Refused(request, site, moveProblem);
                    cost = 0;
                    item = preview.Move(moving.Id, request.Placement);
                    carried = Carry(items, preview, moving, item);
                    break;

                case ItemChangeKind.RankUp:
                    if (!items.TryGet(request.ItemId, out var ranking))
                        return Refused(request, site, NotHere);
                    if (!ItemRanks.TryNext(ranking, rank, out var next, out cost, out var rankProblem))
                        return Refused(request, site, rankProblem, cost);
                    item = preview.RankUp(ranking.Id, next, cost);
                    break;

                default:
                    if (!items.TryGet(request.ItemId, out item))
                        return Refused(request, site, NotHere);
                    if (items.HasItemsOn(item.Id))
                        return Refused(request, site, HoldsItems);
                    cost = -BuildMoney.Refund(item.Paid, refundShare);
                    preview.Remove(item.Id);
                    break;
            }

            if (validators != null)
                foreach (var validator in validators)
                {
                    var reason = validator.Check(request, item, site);
                    if (!string.IsNullOrEmpty(reason))
                        return Refused(request, site, reason, cost);
                }

            // NOTE: Last, so a spot that's wrong anyway says why rather than "not enough gold".
            if (cost > gold)
                return Refused(request, site, NotEnoughGold, cost);
            return new ItemPlan(request, BuildCheck.Ok(cost), items.Version, site.Layout.Version, preview, item, carried);
        }

        // NOTE: Items on top keep their spot on the host (turned with it), so they fit wherever it fits — not checked again.
        private static List<PlacedItem> Carry(ItemLayout before, ItemLayout preview, PlacedItem from, PlacedItem to)
        {
            var tops = before.Items.Where(top => top.Placement.Surface == ItemSurface.OnItem && top.Placement.HostId == from.Id).ToList();

            for (var i = 0; i < tops.Count; i++)
            {
                var placement = ItemCarry.Follow(tops[i], from.Rect, from.Placement.Rotation, to.Rect, to.Placement.Rotation);
                tops[i] = preview.Move(tops[i].Id, placement);
            }
            return tops;
        }

        private static ItemPlan Refused(in ItemRequest request, ItemSiteContext site, string reason, long cost = 0) =>
            new(request, BuildCheck.No(reason, cost), site.Items.Version, site.Layout.Version, null, null);
    }
}