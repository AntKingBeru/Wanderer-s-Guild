// Build rule: a room-part change may not join rooms holding different kinds of stations, or resize a room beyond the size
// limits of a station in it.
using System;

namespace WanderersGuild
{
    // NOTE: A link in the room-part evaluator's validator chain, added by ItemManager after ItemsFitRule (which already
    // refuses changes that take an item's place).
    public sealed class RoomStationsRule : IRoomChangeValidator
    {
        private readonly Func<ItemLayout> _items;

        // items: the live item layout (ItemManager.Items).
        public RoomStationsRule(Func<ItemLayout> items) => _items = items;

        public string Check(in RoomChange change) => RoomStationsCheck.Problem(change.After, _items());
    }
}