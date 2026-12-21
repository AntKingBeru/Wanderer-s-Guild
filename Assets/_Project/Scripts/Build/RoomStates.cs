// Sets each room's state from its doors, its reachability and what's inside it — again whenever stations come or go.
namespace WanderersGuild
{
    public static class RoomStates
    {
        // NOTE: contents = null (for now): every reachable room with a door is a hallway.
        public static void Refresh(RoomMap map, IRoomContents contents)
        {
            foreach (var room in map.Rooms)
            {
                if (!room.HasDoor || !room.IsReachable)
                    room.State = RoomState.Unusable;
                else
                    room.State = contents != null && contents.HasStationIn(room) ? RoomState.Active : RoomState.Hallway;
            }
        }
    }
}