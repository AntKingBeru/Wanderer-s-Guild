// Build rule: the guild door's lane stays clear — no wall or door may be built across it, and the guild door only goes
// where its lane is clear (a link in the evaluator's validator chain, added by BuildManager).
namespace WanderersGuild
{
    public sealed class GuildDoorLaneRule : IRoomChangeValidator
    {
        public const string CrossingReason = "Keep the way from the guild door to the edge of the grounds clear.";
        public const string DoorReason = "The guild door needs a clear way out to the edge of the grounds.";

        // NOTE: Only what the change adds is judged, so a lane blocked in an older save never locks building — removals
        // always pass, and so does anything built off the lane.
        public string Check(in RoomChange change)
        {
            var layout = change.Layout;
            if (layout == null || change.Change == null || !GuildDoorLanes.TryFind(layout, change.After, out var lane))
                return null;

            foreach (var addition in change.Change.Additions)
            {
                if (addition.Data && addition.Data.IsGuildEntrance)
                    return GuildDoorLanes.IsClear(lane, layout) ? null : DoorReason;
                if (GuildDoorLanes.Crosses(lane, addition.Edge))
                    return CrossingReason;
            }
            return null;
        }
    }
}