// Sets each room's state from its reachability and what's inside it — again whenever stations come or go.
namespace WanderersGuild
{
    public static class RoomStates
    {
        // NOTE: Reachability already covers doors (a room is only reached through one, or is a home room).
        // contents = null (for now): every reachable room is a hallway.
        public static void Refresh(RoomMap map, IRoomContents contents)
        {
            foreach (var room in map.Rooms)
            {
                if (!room.IsReachable)
                    room.State = RoomState.Unusable;
                else
                    room.State = contents != null && contents.HasStationIn(room) ? RoomState.Active : RoomState.Hallway;
            }
        }
    }
}