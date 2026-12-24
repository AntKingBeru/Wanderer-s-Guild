// Editor check of 3b's rules: starting-layout validation, home rooms before the guild door, the cutaway, pillar/floor
// placement, saved room ids and the world ↔ edge maths. Logs every case that doesn't behave as agreed.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class BuildViewRulesSelfTest
    {
        private static readonly List<string> Failures = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Build/Run View Rules Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;

            var wall = Part("part_wall", 0, 0, false);
            var door = Part("part_door", 1, 2, false);
            var guildDoor = Part("part_guild_door", 0, 4, true);
            var grid = new BuildGrid(new RectInt(-60, -60, 120, 120), 4);
            try
            {
                ValidatorCases(grid, wall, door, guildDoor);
                HomeCases(grid, wall, door,  guildDoor);
                CutawayCases(grid, wall, guildDoor);
                SaveCases(grid, wall, door, guildDoor);
                WorldCases(grid);
            }
            finally
            {
                Object.DestroyImmediate(wall);
                Object.DestroyImmediate(door);
                Object.DestroyImmediate(guildDoor);
            }

            if (Failures.Count == 0)
                Debug.Log($"[Build view self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Build view self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // A 2×2-module room at vertices (5,5)–(7,7), guild door on the south side's west half.
        private static List<LayoutPieceEntry> Room(RoomPartData wall, RoomPartData guildDoor)
        {
            return new List<LayoutPieceEntry>
            {
                new(guildDoor, X(5, 5)), new(wall, X(6, 5)), new(wall, X(5, 7)), new(wall, X(6, 7)),
                new(wall, Z(5, 5)), new(wall, Z(5, 6)), new(wall, Z(7, 5)), new(wall, Z(7, 6))
            };
        }

        private static void ValidatorCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var report = StartingLayoutValidator.Validate(Room(wall, guildDoor), grid);
            Expect(report.IsValid && report.Warnings.Count == 0, $"the 2×2 room is valid ({report})");
            Expect(BuildPieceLayout.FloorModules(report.Map).Count == 4, "4 floor tiles");
            Expect(BuildPieceLayout.PillarVertices(report.Layout).Count == 4, "4 pillars — corners only, none between straight walls");

            // The real starting layout: an office with no guild door (it's an objective). Every room it encloses is a home room.
            var office = StartingLayoutValidator.Validate(Room(wall, wall), grid);
            Expect(office.IsValid && office.HomeModules.Length == 1 && office.Map.Rooms[0].IsHome &&
                   office.Map.Rooms[0].State == RoomState.Hallway, $"an office without a guild door is valid and usable ({office})");

            var twoDoors = Room(wall, guildDoor);
            twoDoors[1] = new LayoutPieceEntry(guildDoor, X(6, 5));
            Expect(!StartingLayoutValidator.Validate(twoDoors, grid).IsValid, "two guild doors are refused");

            var alone = Room(wall, guildDoor);
            alone.Add(new LayoutPieceEntry(wall, X(12, 12)));
            Expect(!StartingLayoutValidator.Validate(alone, grid).IsValid, "a part standing alone is refused");

            var doubled = Room(wall, guildDoor);
            doubled.Add(new LayoutPieceEntry(door, X(6, 5)));
            Expect(!StartingLayoutValidator.Validate(doubled, grid).IsValid, "two parts on one edge are refused");

            var outside = Room(wall, guildDoor);
            outside.Add(new LayoutPieceEntry(wall, X(30, 7)));
            Expect(!StartingLayoutValidator.Validate(outside, grid).IsValid, "a part beyond the area is refused");

            var open = Room(wall, guildDoor);
            open.RemoveAt(7);
            Expect(!StartingLayoutValidator.Validate(open, grid).IsValid, "an open room (no enclosure) is refused");

                        var split = Room(wall, guildDoor);
            split.Add(new LayoutPieceEntry(wall, Z(6, 5)));
            split.Add(new LayoutPieceEntry(wall, Z(6, 6)));
            var splitReport = StartingLayoutValidator.Validate(split, grid);
            Expect(splitReport.IsValid && splitReport.Warnings.Count == 1, "with a guild door, a room it can't reach is a warning");

            var twoRooms = Room(wall, wall);
            twoRooms.Add(new LayoutPieceEntry(wall, Z(6, 5)));
            twoRooms.Add(new LayoutPieceEntry(wall, Z(6, 6)));
            var homes = StartingLayoutValidator.Validate(twoRooms, grid);
            Expect(homes.IsValid && homes.Warnings.Count == 0 && homes.HomeModules.Length == 2,
                "without a guild door, every starting room is a home room");
            
            // The split wall meets the outer walls in two T-junctions; its own middle joint (straight) gets no pillar.
            var pillars = BuildPieceLayout.PillarVertices(homes.Layout);
            Expect(pillars.Count == 6 && pillars.Contains(V(6, 5)) && pillars.Contains(V(6, 7)) && !pillars.Contains(V(6, 6)),
                "pillars on corners and T-junctions only");

            var stub = Room(wall, wall);
            stub.Add(new LayoutPieceEntry(wall, X(7, 7)));
            Expect(!BuildPieceLayout.PillarVertices(StartingLayoutValidator.Validate(stub, grid).Layout).Contains(V(8, 7)),
                "a loose wall end gets no pillar");
        }

        // Before the guild door, rooms are reached from the home rooms; once it exists, only from it.
        private static void HomeCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var evaluator = new RoomChangeEvaluator(1f);
            var start = StartingLayoutValidator.Validate(Room(wall, wall), grid);
            var layout = start.Layout;
            var map = start.Map;

            // A new room east of the office, joined by a door: reachable from the office.
            var plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(7, 7), V(9, 7), out var why), 1000, why);
            layout = plan.Preview; map = plan.After;
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(7, 5), V(9, 5), out why), 1000, why);
            layout = plan.Preview; map = plan.After;
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Drag(layout, grid, wall, V(9, 5), V(9, 7), out why), 1000, why);
            layout = plan.Preview; map = plan.After;
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, door, Z(7, 5), wall, out why), 1000, why);
            Expect(plan.Allowed, $"the new room and its door are allowed ({plan.Check.Reason})");
            layout = plan.Preview; map = plan.After;
            var east = map.RoomOfModule(V(7, 5));
            Expect(east is { IsHome: false, State: RoomState.Hallway } && map.HomeModules.Count == 1,
                "a room joined to the office by a door is usable before the guild door");

            // The guild door on the new room's east wall: reaching now starts there, and still reaches the office.
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, guildDoor, Z(9, 5), wall, out why), 1000, why);
            Expect(plan.Allowed, $"the first guild door is allowed ({plan.Check.Reason})");
            layout = plan.Preview; map = plan.After;
            Expect(map.HasGuildDoor && map.GuildDoorRoom == map.RoomOfModule(V(8, 5)) &&
                   map.RoomOfModule(V(5, 5)).State == RoomState.Hallway, "with the guild door, the office is reached through it");

            // Walling the office off from it makes the office unusable, home or not.
            layout.TryGet(Z(7, 5), out var linkDoor);
            plan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, wall, Z(7, 5), wall, out why), 1000, why);
            Expect(plan.Allowed && plan.After.RoomOfModule(V(5, 5)).State == RoomState.Unusable && linkDoor != null,
                "after the guild door, an office it can't reach is unusable");
        }

        private static void CutawayCases(BuildGrid grid, RoomPartData wall, RoomPartData guildDoor)
        {
            var report = StartingLayoutValidator.Validate(Room(wall, guildDoor), grid);
            var north = new Vector2(0f, 1f);
            Expect(CutawayRules.ShouldCut(X(5, 5), report.Map, north, 0.2f), "looking north, the south wall is cut");
            Expect(!CutawayRules.ShouldCut(X(5, 7), report.Map, north, 0.2f), "looking north, the north wall stays");
            Expect(!CutawayRules.ShouldCut(Z(5, 5), report.Map, north, 0.2f), "looking north, side walls stay");

            var northEast = new Vector2(0.7f, 0.7f);
            var cut = CutawayRules.CutEdges(report.Layout, report.Map, northEast, 0.2f);
            Expect(cut.Count == 4 && cut.Contains(Z(5, 6)) && cut.Contains(X(6, 5)), "looking north-east, south and west walls are cut");
            var scratch = new List<ModuleEdge>();
            Expect(CutawayRules.IsPillarCut(V(5, 7), cut, scratch) && !CutawayRules.IsPillarCut(V(7, 7), cut, scratch),
                "pillars follow their walls");

            Expect(CutawayRules.ViewKey(new Vector2(0.1f, 1f), 0.2f) == CutawayRules.ViewKey(north, 0.2f),
                "a small turn keeps the same view key");
            Expect(CutawayRules.ViewKey(northEast, 0.2f) != CutawayRules.ViewKey(north, 0.2f), "a big turn changes it");
        }

        private static void SaveCases(BuildGrid grid, RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var pieces = Room(wall, guildDoor);
            pieces.Add(new LayoutPieceEntry(door, Z(6, 5)));
            pieces.Add(new LayoutPieceEntry(wall, Z(6, 6)));
            var layout = StartingLayoutValidator.Validate(pieces, grid).Layout;

            // Ids out of the natural order: the east half is room 7, the west half room 3.
            var map = RoomMapBuilder.Build(layout, grid, new Dictionary<Vector2Int, int> { { V(6, 5), 7 }, { V(5, 5), 3 } }, 9, null);
            var anchors = map.Rooms.Select(room => new SavedRoomAnchor(room.Id, room.Modules[0])).ToList();

            var reloaded = RoomMapBuilder.Build(layout, grid, LayoutLoader.Anchors(anchors), map.NextRoomId, null);
            Expect(reloaded.RoomOfModule(V(6, 6))?.Id == 7 && reloaded.RoomOfModule(V(5, 6))?.Id == 3 && reloaded.NextRoomId == 9,
                "saved anchors bring room ids back");

            var saved = layout.Parts.Select(part => new SavedRoomPart(part.Id, part.Data.Id, part.Edge, 15)).ToList();
            var lookup = new Dictionary<string, RoomPartData> { { wall.Id, wall }, { door.Id, door }, { guildDoor.Id, guildDoor } };
            var restored = LayoutLoader.FromSave(saved, 40, lookup.GetValueOrDefault);
            Expect(restored.Count == layout.Count && restored.NextId == 40 && restored.GuildDoor != null, "parts come back from a save");
            Expect(restored.TryGet(Z(6, 5), out var restoredDoor) && restoredDoor.Paid == 15 && restoredDoor.Data == door,
                "a saved part keeps its type and what was paid");
        }

        private static void WorldCases(BuildGrid build)
        {
            var host = new GameObject("Build self-test grid");
            try
            {
                var grid = host.AddComponent<Grid>();
                grid.cellSwizzle = GridLayout.CellSwizzle.XZY;
                var space = new BuildWorldSpace(grid, build);

                var centre = space.EdgeCentre(X(5, 5)); // cells (-38, -40)
                Expect(Near(centre, new Vector3(-38f, 0f, -40f)), $"an X edge's centre (got {centre})");
                Expect(space.TryEdgeAt(centre, Vector3.right, out var edge, out var distance, out var angle) && edge == X(5, 5) &&
                       distance < 0.01f && angle < 0.5f, "a part on that spot is found on its edge");
                Expect(space.TryEdgeAt(new Vector3(-40f, 0f, -37.6f), new Vector3(0.02f, 0f, -1f), out edge, out distance, out _) &&
                       edge == Z(5, 5) && distance is > 0.3f and < 0.5f, "a nearly placed Z part finds its edge and how far off it is");
                Expect(Near(space.ModuleCentre(V(0, 0)), new Vector3(-58f, 0f, -58f)), "a module's centre");
                Expect(Near(space.VertexPosition(V(30, 30)), new Vector3(60f, 0f, 60f)), "the far corner vertex");
                // Two Z walls one module apart, both exactly half a module off on x and z: different edges, same offset.
                space.TryEdgeAt(new Vector3(-42f, 0f, -40f), Vector3.forward, out var first, out _, out _);
                space.TryEdgeAt(new Vector3(-42f, 0f, -36f), Vector3.forward, out var second, out _, out _);
                Expect(first != second && first == Z(5, 5) && second == Z(5, 6), $"half-off walls keep their own edges ({first}, {second})");
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }

        private static bool Near(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1e-4f;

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