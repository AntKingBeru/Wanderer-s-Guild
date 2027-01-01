// Writes the layout into a save: every part, one anchor module per room (so room ids come back), the home rooms' modules
// and the id counters.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public static class LayoutSaver
    {
        public static void WriteTo(GameSaveData data, BuildingLayout layout, RoomMap map)
        {
            var parts = new List<SavedRoomPart>(layout.Count);
            parts.AddRange(layout.Parts.Select(part => new SavedRoomPart(part.Id, part.Data.Id, part.Edge, part.Paid)));

            // NOTE: One module per room is enough — the matcher gives the room holding it the saved id.
            var anchors = new List<SavedRoomAnchor>(map.Rooms.Count);
            anchors.AddRange(from room in map.Rooms where room.Modules.Count > 0 select new SavedRoomAnchor(room.Id, room.Modules[0]));

            data.SetRoomParts(parts);
            data.NextRoomPartId = layout.NextId;
            data.SetRoomAnchors(anchors);
            data.NextRoomId = map.NextRoomId;
            data.SetHomeModules(map.HomeModules);
        }
    }
}