// Checks a planned layout change on a copy: the walls stay one network, the guild door still opens from a room to the
// outside, every validator agrees, and the guild can pay. Returns the plan with the layout and rooms it would produce.
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild
{
    public sealed class RoomChangeEvaluator
    {
        private readonly List<IRoomChangeValidator> _validators = new();
        private readonly float _refundShare;

        public RoomChangeEvaluator(float refundShare, IRoomContents contents = null)
        {
            _refundShare = refundShare;
            Contents = contents;
        }

        // NOTE: Set by the placeable system (3e) so previews get the right room states.
        public IRoomContents Contents { get; set; }

        // Validators are asked in the order they were added (3e: mixed room types, station size limits, items left outside).
        public void AddValidator(IRoomChangeValidator validator)
        {
            if (validator != null && !_validators.Contains(validator))
                _validators.Add(validator);
        }

        public void RemoveValidator(IRoomChangeValidator validator) => _validators.Remove(validator);

        // planReason: why the planner gave no change (shown when change is null).
        public RoomPartPlan Evaluate(BuildingLayout layout, RoomMap current, LayoutChange change, long gold,
            string planReason = null)
        {
            var baseVersion = layout.Version;
            if (change == null || change.IsEmpty)
                return RoomPartPlan.Refused(string.IsNullOrEmpty(planReason) ? "Can't build here." : planReason, baseVersion);

            var cost = change.NetCost(_refundShare);
            var preview = layout.Clone();
            if (!preview.Apply(change))
                return RoomPartPlan.Refused("Something is in the way.", baseVersion, cost, change);

            if (!RoomPartNetwork.IsConnected(preview))
                return RoomPartPlan.Refused("That would leave walls standing on their own.", baseVersion, cost, change);

            if (layout.GuildDoor != null && preview.GuildDoor == null)
                return RoomPartPlan.Refused("The guild needs its door.", baseVersion, cost, change);

            var after = RoomMapBuilder.Rebuild(preview, current, Contents);
            if (preview.GuildDoor != null && after.GuildDoorRoom == null)
                return RoomPartPlan.Refused("The guild door must lead from a room to the outside.", baseVersion, cost, change);

            var roomChange = new RoomChange(current, after, change, preview);
            foreach (var reason in _validators.Select(validator => validator.Check(roomChange)).Where(reason => !string.IsNullOrEmpty(reason)))
                return RoomPartPlan.Refused(reason, baseVersion, cost, change);

            // NOTE: Last, so a spot that's wrong anyway says why rather than "not enough gold".
            return cost > gold ?
                RoomPartPlan.Refused("Not enough gold.", baseVersion, cost, change) :
                new RoomPartPlan(BuildCheck.Ok(cost), change, baseVersion, preview, after);
        }
    }
}