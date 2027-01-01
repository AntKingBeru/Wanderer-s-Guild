// What's inside rooms, as far as room states care.
namespace WanderersGuild
{
    public interface IRoomContents
    {
        // Whether a room station stands in the room (by its cells — room ids may be brand new in a preview).
        bool HasStationIn(Room room);
    }
}