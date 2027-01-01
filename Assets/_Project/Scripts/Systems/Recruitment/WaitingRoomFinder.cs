// Where applicants wait: the Guild Hall (the room with the Reception Desk or Quest Board), or — before there is one — the
// room just behind the guild door.
using System;

namespace WanderersGuild
{
    // NOTE: Pure — reads a room map and a room-type lookup. A hall nobody can reach doesn't count; with several, the oldest
    // (lowest room id). Null = nowhere to wait (no guild door, or it opens onto nothing).
    public static class WaitingRoomFinder
    {
        public static Room Find(RoomMap map, Func<Room, RoomType> typeOf)
        {
            if (map == null || typeOf == null)
                return null;

            Room hall = null;
            foreach (var room in map.Rooms)
                if (room.State != RoomState.Unusable && typeOf(room) == RoomType.GuildHall && (hall == null || room.Id < hall.Id))
                    hall = room;
            return hall ?? map.GuildDoorRoom;
        }
    }
}