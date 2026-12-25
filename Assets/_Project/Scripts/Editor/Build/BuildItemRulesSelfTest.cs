// Editor check of 3d-1: item placement (surfaces, rooms, walls, doorways, the guild door's lane, clashes, cut-off floors,
// items on items), moves and removals, room-part changes around items, Active rooms and saving.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class BuildItemRulesSelfTest
    {
        private static readonly List<string> Failures = new();
        private static readonly List<Object> Made = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Build/Run Item Rules Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;
            try
            {
                Cases();
            }
            finally
            {
                foreach (var made in Made)
                    Object.DestroyImmediate(made);
                Made.Clear();
            }

            if (Failures.Count == 0)
                Debug.Log($"[Build item self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Build item self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // NOTE: 30×30 modules (module m starts at cell −60 + 4m). Room A = cells x −40...−33, z −40...−33, guild door on its south
        // wall's west half (lane x −40...−37); room B = x −32...−25, joined to A by a door (opening z −39, −38).
        private static void Cases()
        {
            var wall = Part("part_wall", 0, 0, false);
            var door = Part("part_door", 1, 2, false);
            var guildDoor = Part("part_guild_door", 0, 4, true);
            var grid = new BuildGrid(new RectInt(-60, -60, 120, 120), 4);
            var layout = TwoRooms(wall, door, guildDoor);
            var map = RoomMapBuilder.Build(layout, grid, null, 1, null);

            var table = Item<FurnitureData>("table", PlaceableMount.Floor, new Vector2Int(2, 1), 10, surface: 0.8f);
            var board = Item<RoomStationData>("board", PlaceableMount.Wall, new Vector2Int(2, 0), 20);
            var rug = Item<DecorationData>("rug", PlaceableMount.Floor, new Vector2Int(2, 2), 5, walkable: true);
            var candle = Item<LightData>("candle", PlaceableMount.Floor, Vector2Int.one, 3);
            candle.SetCanGoOnItems(true);
            var locked = Item<DecorationData>("statue", PlaceableMount.Floor, Vector2Int.one, 3, GuildRank.C);
            var desk = Item<RoomStationData>("desk", PlaceableMount.Floor, Vector2Int.one, 15);

            var items = new ItemLayout();

            // Floor items: rooms, the lane, doorways, clashes.
            var plan = Plan(layout, map, items, ItemRequest.Place(table, Floor(-36, -36)));
            Expect(plan.Allowed && plan.Check.NetCost == 10, $"a table in room A costs 10 ({plan.Check.Reason})");
            items = plan.Preview;
            var tableId = plan.Item.Id;
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-36, -36))), ItemChecker.Taken, "two tables in one spot");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-33, -35))), ItemChecker.NotInRoom, "a table across two rooms");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-50, -50))), ItemChecker.NotInRoom, "a table outside");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-39, -38))), ItemChecker.Lane, "a table in the guild door's lane");
            plan = Plan(layout, map, items, ItemRequest.Place(rug, Floor(-39, -38)));
            Expect(plan.Allowed, $"a rug may lie in the lane ({plan.Check.Reason})");
            items = plan.Preview;
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-34, -39))), ItemChecker.Doorway, "a table in front of a door");
            Expect(Plan(layout, map, items, ItemRequest.Place(rug, Floor(-34, -39))).Allowed, "a rug in front of a door");

            // Wall items.
            plan = Plan(layout, map, items, ItemRequest.Place(board, Wall(-36, -40, 0)));
            Expect(plan.Allowed, $"a board on room A's south wall ({plan.Check.Reason})");
            items = plan.Preview;
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(board, Wall(-38, -40, 0))), ItemChecker.NoWall, "a board over the guild door");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(board, Wall(-36, -37, 0))), ItemChecker.NoWall, "a board mid-room");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(board, Floor(-36, -34))), ItemChecker.WrongWall, "a board on the floor");
            Expect(Plan(layout, map, items, ItemRequest.Place(board, Wall(-40, -34, 1))).Allowed, "a board turned onto the west wall");

            // Items on items.
            plan = Plan(layout, map, items, ItemRequest.Place(candle, OnItem(-36, -36, tableId)));
            Expect(plan.Allowed, $"a candle on the table ({plan.Check.Reason})");
            items = plan.Preview;
            var candleId = plan.Item.Id;
            var boardId = FindId(items, board);
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(candle, OnItem(-36, -36, tableId))), ItemChecker.Taken, "two candles in one spot");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, OnItem(-35, -36, tableId))), ItemChecker.NotOnItems, "a table on a table");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(candle, OnItem(-36, -40, boardId))), ItemChecker.HostCantHold, "a candle on a board");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(candle, OnItem(-34, -36, tableId))), ItemChecker.OffHost, "a candle beside the table's top");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Remove(tableId)), ItemPlanner.HoldsItems, "removing a table with a candle on it");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Move(tableId, Floor(-36, -34))), ItemPlanner.HoldsItems, "moving it");

            // Unlocks and gold.
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(locked, Floor(-36, -34))), "Unlocks at guild rank C.", "a rank C item at rank F");
            Expect(Plan(layout, map, items, ItemRequest.Place(locked, Floor(-36, -34)), GuildRank.C).Allowed, "it at rank C");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-36, -34)), GuildRank.F, 5), ItemPlanner.NotEnoughGold, "a 10g table with 5g");

            // A row of tables across room B: the fourth would cut its north side off.
            items = new[] { -32, -30, -28 }.Aggregate(items, (current1, x) => Plan(layout, map, current1, ItemRequest.Place(table, Floor(x, -36))).Preview ?? current1);
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(table, Floor(-26, -36))), ItemChecker.CutsOff, "a table that cuts a room in two");

            // Moving and removing.
            plan = Plan(layout, map, items, ItemRequest.Move(candleId, Floor(-38, -34)));
            Expect(plan.Allowed && plan.Check.NetCost == 0, $"moving the candle to the floor is free ({plan.Check.Reason})");
            items = plan.Preview;
            plan = Plan(layout, map, items, ItemRequest.Remove(tableId));
            Expect(plan.Allowed && plan.Check.NetCost == -5, $"removing the table refunds half (got {plan.Check.NetCost})");
            items = plan.Preview;

            // Room-part changes around items.
            items = Plan(layout, map, items, ItemRequest.Place(table, Floor(-37, -34))).Preview ?? items; // Across a module line.
            var evaluator = new RoomChangeEvaluator(1f);
            var current = items;
            evaluator.AddValidator(new ItemsFitRule(() => current));
            var partPlan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, door, X(6, 5), wall, out var why), 1000, why);
            Expect(!partPlan.Allowed && partPlan.Check.Reason == ItemsFitRule.WallReason, "a door over a wall a board hangs on is refused");
            partPlan = evaluator.Evaluate(layout, map, RoomPartPlanner.Place(layout, grid, wall, Z(6, 6), wall, out why), 1000, why);
            Expect(!partPlan.Allowed && partPlan.Check.Reason == "The table would lose its place.",
                $"a wall through a table is refused ({partPlan.Check.Reason})");

            // Active rooms, and saving.
            items = Plan(layout, map, items, ItemRequest.Place(desk, Floor(-27, -39))).Preview ?? items;
            var withItems = items;
            var states = RoomMapBuilder.Build(layout, grid, null, 1, new ItemRoomContents(() => withItems, grid));
            Expect(states.RoomOfModule(V(5, 5)).State == RoomState.Active && states.RoomOfModule(V(7, 5)).State == RoomState.Active,
                "rooms with a station (board, desk) are Active");

            var save = new GameSaveData();
            ItemPersistence.WriteTo(save, items);
            var lookup = new Dictionary<string, PlaceableData>();
            foreach (var data in new PlaceableData[] { table, board, rug, candle, locked, desk })
                lookup[data.Id] = data;
            var restored = ItemPersistence.FromSave(save.Items, save.NextItemId, lookup.GetValueOrDefault);
            Expect(restored.Count == items.Count && restored.NextId == items.NextId &&
                   restored.TryGet(candleId, out var back) && back.Placement.Origin == V(-38, -34) && back.Paid == 3,
                "items come back from a save with their places and what was paid");
        }

        private static ItemPlan Plan(BuildingLayout layout, RoomMap map, ItemLayout items, ItemRequest request,
            GuildRank rank = GuildRank.F, long gold = 1000) =>
            ItemPlanner.Plan(request, new ItemSiteContext(layout, map, items), rank, gold, 0.5f);

        private static void ExpectRefused(ItemPlan plan, string reason, string what) =>
            Expect(!plan.Allowed && plan.Check.Reason == reason, $"{what} is refused (got '{plan.Check.Reason}')");

        private static BuildingLayout TwoRooms(RoomPartData wall, RoomPartData door, RoomPartData guildDoor)
        {
            var layout = new BuildingLayout();
            layout.Add(guildDoor, X(5, 5), 0);
            layout.Add(wall, X(6, 5), 0);
            layout.Add(wall, X(5, 7), 0);
            layout.Add(wall, X(6, 7), 0);
            layout.Add(wall, Z(5, 5), 0);
            layout.Add(wall, Z(5, 6), 0);
            layout.Add(door, Z(7, 5), 0);
            layout.Add(wall, Z(7, 6), 0);
            layout.Add(wall, X(7, 5), 0);
            layout.Add(wall, X(8, 5), 0);
            layout.Add(wall, X(7, 7), 0);
            layout.Add(wall, X(8, 7), 0);
            layout.Add(wall, Z(9, 5), 0);
            layout.Add(wall, Z(9, 6), 0);
            return layout;
        }

        private static int FindId(ItemLayout items, PlaceableData data) => (from item in items.Items where item.Data == data select item.Id).FirstOrDefault();

        private static void Expect(bool condition, string what)
        {
            _checks++;
            if (!condition)
                Failures.Add(" - " + what);
        }

        private static T Item<T>(string id, PlaceableMount mount, Vector2Int footprint, long cost, GuildRank unlock = GuildRank.F,
            bool walkable = false, float surface = 0f) where T : PlaceableData
        {
            var data = ScriptableObject.CreateInstance<T>();
            data.name = id;
            data.ApplyRecord(new PlaceableRecord(id, id, null, cost, unlock, null, mount, footprint, walkable, surface));
            Made.Add(data);
            return data;
        }

        private static RoomPartData Part(string id, int openingStart, int openingLength, bool guildEntrance)
        {
            var part = ScriptableObject.CreateInstance<RoomPartData>();
            part.name = id;
            part.ApplyRecord(new RoomPartRecord(id, id, null, 10, null, openingStart, openingLength, guildEntrance));
            Made.Add(part);
            return part;
        }

        private static ItemPlacement Floor(int x, int z, int rotation = 0) => new(ItemSurface.Floor, V(x, z), rotation);
        private static ItemPlacement Wall(int x, int z, int rotation) => new(ItemSurface.Wall, V(x, z), rotation);
        private static ItemPlacement OnItem(int x, int z, int hostId) => new(ItemSurface.OnItem, V(x, z), 0, hostId);
        private static Vector2Int V(int x, int z) => new(x, z);
        private static ModuleEdge X(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.X);
        private static ModuleEdge Z(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.Z);
    }
}