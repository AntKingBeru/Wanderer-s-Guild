// Whether a room's size suits a room station: its optional minimum and maximum (width × depth in cells, either way round).
using UnityEngine;

namespace WanderersGuild
{
    public static class StationRoomFit
    {
        // Null when it fits; otherwise the reason. roomSize: the room's bounding box (Room.Size).
        // NOTE: Both sizes are compared shorter side to shorter side, so a 4 × 8 room meets an 8 × 4 minimum.
        public static string Problem(RoomStationData station, Vector2Int roomSize)
        {
            var size = Sorted(roomSize);
            if (station.HasMinRoomSize)
            {
                var min = Sorted(station.MinRoomSize);
                if (size.x < min.x || size.y < min.y)
                    return $"The room is too small for the {station.DisplayName}.";
            }
            if (station.HasMaxRoomSize)
            {
                var max = Sorted(station.MaxRoomSize);
                if (size.x > max.x || size.y > max.y)
                    return $"The room is too big for the {station.DisplayName}.";
            }
            return null;
        }

        private static Vector2Int Sorted(Vector2Int size) => size.x <= size.y ? size : new Vector2Int(size.y, size.x);
    }
}