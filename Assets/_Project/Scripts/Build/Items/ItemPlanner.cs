// Turns an item request (place, move, remove) into a checked plan: unlock rank, gold, the fit rules, extra validators,
// and the item layout it would produce.
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class ItemPlanner
    {
        public const string NothingToPlace = "Nothing to place.";
        public const string NotHere = "That item isn't here any more.";
        public const string HoldsItems = "Take the items off it first.";
        public const string NotEnoughGold = "Not enough gold.";

        // rank: the guild's rank (unlocks). refundShare: GameConfig › Build › Item Refund.
        public static ItemPlan Plan(in ItemRequest request, ItemSiteContext site, GuildRank rank, long gold, float refundShare,
            IReadOnlyList<IItemChangeValidator> validators = null)
        {
            var items = site.Items;
            var preview = items.Clone();
            PlacedItem item;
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
                    if (items.HasItemsOn(moving.Id))
                        return Refused(request, site, HoldsItems);
                    var moveProblem = ItemChecker.Problem(site, moving.Data, request.Placement, moving.Id);
                    if (moveProblem != null)
                        return Refused(request, site, moveProblem);
                    cost = 0;
                    item = preview.Move(moving.Id, request.Placement);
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
            return cost > gold ?
                Refused(request, site, NotEnoughGold, cost) :
                new ItemPlan(request, BuildCheck.Ok(cost), items.Version, site.Layout.Version, preview, item);
        }

        private static ItemPlan Refused(in ItemRequest request, ItemSiteContext site, string reason, long cost = 0) =>
            new(request, BuildCheck.No(reason, cost), site.Items.Version, site.Layout.Version, null, null);
    }
}