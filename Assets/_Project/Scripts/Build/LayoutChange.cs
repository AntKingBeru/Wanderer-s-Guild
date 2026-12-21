// A planned edit of the layout: parts to take away and parts to add (applied in that order), and what it costs.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public sealed class LayoutChange
    {
        private readonly List<PlacedRoomPart> _removals = new();
        private readonly List<RoomPartAddition> _additions = new();

        public IReadOnlyList<PlacedRoomPart> Removals => _removals;
        public IReadOnlyList<RoomPartAddition> Additions => _additions;
        public bool IsEmpty => _removals.Count == 0 && _additions.Count == 0;

        public void Remove(PlacedRoomPart part)
        {
            if (part != null && !_removals.Contains(part))
                _removals.Add(part);
        }

        public void Add(RoomPartData data, ModuleEdge edge)
        {
            if (data)
                _additions.Add(new RoomPartAddition(data, edge));
        }

        // Full price of everything added.
        public long AddedCost => _additions.Sum(addition => addition.Data.Cost);

        // What comes back for everything taken away (a share of what each part cost when placed).
        public long Refund(float share) => _removals.Aggregate<PlacedRoomPart, long>(0, (current, part) => current + BuildMoney.Refund(part.Paid, share));

        // NOTE: Negative = the guild gets gold back.
        public long NetCost(float refundShare) => AddedCost - Refund(refundShare);
    }
}