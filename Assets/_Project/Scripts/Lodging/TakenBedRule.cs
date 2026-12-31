// Item rule: a bed someone sleeps in can't be removed (moving it is fine — they keep it).
using System;

namespace WanderersGuild
{
    // NOTE: Added to ItemManager's validator chain by BedManager (who knows the sleepers), removed when it goes.
    public sealed class TakenBedRule : IItemChangeValidator
    {
        private readonly Func<int, string> _sleeperName;

        // sleeperName: bed id → the given name of who sleeps there, or null when it's free.
        public TakenBedRule(Func<int, string> sleeperName) => _sleeperName = sleeperName;

        public string Check(in ItemRequest request, PlacedItem item, ItemSiteContext site)
        {
            if (request.Kind != ItemChangeKind.Remove || !GuildBeds.IsBed(item))
                return null;
            var name = _sleeperName(item.Id);
            return string.IsNullOrEmpty(name) ? null : $"{name} sleeps in this bed.";
        }
    }
}