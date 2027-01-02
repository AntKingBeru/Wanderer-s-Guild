// Editor check of the items (3d–3f): placement rules, moves and removals, room-part changes around items, Active rooms,
// saving, starting items, poses, blocked cells, tool aiming, room types and sizes, ranks, furniture links, station limits.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using WanderersGuild.EditorTools.Build;

namespace WanderersGuild.EditorTools.Tests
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
            plan = Plan(layout, map, items, ItemRequest.Move(tableId, Floor(-36, -34)));
            Expect(plan.Allowed && plan.Carried.Count == 1 && plan.Carried[0].Placement.Origin == V(-36, -34),
                $"moving the table carries the candle along ({plan.Check.Reason})");
            plan = Plan(layout, map, items, ItemRequest.Move(tableId, Floor(-36, -35, 1)));
            Expect(plan.Allowed && plan.Carried.Count == 1 && plan.Carried[0].Placement.Origin == V(-36, -34) &&
                   plan.Carried[0].Placement.Rotation == 1, "turning the table turns the candle with it, to the same end");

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

            StartingItemCases(layout, map, table, candle);
            ToolCases(layout, grid, table, board, candle, locked);
            PoseCases(grid, table, board, candle);
            RoomRuleCases(layout, map);
            RankCases(layout, map);
            FurnitureCases(map);
            StationLimitCases(layout, map);

            var blocked = new HashSet<Vector2Int>();
            ItemNavBlocks.Collect(items, blocked);
            Expect(blocked.Contains(V(-37, -34)) && !blocked.Contains(V(-39, -38)) && !blocked.Contains(V(-36, -40)),
                "tables block walking; rugs and hanging boards don't");
        }

        // Starting items: ids 1, 2… in list order, hosts first; an item that breaks a rule is reported and left out.
        private static void StartingItemCases(BuildingLayout layout, RoomMap map, PlaceableData table, PlaceableData candle)
        {
            var entries = new List<LayoutItemEntry>
            {
                new(table, Floor(-36, -36)),
                new(candle, OnItem(-35, -36, 1)),
                new(table, Floor(-50, -50))
            };
            var report = new LayoutReport();
            var start = StartingItemsValidator.Validate(entries, layout, map, report);
            Expect(start.Count == 2 && report.Errors.Count == 1 && start.TryGet(2, out var onTable) && onTable.Placement.HostId == 1,
                $"starting items: a table and its candle pass, a table outside is reported ({report.Errors.Count} errors)");
        }
        
                // The item tools: where the pointer puts an item, which item a click finds, the menu's order and labels.
        // NOTE: Room A's south wall runs along z −40 (cells z −40 inside, −41 outside); a camera looking south sees its inside.
        private static void ToolCases(BuildingLayout layout, BuildGrid grid, PlaceableData table, PlaceableData board,
            PlaceableData candle, PlaceableData locked)
        {
            var items = new ItemLayout();
            var tableItem = items.Add(table, Floor(-36, -36), 10);
            var boardItem = items.Add(board, Wall(-35, -40, 0), 20);
            var lookSouth = new Vector2(0f, -1f);

            var aim = ItemTargeter.Target(table, new Vector2(-35f, -35.5f), 0, lookSouth, layout, grid, items);
            Expect(aim.Surface == ItemSurface.Floor && aim.Origin == V(-36, -36), $"a table centres on the pointer ({aim.Origin})");
            aim = ItemTargeter.Target(candle, new Vector2(-35.5f, -35.5f), 0, lookSouth, layout, grid, items);
            Expect(aim.Surface == ItemSurface.OnItem && aim.HostId == tableItem.Id && aim.Origin == V(-36, -36),
                "a candle aimed at a table goes on its top");
            aim = ItemTargeter.Target(board, new Vector2(-34.5f, -39.3f), 1, lookSouth, layout, grid, items);
            Expect(aim.Surface == ItemSurface.Wall && aim.Origin == V(-35, -40) && aim.Rotation == 0,
                $"a board near the south wall backs onto it, whatever turn was chosen ({aim.Origin}, {aim.Rotation})");
            aim = ItemTargeter.Target(board, new Vector2(-34.5f, -40.4f), 0, lookSouth, layout, grid, items);
            Expect(aim.Surface == ItemSurface.Wall && aim.Origin == V(-35, -40) && aim.Rotation == 0,
                "aiming at the wall's face (the pointer lands behind it) still hangs it on the side the camera sees");

            var candleItem = items.Add(candle, OnItem(-35, -36, tableItem.Id), 3);
            Expect(ItemPicker.TryAt(items, new Vector2(-34.5f, -35.5f), out var picked) && picked == candleItem,
                "a click finds what's on top first");
            Expect(ItemPicker.TryAt(items, new Vector2(-35.5f, -35.5f), out picked) && picked == tableItem, "then the table");
            Expect(ItemPicker.TryAt(items, new Vector2(-34.5f, -40.5f), out picked) && picked == boardItem,
                "a board is found from just behind its wall");

            var menu = ItemMenuCatalog.For(new[] { locked, candle, table, board }, PlaceableKind.Decoration);
            Expect(menu.Count == 1 && menu[0] == locked && !ItemMenuCatalog.IsUnlocked(locked, GuildRank.F) &&
                   BuildToolLabels.Item(locked, false) == "statue · Rank C" && BuildToolLabels.Item(table, true) == "table · 10g",
                "the item menu lists one kind, with costs or the rank that unlocks each");
        }

        // NOTE: A grid at the origin (cell = world unit). Floor items stand at their cells' center, wall items against the
        // wall's face (half the 0.375 wall thickness off the wall line), items on items at the host's top.
        private static void PoseCases(BuildGrid build, PlaceableData table, PlaceableData board, PlaceableData candle)
        {
            var host = new GameObject("Item pose self-test grid");
            try
            {
                var grid = host.AddComponent<Grid>();
                grid.cellSwizzle = GridLayout.CellSwizzle.XZY;
                var space = new BuildWorldSpace(grid, build);
                var tableItem = new PlacedItem(1, table, Floor(-36, -36), 0);

                ItemPose.Get(tableItem, null, space, 0.375f, out var position, out var rotation);
                Expect(Near(position, new Vector3(-35f, 0f, -35.5f)) && Quaternion.Angle(rotation, Quaternion.identity) < 0.1f,
                    $"a table stands at its cells' centre (got {position})");

                ItemPose.Get(new PlacedItem(2, board, Wall(-36, -40, 0), 0), null, space, 0.375f, out position, out _);
                Expect(Near(position, new Vector3(-35f, 0f, -39.8125f)), $"a board stands against its wall's face (got {position})");

                ItemPose.Get(new PlacedItem(3, candle, OnItem(-35, -36, 1), 0), tableItem, space, 0.375f, out position, out _);
                Expect(Near(position, new Vector3(-34.5f, 0.8f, -35.5f)), $"a candle stands on the table's top (got {position})");

                ItemPose.Get(new PlacedItem(1, table, Floor(-36, -36, 1), 0), null, space, 0.375f, out _, out rotation);
                Expect(Quaternion.Angle(rotation, Quaternion.Euler(0f, 90f, 0f)) < 0.1f, "one turn = 90° clockwise");

                // The designer reads placements back from poses: a turned table, a board on its wall, a candle on a table.
                var placed = new[]
                {
                    new PlacedItem(1, table, Floor(-36, -36, 1), 0),
                    new PlacedItem(2, board, Wall(-36, -40, 0), 0),
                    new PlacedItem(3, candle, OnItem(-36, -35, 1), 0)
                };
                var scanned = new List<ScannedItem>();
                foreach (var item in placed)
                {
                    ItemPose.Get(item, item.Placement.Surface == ItemSurface.OnItem ? placed[0] : null, space, 0.375f,
                        out position, out rotation);
                    var target = new GameObject(item.Data.Id);
                    target.transform.SetParent(host.transform, false);
                    target.transform.SetPositionAndRotation(position, rotation);
                    scanned.Add(new ScannedItem(target, item.Data));
                }
                LayoutItemLocator.Locate(scanned, space, 0.375f);
                var entries = LayoutItemLocator.Entries(scanned);
                Expect(scanned.TrueForAll(item => item.IsSnapped) && entries.Count == 3 &&
                       entries[0].Placement.Origin == V(-36, -36) && entries[0].Placement.Rotation == 1 &&
                       entries[1].Placement.Surface == ItemSurface.Wall && entries[1].Placement.Origin == V(-36, -40) &&
                       entries[2].Placement is { Surface: ItemSurface.OnItem, HostId: 1 } &&
                       entries[2].Placement.Origin == V(-36, -35),
                    "the designer reads each item's place back from where it stands");
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
        }
        
                // Room types (3e): one kind of station per room (worked out from the stations), wall changes that would join two kinds
        // refused, and station size limits either way round.
        private static void RoomRuleCases(BuildingLayout layout, RoomMap map)
        {
            var desk = Station("office_desk", RoomType.Office);
            var bar = Station("bar", RoomType.Tavern);
            var crate = Station("crate", RoomType.None);
            var rules = new IItemChangeValidator[] { new StationRoomRule() };
            var roomA = map.RoomOfCell(V(-37, -36));
            var roomB = map.RoomOfCell(V(-30, -36));

            var items = new ItemLayout();
            var plan = Plan(layout, map, items, ItemRequest.Place(desk, Floor(-37, -36)), validators: rules);
            Expect(plan.Allowed, $"an office desk in a hallway ({plan.Check.Reason})");
            items = plan.Preview;
            var deskId = plan.Item.Id;
            Expect(ItemRooms.TypeOf(roomA, map, items) == RoomType.Office && ItemRooms.TypeOf(roomB, map, items) == RoomType.None,
                "room A is an office now; room B is still a hallway");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(bar, Floor(-35, -36)), validators: rules),
                StationRoomRule.OtherType, "a tavern bar in the office");
            Expect(Plan(layout, map, items, ItemRequest.Place(desk, Floor(-35, -36)), validators: rules).Allowed,
                "a second office desk joins it");
            Expect(Plan(layout, map, items, ItemRequest.Move(deskId, Floor(-35, -35)), validators: rules).Allowed,
                "the office's only desk moves around its room");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(crate, Floor(-35, -36)), validators: rules),
                StationRoomRule.NoType, "a station with no room type");

            plan = Plan(layout, map, items, ItemRequest.Place(bar, Floor(-30, -36)), validators: rules);
            Expect(plan.Allowed, $"a bar makes room B a tavern ({plan.Check.Reason})");
            items = plan.Preview;
            ExpectRefused(Plan(layout, map, items, ItemRequest.Move(deskId, Floor(-30, -34)), validators: rules),
                StationRoomRule.OtherType, "the office desk moved into the tavern");

            var current = items;
            var evaluator = new RoomChangeEvaluator(1f);
            evaluator.AddValidator(new RoomStationsRule(() => current));
            layout.TryGet(Z(7, 6), out var between);
            var change = RoomPartPlanner.Remove(layout, between, out var why);
            var partPlan = evaluator.Evaluate(layout, map, change, 1000, why);
            Expect(!partPlan.Allowed && partPlan.Check.Reason == RoomStationsCheck.Mixed,
                $"taking down the wall between the office and the tavern is refused ({partPlan.Check.Reason})");

            var hearth = Station("hearth", RoomType.Tavern, new Vector2Int(4, 12), new Vector2Int(10, 16));
            Expect(StationRoomFit.Problem(hearth, new Vector2Int(12, 4)) == null &&
                   StationRoomFit.Problem(hearth, new Vector2Int(8, 8)) == "The room is too small for the hearth." &&
                   StationRoomFit.Problem(hearth, new Vector2Int(12, 20)) == "The room is too big for the hearth.",
                "station sizes compare either way round (4 × 12 fits a 12 × 4 room)");
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(hearth, Floor(-30, -34)), validators: rules),
                "The room is too small for the hearth.", "a hearth needing 4 × 12 in an 8 × 8 tavern");
        }

        // Ranks: items start at their unlock rank, rank up one letter per cost up to the guild's rank, keep their rank
        // when moved, refund half of everything paid, and save their rank.
        private static void RankCases(BuildingLayout layout, RoomMap map)
        {
            var rack = Item<FurnitureData>("rack", PlaceableMount.Floor, Vector2Int.one, 10, GuildRank.E);
            rack.ApplyFurniture(null, new long[] { 15, 25 });

            var items = new ItemLayout();
            var plan = Plan(layout, map, items, ItemRequest.Place(rack, Floor(-35, -35)), GuildRank.E);
            items = plan.Preview;
            var id = plan.Item.Id;
            Expect(plan.Item.Rank == GuildRank.E && ItemRanks.Highest(rack) == GuildRank.C,
                "a rack starts at its unlock rank (E) and tops out two ranks up (C)");
            ExpectRefused(Plan(layout, map, items, ItemRequest.RankUp(id), GuildRank.E), "Needs guild rank D.",
                "ranking it past the guild's rank");

            plan = Plan(layout, map, items, ItemRequest.RankUp(id), GuildRank.D);
            Expect(plan.Allowed && plan.Check.NetCost == 15 && plan.Item.Rank == GuildRank.D && plan.Item.Paid == 25,
                $"E → D costs 15 and is added to what was paid ({plan.Check.Reason})");
            items = plan.Preview;
            plan = Plan(layout, map, items, ItemRequest.RankUp(id), GuildRank.S);
            Expect(plan.Allowed && plan.Check.NetCost == 25 && plan.Item.Rank == GuildRank.C, "D → C costs 25");
            items = plan.Preview;
            ExpectRefused(Plan(layout, map, items, ItemRequest.RankUp(id), GuildRank.S), ItemRanks.AtTop, "a third rank-up");

            plan = Plan(layout, map, items, ItemRequest.Move(id, Floor(-36, -35)), GuildRank.S);
            Expect(plan.Allowed && plan.Item.Rank == GuildRank.C, "moving it keeps its rank");
            plan = Plan(layout, map, items, ItemRequest.Remove(id), GuildRank.S);
            Expect(plan.Allowed && plan.Check.NetCost == -25, $"removing it refunds half of 10 + 15 + 25 (got {plan.Check.NetCost})");

            var save = new GameSaveData();
            ItemPersistence.WriteTo(save, items);
            var restored = ItemPersistence.FromSave(save.Items, save.NextItemId, itemId => itemId == rack.Id ? rack : null);
            Expect(restored.TryGet(id, out var back) && back.Rank == GuildRank.C && back.Paid == 50, "a save keeps its rank");
        }

        // Furniture links: furniture works only in a room with one of the stations it lists; elsewhere it's allowed but
        // does nothing.
        private static void FurnitureCases(RoomMap map)
        {
            var armory = Station("armory_counter", RoomType.Armory);
            var rack = Item<FurnitureData>("weapon_rack", PlaceableMount.Floor, Vector2Int.one, 10);
            rack.ApplyFurniture(new[] { armory }, null);

            var items = new ItemLayout();
            items.Add(armory, Floor(-37, -36), 0);
            var inArmory = items.Add(rack, Floor(-35, -35), 0);
            var inHallway = items.Add(rack, Floor(-30, -35), 0);
            Expect(FurnitureLinks.Works(inArmory, map, items) && !FurnitureLinks.Works(inHallway, map, items),
                "a weapon rack works beside its armory station and does nothing in a hallway");
        }
        
        // Station limits: a per-room maximum for each station asset (beds have none), wall changes that would join
        // rooms past it refused, and permanent stations that move but can't be removed.
        private static void StationLimitCases(BuildingLayout layout, RoomMap map)
        {
            var counter = Station("armory_counter", RoomType.Armory);
            counter.ApplyLimits(true, 1, false);
            var bed = Station("bed", RoomType.Lodging);
            var desk = Station("office_desk", RoomType.Office);
            desk.ApplyLimits(false, 1, true);
            var rules = new IItemChangeValidator[] { new StationRoomRule(), new PermanentStationRule() };

            var items = new ItemLayout();
            var plan = Plan(layout, map, items, ItemRequest.Place(counter, Floor(-37, -36)), validators: rules);
            items = plan.Preview;
            var counterId = plan.Item.Id;
            ExpectRefused(Plan(layout, map, items, ItemRequest.Place(counter, Floor(-35, -36)), validators: rules),
                StationLimits.Full(counter), "a second armory counter in one room");
            Expect(Plan(layout, map, items, ItemRequest.Move(counterId, Floor(-35, -35)), validators: rules).Allowed,
                "the room's only counter moves around it");
            plan = Plan(layout, map, items, ItemRequest.Place(counter, Floor(-30, -36)), validators: rules);
            Expect(plan.Allowed, $"a counter in room B ({plan.Check.Reason})");
            items = plan.Preview ?? items;

            var current = items;
            var evaluator = new RoomChangeEvaluator(1f);
            evaluator.AddValidator(new RoomStationsRule(() => current));
            layout.TryGet(Z(7, 6), out var between);
            var change = RoomPartPlanner.Remove(layout, between, out var why);
            var partPlan = evaluator.Evaluate(layout, map, change, 1000, why);
            Expect(!partPlan.Allowed && partPlan.Check.Reason == StationLimits.Over(counter),
                $"joining two rooms with a counter each is refused ({partPlan.Check.Reason})");

            var beds = new ItemLayout();
            beds = new[] { -38, -36, -34 }.Aggregate(beds, (current1, x) => Plan(layout, map, current1, ItemRequest.Place(bed, Floor(x, -34)), validators: rules).Preview ?? current1);
            Expect(GuildBeds.Count(beds) == 3, "three beds share a room (no limit)");

            var office = new ItemLayout();
            plan = Plan(layout, map, office, ItemRequest.Place(desk, Floor(-36, -36)), validators: rules);
            office = plan.Preview;
            var deskId = plan.Item.Id;
            Expect(Plan(layout, map, office, ItemRequest.Move(deskId, Floor(-35, -35)), validators: rules).Allowed,
                "the office desk moves");
            ExpectRefused(Plan(layout, map, office, ItemRequest.Remove(deskId), validators: rules),
                "The office_desk can't be removed — only moved.", "removing the office desk");
        }

        private static RoomStationData Station(string id, RoomType type, Vector2Int? min = null, Vector2Int? max = null)
        {
            var station = Item<RoomStationData>(id, PlaceableMount.Floor, Vector2Int.one, 20);
            station.ApplyStation(type, min.HasValue, min ?? Vector2Int.one, max.HasValue, max ?? Vector2Int.one, null);
            return station;
        }

        private static bool Near(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1e-4f;

        private static ItemPlan Plan(BuildingLayout layout, RoomMap map, ItemLayout items, ItemRequest request,
            GuildRank rank = GuildRank.F, long gold = 1000, IReadOnlyList<IItemChangeValidator> validators = null) =>
            ItemPlanner.Plan(request, new ItemSiteContext(layout, map, items), rank, gold, 0.5f, validators);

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