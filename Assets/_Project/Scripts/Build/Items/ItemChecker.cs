// Checks one item in one place against the building and the other items: the right surface, inside one room with no wall
// through it, a wall behind it, doorways and the lane clear, nothing in its spot, and the room's floor still in one piece.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ItemChecker
    {
        public const string WrongWall = "This goes on a wall.";
        public const string WrongFloor = "This goes on the floor.";
        public const string NotOnItems = "This can't go on other items.";
        public const string NoHost = "There's nothing here to put it on.";
        public const string HostCantHold = "Nothing can go on that.";
        public const string OffHost = "It doesn't fit on top of that.";
        public const string NotInRoom = "It must stand inside one room.";
        public const string NoWall = "It needs a wall behind it.";
        public const string WallInWay = "A wall is in the way.";
        public const string Doorway = "Keep doorways clear.";
        public const string Lane = "Keep the way from the guild door clear.";
        public const string Taken = "Something is already there.";
        public const string CutsOff = "That would cut part of the room off.";

        private static readonly List<Vector2Int> Scratch = new();

        // Null when it fits; otherwise why not. ignoreId: the item's own id when it's being moved (or re-checked) — it
        // doesn't clash with itself.
        public static string Problem(ItemSiteContext site, PlaceableData data, ItemPlacement placement, int ignoreId = 0)
        {
            var surface = SurfaceProblem(data, placement.Surface);
            if (surface != null)
                return surface;

            var rect = ItemFootprint.Rect(data, placement);
            if (placement.Surface == ItemSurface.OnItem)
                return HostProblem(site, placement.HostId, rect, ignoreId) ??
                       (site.Occupancy.Clashes(data, placement, rect, ignoreId) ? Taken : null);

            var room = RoomCovering(site.Map, rect);
            if (room == null)
                return NotInRoom;
            if (CrossesPart(site, rect))
                return WallInWay;
            if (placement.Surface == ItemSurface.Wall && !HasWallBehind(site, rect, placement.Rotation))
                return NoWall;

            var blocks = ItemFootprint.BlocksFloor(data, placement);
            switch (blocks)
            {
                case true when Touches(rect, site.DoorFronts.Contains):
                    return Doorway;
                case true when site.HasLane && Touches(rect, site.Lane.Contains):
                    return Lane;
            }

            if (site.Occupancy.Clashes(data, placement, rect, ignoreId))
                return Taken;

            // NOTE: The room's floor with this item's cells added (and its old cells, when moving, freed).
            if (blocks && !RoomFloorConnectivity.IsConnected(room, site.Layout, site.Grid,
                    cell => rect.Contains(cell) || IsSolidOther(site, cell, ignoreId)))
                return CutsOff;
            return null;
        }

        // The room every cell of the rect is in; null when any cell is outside or in another room.
        public static Room RoomCovering(RoomMap map, RectInt rect)
        {
            Room room = null;
            for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                {
                    var here = map.RoomOfCell(new Vector2Int(x, y));
                    if (here == null || (room != null && here != room))
                        return null;
                    room = here;
                }
            return room;
        }

        private static string SurfaceProblem(PlaceableData data, ItemSurface surface)
        {
            return surface switch
            {
                ItemSurface.OnItem => data.CanGoOnItems ? null : NotOnItems,
                ItemSurface.Wall => data.Mount == PlaceableMount.Wall ? null : WrongFloor,
                _ => data.Mount == PlaceableMount.Floor ? null : WrongWall
            };
        }

        // NOTE: Only one level of stacking — the host stands on the floor or a wall, never on another item.
        private static string HostProblem(ItemSiteContext site, int hostId, RectInt rect, int ignoreId)
        {
            if (hostId == ignoreId || !site.Items.TryGet(hostId, out var host))
                return NoHost;
            if (!host.Data || !host.Data.CanHoldItems || host.Placement.Surface == ItemSurface.OnItem)
                return HostCantHold;
            var top = host.Rect;
            return rect.xMin >= top.xMin && rect.yMin >= top.yMin && rect.xMax <= top.xMax && rect.yMax <= top.yMax
                ? null
                : OffHost;
        }

        // NOTE: Every cell along the item's back needs a solid stretch of wall behind it (not a door's opening).
        private static bool HasWallBehind(ItemSiteContext site, RectInt rect, int rotation)
        {
            var back = ItemFootprint.BackDirection(rotation);
            ItemFootprint.BackCells(rect, rotation, Scratch);
            return Scratch.All(cell => PartCrossing.IsSolidWall(site.Layout, site.Grid, cell, cell + back, out _));
        }

        // NOTE: A room's own walls can stand inside it (a partition with a gap) — no item may straddle one, door or wall.
        private static bool CrossesPart(ItemSiteContext site, RectInt rect)
        {
            for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                {
                    var cell = new Vector2Int(x, y);
                    if (x + 1 < rect.xMax && HasPartBetween(site, cell, cell + Vector2Int.right))
                        return true;
                    if (y + 1 < rect.yMax && HasPartBetween(site, cell, cell + Vector2Int.up))
                        return true;
                }
            return false;
        }

        private static bool HasPartBetween(ItemSiteContext site, Vector2Int a, Vector2Int b) =>
            PartCrossing.EdgeBetween(site.Grid, a, b, out var edge, out _) && site.Layout.Has(edge);

        private static bool IsSolidOther(ItemSiteContext site, Vector2Int cell, int ignoreId)
        {
            var owner = site.Occupancy.SolidAt(cell);
            return owner != 0 && owner != ignoreId;
        }

        private static bool Touches(RectInt rect, System.Func<Vector2Int, bool> test)
        {
            for (var y = rect.yMin; y < rect.yMax; y++)
                for (var x = rect.xMin; x < rect.xMax; x++)
                    if (test(new Vector2Int(x, y)))
                        return true;
            return false;
        }
    }
}