// Text for the build tools: costs and refunds on the cursor label, the toolbar and item menu buttons, and the hint line.
namespace WanderersGuild
{
    public static class BuildToolLabels
    {
        // "30g" to pay, "+10g" back, "Free".
        public static string Cost(long netCost) =>
            netCost > 0 ? $"{netCost:N0}g" : netCost < 0 ? $"+{-netCost:N0}g" : "Free";

        public static string Walls(int count, long netCost) =>
            count == 1 ? $"1 wall · {Cost(netCost)}" : $"{count} walls · {Cost(netCost)}";

        public static string Button(string name, RoomPartData part) =>
            part ? $"{name} · {Cost(part.Cost)}" : $"{name} · —";

        // An item menu button: "Table · 10g", or the rank that unlocks it.
        public static string Item(PlaceableData item, bool unlocked) =>
            unlocked ? $"{item.DisplayName} · {Cost(item.Cost)}" : $"{item.DisplayName} · Rank {item.UnlockRank}";

        public static string PickUp(PlaceableData item) => $"{item.DisplayName} · click to move";

        public static string Hint(BuildToolKind tool) => tool switch
        {
            BuildToolKind.Wall => "Drag to build walls · Esc cancel drag · Right-click back",
            BuildToolKind.Door => "Click next to a wall or on one · Right-click back",
            BuildToolKind.GuildDoor => "Click an outer wall · Right-click back",
            BuildToolKind.Remove => "Click an item, wall or door to remove it · Right-click back",
            BuildToolKind.PlaceItem => "Click to place · R turn · Right-click back",
            BuildToolKind.MoveItem => "Click to put it down · R turn · Esc / right-click put back",
            _ => "Click an item to move it · Z wall · X door · G guild door · I items · Del remove · B exit"
        };
    }
}