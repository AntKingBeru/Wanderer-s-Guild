// Editor check of 3c: rooms reached through doors to the outside, the guild door's lane and its build rule, and the edge
// nav grid (walls, door openings, wall ends, paths). Logs every case that doesn't behave as agreed.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class BuildNavRulesSelfTest
    {
        private static readonly List<string> Failures = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Build/Run Nav Rules Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;

            var wall = Part("part_wall", 0, 0, false);
            var door = Part("part_door", 1, 2, false);
            var guildDoor = Part("part_guild_door", 0, 4, true);
            // NOTE: 30×30 modules; module (m) starts at cell −60 + 4m. Room 1 = modules (5..6, 5..6), room 2 = (7..8, 5..6).
            var grid = new BuildGrid(new RectInt(-60, -60, 120, 120), 4);
            try
            {
                ReachCases(grid, wall, door, guildDoor);
                LaneCases(grid, wall, door, guildDoor);
                LaneRuleCases(grid, wall, door, guildDoor);
                NavCases(grid, wall, door, guildDoor);
            }
            finally
            {
                Object.DestroyImmediate(wall);
                Object.DestroyImmediate(door);
                Object.DestroyImmediate(guildDoor);
            }

            if (Failures.Count == 0)
                Debug.Log($"[Build nav self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Build nav self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // Room 1 (south wall X(5,5) = 'south'), room 2 east of it (east wall Z(9,5) = 'east2'), wall between them = 'between'.
        private static BuildingLayout TwoRooms(RoomPartData south, RoomPartData west, RoomPartData between, RoomPartData east2,
            RoomPartData wall)
        {
            var layout = new BuildingLayout();
            layout.Add(south, X(5, 5), 0);
            layout.Add(wall, X(6, 5), 0);
            layout.Add(wall, X(5, 7), 0);
            layout.Add(wall, X(6, 7), 0);
            layout.Add(wall, Z(5, 5), 0);
            layout.Add(west, Z(5, 6), 0);
            layout.Add(between, Z(7, 5), 0);
            layout.Add(wall, Z(7, 6), 0);
            layout.Add(wall, X(7, 5), 0);
            layout.Add(wall, X(8, 5), 0);
            layout.Add(wall, X(7, 7), 0);
            layout.Add(wall, X(8, 7), 0);
            layout.Add(east2, Z(9, 5), 0);
            layout.Add(wall, Z(9, 6), 0);
            return layout;
        }

        // Doors to the outside are routes: the outside joins every room with a door to it.
        private static void ReachCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var layout = TwoRooms(guildDoor, wall, wall, door, wall);
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);
            Expect(map.RoomOfModule(V(7, 5)) is { IsReachable: true, State: RoomState.Hallway },
                "a room whose only door leads outside is reached through the outside");

            var homes = new List<Vector2Int> { V(5, 5) };
            layout = TwoRooms(wall, door, wall, door, wall);
            map = RoomMapBuilder.Build(layout, grid, null, 1, null, homes);
            Expect(map.RoomOfModule(V(7, 5))?.State == RoomState.Hallway,
                "before the guild door, a home room's door to the outside leads on to other rooms");

            layout = TwoRooms(wall, wall, wall, door, wall);
            map = RoomMapBuilder.Build(layout, grid, null, 1, null, homes);
            Expect(map.RoomOfModule(V(5, 5))?.State == RoomState.Hallway && map.RoomOfModule(V(7, 5))?.State == RoomState.Unusable,
                "a home room without a way out reaches nothing; the other room stays unusable");
        }

        private static void LaneCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var layout = TwoRooms(guildDoor, wall, door, wall, wall);
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);
            var found = GuildDoorLanes.TryFind(layout, map, out var lane);
            Expect(found && lane.InsideModule == V(5, 5) && lane.Outward == Vector2Int.down && lane.EndModule == V(5, 0),
                $"the lane runs from behind the guild door straight south to the edge ({lane.InsideModule} → {lane.EndModule})");
            Expect(lane.Cells.Equals(new RectInt(-40, -60, 4, 24)) && lane.InsideCell == V(-38, -40) && lane.ArrivalCell == V(-38, -60),
                $"lane cells, the cell inside the door and the arrival cell ({lane.InsideCell}, {lane.ArrivalCell})");
            Expect(lane.Contains(V(-38, -50)) && lane.Contains(V(-37, -37)) && !lane.Contains(V(-36, -50)) && !lane.Contains(V(-38, -36)),
                "the lane is 4 cells wide and reaches one module in");

            var none = TwoRooms(wall, wall, door, wall, wall);
            Expect(!GuildDoorLanes.TryFind(none, RoomMapBuilder.Build(none, grid, null, 1, null), out _), "no guild door, no lane");
        }

        private static void LaneRuleCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var evaluator = new RoomChangeEvaluator(1f);
            evaluator.AddValidator(new GuildDoorLaneRule());
            var layout = TwoRooms(guildDoor, wall, door, wall, wall);
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);

            var plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, wall, Z(5, 4), wall, out var why), 1000, why);
            Expect(plan.Allowed, $"a wall along the lane's side is allowed ({plan.Check.Reason})");
            Commit(plan, ref layout, ref map);

            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, wall, X(5, 4), wall, out why), 1000, why);
            Expect(!plan.Allowed && plan.Check.Reason == GuildDoorLaneRule.CrossingReason, "a wall across the lane is refused");

            // A stub north of room 1 that crosses where the guild door's lane would run if it moved there.
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(6, 7), V(6, 8), out why), 1000, why);
            Commit(plan, ref layout, ref map);
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, wall, X(5, 8), wall, out why), 1000, why);
            Expect(plan.Allowed, $"a wall off the current lane is allowed ({plan.Check.Reason})");
            Commit(plan, ref layout, ref map);

            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, guildDoor, X(5, 7), wall, out why), 1000, why);
            Expect(!plan.Allowed && plan.Check.Reason == GuildDoorLaneRule.DoorReason,
                $"the guild door can't move where its lane is blocked ({plan.Check.Reason})");

            layout.TryGet(X(5, 8), out var blocker);
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Remove(layout, blocker, out why), 1000, why);
            Expect(plan.Allowed, "removing parts is never refused by the lane");
        }

        private static void NavCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var layout = TwoRooms(guildDoor, wall, door, wall, wall);
            layout.Add(wall, Z(5, 4), 0); // A wall end outside, along x = −40 from z = −44 to −40.
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);
            var nav = new EdgeNavGrid();
            nav.Rebuild(layout, map);
            var room1 = map.RoomOfModule(V(5, 5));

            Expect(nav.RoomOf(V(-50, -50)) == EdgeNavGrid.OutsideId && nav.RoomOf(V(-38, -38)) == room1.Id &&
                   nav.RoomOf(V(-70, 0)) == EdgeNavGrid.NotWalkable && nav.CellCount == 120 * 120,
                "room cells carry their room's id, the outside 0, beyond the grounds −1");
            Expect(nav.CanStep(V(-40, -41), V(-40, -40)) && nav.CanStep(V(-37, -41), V(-37, -40)),
                "the guild door lets people through all 4 cells");
            Expect(!nav.CanStep(V(-38, -33), V(-38, -32)) && !nav.CanStep(V(-41, -35), V(-40, -35)), "walls block");
            Expect(!nav.CanStep(V(-33, -40), V(-32, -40)) && nav.CanStep(V(-33, -39), V(-32, -39)) &&
                   nav.CanStep(V(-32, -38), V(-33, -38)) && !nav.CanStep(V(-33, -37), V(-32, -37)),
                "a door lets people through its middle 2 cells only");
            Expect(!nav.CanStep(V(-41, -42), V(-40, -42)) && nav.RoomOf(V(-41, -42)) == nav.RoomOf(V(-40, -42)),
                "a wall outside blocks, though both sides are outside");

            var empty = new NavClearanceMap();
            Expect(!NavSteps.CanMoveDiagonal(nav, empty, V(-41, -43), V(-40, -42)) &&
                   NavSteps.CanMoveDiagonal(nav, empty, V(-50, -50), V(-49, -49)), "no diagonal steps across a wall");

            var walled = layout.Clone();
            walled.TryGet(Z(7, 5), out var link);
            walled.Remove(link);
            walled.Add(wall, Z(7, 5), 0);
            var walledNav = new EdgeNavGrid();
            walledNav.Rebuild(walled, RoomMapBuilder.Build(walled, grid, null, 1, null));
            Expect(nav.IsWalkable(V(-30, -38)) && !walledNav.IsWalkable(V(-30, -38)), "an unreachable room's cells aren't walkable");

            var clearance = new NavClearanceMap();
            clearance.Rebuild(nav, null, new List<NavObstacle>(), 0f, new[] { 0.8f, 0.3f });
            Expect(clearance.DistanceToEdge(V(-41, -42)) == 1 && clearance.DistanceToEdge(V(-10, -10)) == 0,
                "cells beside a wall outside keep their distance; the open grounds don't");

            var pathfinder = new GridPathfinder();
            var path = new List<Vector2Int>();
            var found = pathfinder.TryFind(nav, clearance, V(-38, -55), V(-30, -38), 20000, path);
            Expect(found && path.Count > 0 && path[^1] == V(-30, -38), "a path from the grounds through both doors into room 2");
            Expect(found && IsLegal(nav, clearance, V(-38, -55), path), "every step of it is legal (walls, door openings)");

            found = pathfinder.TryFind(nav, clearance, V(-42, -42), V(-39, -42), 20000, path);
            Expect(found && IsLegal(nav, clearance, V(-42, -42), path) && path.Count > 3, "paths walk around a wall's end");

            Expect(nav.TryNearest(V(-100, -38), out var nearest) && nearest == V(-60, -38), "a cell beyond the grounds snaps onto them");
        }

        private static bool IsLegal(INavGrid nav, NavClearanceMap clearance, Vector2Int start, List<Vector2Int> path)
        {
            var previous = start;
            foreach (var cell in path)
            {
                var straight = Mathf.Abs(cell.x - previous.x) + Mathf.Abs(cell.y - previous.y) == 1;
                if (straight ? !NavSteps.CanMoveStraight(nav, clearance, previous, cell)
                        : !NavSteps.CanMoveDiagonal(nav, clearance, previous, cell))
                    return false;
                previous = cell;
            }
            return true;
        }

        private static void Commit(RoomPartPlan plan, ref BuildingLayout layout, ref RoomMap map)
        {
            if (!plan.Allowed || plan.BaseVersion != layout.Version)
                return;
            layout = plan.Preview;
            map = plan.After;
        }

        private static void Expect(bool condition, string what)
        {
            _checks++;
            if (!condition)
                Failures.Add(" - " + what);
        }

        private static RoomPartData Part(string id, int openingStart, int openingLength, bool guildEntrance)
        {
            var part = ScriptableObject.CreateInstance<RoomPartData>();
            part.name = id;
            part.ApplyRecord(new RoomPartRecord(id, id, null, 10, null, openingStart, openingLength, guildEntrance));
            return part;
        }

        private static Vector2Int V(int x, int z) => new(x, z);
        private static ModuleEdge X(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.X);
        private static ModuleEdge Z(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.Z);
    }
}