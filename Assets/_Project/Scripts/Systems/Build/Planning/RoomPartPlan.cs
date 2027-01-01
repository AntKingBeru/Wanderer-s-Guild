// A checked layout change: allowed or why not, its net cost, and the layout and rooms it would produce.
namespace WanderersGuild
{
    // NOTE: To carry out an allowed plan, the owner swaps its layout for Preview and its room map for After (the rooms
    // point at Preview's parts) — only while its layout's Version still equals BaseVersion; otherwise check again.
    public sealed class RoomPartPlan
    {
        public RoomPartPlan(BuildCheck check, LayoutChange change, int baseVersion, BuildingLayout preview, RoomMap after)
        {
            Check = check;
            Change = change;
            BaseVersion = baseVersion;
            Preview = preview;
            After = after;
        }

        public BuildCheck Check { get; }
        public LayoutChange Change { get; }
        public int BaseVersion { get; }
        public BuildingLayout Preview { get; }
        public RoomMap After { get; }
        public bool Allowed => Check.Allowed;

        public static RoomPartPlan Refused(string reason, int baseVersion, long netCost = 0, LayoutChange change = null) =>
            new(BuildCheck.No(reason, netCost), change, baseVersion, null, null);
    }
}