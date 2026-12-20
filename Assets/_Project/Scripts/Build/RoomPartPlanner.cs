// Turns a player action (place one part, drag a wall line, remove a part) into the layout change it means. Only checks
// the action itself — rooms, the network and gold are RoomChangeEvaluator's job.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class RoomPartPlanner
    {
        // One part on one edge. A different part already there is replaced (refunded). Placing the guild door while the
        // guild has one moves it: the plain wall fills its old place.
        public static LayoutChange Place(BuildingLayout layout, BuildGrid grid, RoomPartData data, ModuleEdge edge,
            RoomPartData plainWall, out string reason)
        {
            reason = null;
            if (!data)
                return Fail("Nothing to place.", out reason);
            if (!grid.IsValid(edge))
                return Fail("That's outside the guild's grounds.", out reason);

            layout.TryGet(edge, out var existing);
            if (existing != null && existing.Data == data)
                return Fail("That's already built here.", out reason);
            switch (existing)
            {
                case { IsGuildEntrance: true }:
                    return Fail("Place the guild door somewhere else to move it.", out reason);
                case null when !Touches(layout, edge):
                    return Fail("It must connect to an existing wall.", out reason);
            }

            var change = new LayoutChange();
            if (existing != null)
                change.Remove(existing);

            var oldDoor = layout.GuildDoor;
            if (data.IsGuildEntrance && oldDoor != null)
            {
                if (!IsPlainWall(plainWall))
                    return Fail("No plain wall is set to fill the guild door's old place (GameConfig › Building).", out reason);
                change.Remove(oldDoor);
                change.Add(plainWall, oldDoor.Edge);
            }

            change.Add(data, edge);
            return change;
        }

        // A straight line of one part from vertex to vertex. Edges that already hold anything are skipped (a drag never
        // replaces), and the line must touch the existing walls somewhere.
        public static LayoutChange Drag(BuildingLayout layout, BuildGrid grid, RoomPartData data, Vector2Int from,
            Vector2Int to, out string reason)
        {
            reason = null;
            if (!data)
                return Fail("Nothing to place.", out reason);
            if (data.IsGuildEntrance)
                return Fail("The guild has only one door — place it on its own.", out reason);
            if (!grid.IsVertex(from) || !grid.IsVertex(to))
                return Fail("That's outside the guild's grounds.", out reason);

            var edges = new List<ModuleEdge>();
            if (!BuildGrid.LineEdges(from, to, edges))
                return Fail("Drag along a straight line.", out reason);

            var change = new LayoutChange();
            var touches = false;
            foreach (var edge in edges)
            {
                touches |= layout.TouchesVertex(edge.Vertex) || layout.TouchesVertex(edge.End);
                if (!layout.Has(edge))
                    change.Add(data, edge);
            }

            if (change.IsEmpty)
                return Fail("That's already built.", out reason);
            return !touches ? Fail("It must connect to an existing wall.", out reason) : change;
        }

        public static LayoutChange Remove(BuildingLayout layout, PlacedRoomPart part, out string reason)
        {
            reason = null;
            if (!layout.Contains(part))
                return Fail("Nothing to remove.", out reason);
            if (part.IsGuildEntrance)
                return Fail("The guild needs its door — place it somewhere else to move it.", out reason);

            var change = new LayoutChange();
            change.Remove(part);
            return change;
        }

        // NOTE: A part touches the network when either end vertex has a part on any edge.
        private static bool Touches(BuildingLayout layout, ModuleEdge edge) =>
            layout.TouchesVertex(edge.Vertex) || layout.TouchesVertex(edge.End);

        private static bool IsPlainWall(RoomPartData data) => data && !data.HasOpening && !data.IsGuildEntrance;

        private static LayoutChange Fail(string message, out string reason)
        {
            reason = message;
            return null;
        }
    }
}