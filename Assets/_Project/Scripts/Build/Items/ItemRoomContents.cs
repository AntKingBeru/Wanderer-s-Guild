// Tells room states which rooms hold a room station (a reachable room with one is Active).
using System;
using System.Linq;

namespace WanderersGuild
{
    // NOTE: By cells, so it works for preview rooms too (their ids may be brand new). Set as the room-part evaluator's
    // Contents by ItemManager.
    public sealed class ItemRoomContents : IRoomContents
    {
        private readonly Func<ItemLayout> _items;
        private readonly BuildGrid _grid;

        public ItemRoomContents(Func<ItemLayout> items, BuildGrid grid)
        {
            _items = items;
            _grid = grid;
        }

        public bool HasStationIn(Room room)
        {
            var items = _items();
            return items != null && items.Items.Any(item => item.Data is RoomStationData && HasModule(room, _grid.ModuleOfCell(item.Rect.min)));
        }

        private static bool HasModule(Room room, UnityEngine.Vector2Int module) => room.Modules.Any(held => held == module);
    }
}