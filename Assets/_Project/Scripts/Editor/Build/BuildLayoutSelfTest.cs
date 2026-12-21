// Editor check of the build core: builds small layouts in memory and logs every case that doesn't behave as agreed.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class BuildLayoutSelfTest
    {
        private sealed class RefuseAll : IRoomChangeValidator
        {
            public string Check(in RoomChange change) => "Refused by the test validator.";
        }

        private static readonly List<string> Failures = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Build/Run Layout Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;

            var wall = Part("part_wall", 10, 0, 0, false);
            var door = Part("part_door", 30, 1, 2, false);
            var guildDoor = Part("part_guild_door", 50, 0, 4, true);
            try
            {
                Cases(wall, door, guildDoor);
            }
            finally
            {
                Object.DestroyImmediate(wall);
                Object.DestroyImmediate(door);
                Object.DestroyImmediate(guildDoor);
            }

            if (Failures.Count == 0)
                Debug.Log($"[Build self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Build self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // NOTE: A 2×2-module room at vertices (5,5)–(7,7) on a 30×30-module area, guild door on its south side (west half).
        private static void Cases(RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var grid = new BuildGrid(new RectInt(-60, -60, 120, 120), 4);
            var evaluator = new RoomChangeEvaluator(1f);
            var layout = new BuildingLayout();

            layout.Add(guildDoor, X(5, 5), 0);
            layout.Add(wall, X(6, 5), 0);
            layout.Add(wall, X(5, 7), 0);
            layout.Add(wall, X(6, 7), 0);
            layout.Add(wall, Z(5, 5), 0);
            layout.Add(wall, Z(5, 6), 0);
            layout.Add(wall, Z(7, 5), 0);
            layout.Add(wall, Z(7, 6), 0);
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);

            Expect(grid.FitsEvenly && grid.ModulesX == 30, "120×120 splits into 30×30 modules");
            Expect(map.Rooms.Count == 1, $"one room (got {map.Rooms.Count})");
            var room = map.Rooms.Count > 0 ? map.Rooms[0] : null;
            Expect(room is { Id: 1, CellArea: 64 } && room.Size == new Vector2Int(8, 8) && room.IsRectangular,
                "room 1 is 8×8 cells");
            Expect(room is { State: RoomState.Hallway } && map.GuildDoorRoom == room, "guild door reaches it; hallway");
            Expect(map.RoomOfCell(grid.ModuleOrigin(new Vector2Int(5, 5))) == room, "its first cell is in it");
            Expect(map.RoomOfCell(new Vector2Int(-61, 0)) == null, "a cell beyond the area is outside");

            // Split it with a wall line; the half holding module (5,5) keeps id 1 (tie → lower room index).
            var plan = Step(evaluator, layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(6, 5), V(6, 7), out var why), 1000, why);
            Expect(plan.Allowed && plan.Check.NetCost == 20, $"split wall allowed for 20g ({plan.Check.Reason})");
            Commit(plan, ref layout, ref map);
            Expect(map.Rooms.Count == 2, "split → two rooms");
            var west = map.RoomOfModule(new Vector2Int(5, 5));
            var east = map.RoomOfModule(new Vector2Int(6, 5));
            Expect(west is { Id: 1, State: RoomState.Hallway }, "west half keeps id 1, hallway");
            Expect(east is { Id: 2, State: RoomState.Unusable, HasDoor: false }, "east half is new, no door");

            // A door over the split wall: the wall comes back in full.
            layout.TryGet(Z(6, 5), out var splitWall);
            plan = Step(evaluator, layout, map, RoomPartPlanner.Place(layout, grid, door, Z(6, 5), wall, out why), 1000, why);
            Expect(plan.Allowed && plan.Check.NetCost == 20, $"door over a wall costs 30 − 10 (got {plan.Check.NetCost})");
            Commit(plan, ref layout, ref map);
            east = map.RoomOfModule(new Vector2Int(6, 5));
            Expect(east is { Id: 2, IsReachable: true, State: RoomState.Hallway }, "east half reachable");
            Expect(!layout.Contains(splitWall), "the replaced wall is gone");

            // Opening the outer wall would let the guild door face the outside on both sides.
            layout.TryGet(Z(5, 5), out var outerWall);
            plan = Step(evaluator, layout, map, RoomPartPlanner.Remove(layout, outerWall, out why), 1000, why);
            Expect(!plan.Allowed, "removing an outer wall of the guild door's room is refused");

            // Stubs: a wall chain going east from (7,7); the middle can't go (it'd strand the end), the end can.
            plan = Step(evaluator, layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(7, 7), V(9, 7), out why), 1000, why);
            Expect(plan.Allowed, $"stub chain allowed ({plan.Check.Reason})");
            Commit(plan, ref layout, ref map);
            layout.TryGet(X(7, 7), out var middle);
            layout.TryGet(X(8, 7), out var end);
            Expect(!Step(evaluator, layout, map, RoomPartPlanner.Remove(layout, middle, out why), 1000, why).Allowed,
                "removing a middle stub is refused");
            plan = Step(evaluator, layout, map, RoomPartPlanner.Remove(layout, end, out why), 0, why);
            Expect(plan.Allowed && plan.Check.NetCost == -10, $"removing the end stub refunds 10 (got {plan.Check.NetCost})");

            Expect(RoomPartPlanner.Place(layout, grid, wall, X(12, 12), wall, out why) == null, "a wall alone is refused");
            Expect(RoomPartPlanner.Drag(layout, grid, wall, V(7, 7), V(9, 9), out why) == null, "diagonal drags are refused");
            Expect(RoomPartPlanner.Place(layout, grid, wall, X(30, 0), wall, out why) == null, "an edge beyond the area is refused");
            Expect(RoomPartPlanner.Remove(layout, layout.GuildDoor, out why) == null, "the guild door can't be removed");

            // Moving the guild door to the north side (west half): a plain wall fills the old place.
            var oldDoorEdge = layout.GuildDoor.Edge;
            plan = Step(evaluator, layout, map, RoomPartPlanner.Place(layout, grid, guildDoor, X(5, 7), wall, out why), 1000, why);
            // NOTE: Starting parts were free, so the old door and the wall it lands on give nothing back: 50 + 10.
            Expect(plan.Allowed && plan.Check.NetCost == 60, $"moving the door costs 60 (got {plan.Check.NetCost})");
            Commit(plan, ref layout, ref map);
            Expect(layout.GuildDoor != null && layout.GuildDoor.Edge == X(5, 7), "the guild door moved");
            Expect(layout.TryGet(oldDoorEdge, out var filler) && filler.Data == wall, "a plain wall fills its old place");
            Expect(map.GuildDoorRoom is { Id: 1 }, "the guild door still leads into room 1");

            // A guild door between two rooms isn't allowed.
            plan = Step(evaluator, layout, map, RoomPartPlanner.Place(layout, grid, guildDoor, Z(6, 6), wall, out why), 1000, why);
            Expect(!plan.Allowed, "a guild door between two rooms is refused");

            // Gold, and the validator chain.
            plan = Step(evaluator, layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(7, 5), V(10, 5), out why), 29, why);
            Expect(!plan.Allowed && plan.Check.NetCost == 30, "a 30g line with 29g is refused");
            evaluator.AddValidator(new RefuseAll());
            plan = Step(evaluator, layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(7, 5), V(10, 5), out why), 1000, why);
            Expect(!plan.Allowed && plan.Check.Reason == "Refused by the test validator.", "validators can refuse");
        }

        private static RoomPartPlan Step(RoomChangeEvaluator evaluator, BuildingLayout layout, RoomMap map, LayoutChange change,
            long gold, string reason) => evaluator.Evaluate(layout, map, change, gold, reason);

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

        private static RoomPartData Part(string id, long cost, int openingStart, int openingLength, bool guildEntrance)
        {
            var part = ScriptableObject.CreateInstance<RoomPartData>();
            part.name = id;
            part.ApplyRecord(new RoomPartRecord(id, id, null, cost, null, openingStart, openingLength, guildEntrance));
            return part;
        }

        private static Vector2Int V(int x, int z) => new(x, z);
        private static ModuleEdge X(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.X);
        private static ModuleEdge Z(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.Z);
    }
}