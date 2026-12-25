// Works out where each designer item stands (cells, turn, surface, the item it stands on) from its transform, measures how
// far it is from that exact pose, snaps items onto it, and lists them hosts-first for the capture.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class LayoutItemLocator
    {
        private const float Lifted = 0.01f; // NOTE: Units above the floor that count as standing on something.

        public static void Locate(List<ScannedItem> items, BuildWorldSpace space, float wallThickness)
        {
            foreach (var item in items)
                Place(item, space, wallThickness);
            foreach (var item in items)
                FindHost(item, items, space);
            foreach (var item in items)
                Measure(item, space, wallThickness);
        }

        // Moves every item that isn't exactly on its spot onto it (undoable). Call Locate first. Returns how many moved.
        public static int Snap(List<ScannedItem> items)
        {
            var moved = 0;
            foreach (var item in items.Where(item => item.HasPlace && !item.IsSnapped))
            {
                Undo.RecordObject(item.Target.transform, "Snap Layout Items");
                item.Target.transform.SetPositionAndRotation(item.IdealPosition, item.IdealRotation);
                moved++;
            }
            return moved;
        }

        // NOTE: Hosts first, then what stands on them; a HostId is the host's place in this list (starting items get ids
        // 1, 2, 3… in list order).
        public static List<LayoutItemEntry> Entries(List<ScannedItem> items)
        {
            var ordered = items.Where(item => item.Surface != ItemSurface.OnItem)
                .Concat(items.Where(item => item.Surface == ItemSurface.OnItem)).ToList();
            var entries = new List<LayoutItemEntry>(ordered.Count);
            entries.AddRange(from item in ordered let hostId = item.Host != null ?
                ordered.IndexOf(item.Host) + 1 :
                0 select new LayoutItemEntry(item.Item, new ItemPlacement(item.Surface, item.Origin, item.Rotation, hostId)));
            return entries;
        }

        // NOTE: The turn whose back best faces away from the item's forward; floor items from their center, wall items from
        // the middle of their back (the pose ItemPose gives them). Halves round up.
        private static void Place(ScannedItem item, BuildWorldSpace space, float wallThickness)
        {
            item.Host = null;
            item.Problem = null;
            var transform = item.Target.transform;
            var facing = new Vector3(transform.forward.x, 0f, transform.forward.z);
            item.HasPlace = facing.sqrMagnitude > 1e-6f;
            if (!item.HasPlace)
            {
                item.Problem = $"'{item.Target.name}' isn't standing upright.";
                return;
            }

            var bestAngle = float.MaxValue;
            for (var rotation = 0; rotation < 4; rotation++)
            {
                var angle = Vector3.Angle(space.CellDirection(ItemFootprint.BackDirection(rotation)), -facing);
                if (angle >= bestAngle)
                    continue;
                bestAngle = angle;
                item.Rotation = rotation;
            }
            item.AngleError = bestAngle;

            var size = ItemFootprint.TurnedSize(item.Item, item.Rotation);
            item.Surface = item.Item.Mount == PlaceableMount.Wall ? ItemSurface.Wall : ItemSurface.Floor;
            Vector2 centre;
            if (item.Surface == ItemSurface.Wall)
            {
                var back = ItemFootprint.BackDirection(item.Rotation);
                var edge = space.ToCell(transform.position + space.CellDirection(back) * (wallThickness * 0.5f));
                var depth = back.x != 0 ? size.x : size.y;
                centre = edge - (Vector2)back * (depth * 0.5f);
            }
            else
            {
                centre = space.ToCell(transform.position);
            }

            var min = centre - (Vector2)size * 0.5f;
            item.Origin = new Vector2Int(Mathf.FloorToInt(min.x + 0.5f), Mathf.FloorToInt(min.y + 0.5f));
        }

        // NOTE: A lifted decoration or light stands on the item under it that can hold items and covers its cells; with no
        // such item, Snap puts it back down.
        private static void FindHost(ScannedItem item, List<ScannedItem> items, BuildWorldSpace space)
        {
            if (!item.HasPlace || !item.Item.CanGoOnItems)
                return;
            var floor = space.CellPoint(Vector2.zero).y;
            if (item.Target.transform.position.y <= floor + Lifted)
                return;

            var rect = item.Rect;
            foreach (var other in from other in items
                     where other != item && other.HasPlace && other.Item.CanHoldItems && (!other.Item.CanGoOnItems || !IsLifted(other, floor))
                     let top = other.Rect where rect.xMin >= top.xMin && rect.yMin >= top.yMin && rect.xMax <= top.xMax && rect.yMax <= top.yMax select other)
            {
                item.Surface = ItemSurface.OnItem;
                item.Host = other;
                return;
            }
        }

        private static bool IsLifted(ScannedItem item, float floor) => item.Target.transform.position.y > floor + Lifted;

        private static void Measure(ScannedItem item, BuildWorldSpace space, float wallThickness)
        {
            if (!item.HasPlace)
                return;

            ItemPose.Get(item.AsPlaced(), item.Host?.AsPlaced(), space, wallThickness, out var position, out var rotation);
            item.IdealPosition = position;
            item.IdealRotation = rotation;

            var transform = item.Target.transform;
            item.DistanceError = Vector2.Distance(space.ToCell(position), space.ToCell(transform.position));
            item.HeightError = Mathf.Abs(position.y - transform.position.y);
            if (!item.IsSnapped)
                item.Problem = $"'{item.Target.name}' is off its spot by {item.DistanceError:0.##} cells / {item.AngleError:0.#}° " +
                               "(use Snap).";
        }
    }
}