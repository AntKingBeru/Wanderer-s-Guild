// Editor check of recruitment: where applicants wait — the Guild Hall when there is one they can reach, else the room
// behind the guild door, else nowhere.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Recruitment
{
    public static class RecruitmentSelfTest
    {
        private static readonly List<string> Failures = new();
        private static readonly List<Object> Made = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Recruitment/Run Recruitment Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;
            try
            {
                WaitingRoomCases();
            }
            finally
            {
                foreach (var made in Made)
                    Object.DestroyImmediate(made);
                Made.Clear();
            }

            if (Failures.Count == 0)
                Debug.Log($"[Recruitment self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Recruitment self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // NOTE: Room A (module 5,5 – 6,6) holds the guild door on its south wall; room B (7,5 – 8,6) joins it by a door, or —
        // walled off — can't be reached once the guild door exists.
        private static void WaitingRoomCases()
        {
            var wall = Part("part_wall", 0, 0, false);
            var door = Part("part_door", 1, 2, false);
            var guildDoor = Part("part_guild_door", 0, 4, true);
            var grid = new BuildGrid(new RectInt(-60, -60, 120, 120), 4);

            var map = RoomMapBuilder.Build(TwoRooms(wall, door, guildDoor, true), grid, null, 1, null);
            var roomA = map.RoomOfModule(new Vector2Int(5, 5));
            var roomB = map.RoomOfModule(new Vector2Int(7, 5));
            Expect(WaitingRoomFinder.Find(map, _ => RoomType.None) == roomA, "with no Guild Hall, they wait behind the guild door");
            Expect(WaitingRoomFinder.Find(map, room => room == roomB ? RoomType.GuildHall : RoomType.None) == roomB,
                "a Guild Hall is where they wait");

            var walledOff = RoomMapBuilder.Build(TwoRooms(wall, door, guildDoor, false), grid, null, 1, null);
            var lockedHall = walledOff.RoomOfModule(new Vector2Int(7, 5));
            Expect(lockedHall.State == RoomState.Unusable &&
                   WaitingRoomFinder.Find(walledOff, room => room == lockedHall ? RoomType.GuildHall : RoomType.None) ==
                   walledOff.RoomOfModule(new Vector2Int(5, 5)),
                "a Guild Hall nobody can reach doesn't count");

            var noDoor = new BuildingLayout();
            noDoor.Add(wall, X(5, 5), 0);
            noDoor.Add(wall, X(5, 6), 0);
            noDoor.Add(wall, Z(5, 5), 0);
            noDoor.Add(wall, Z(6, 5), 0);
            var office = RoomMapBuilder.Build(noDoor, grid, null, 1, null);
            Expect(WaitingRoomFinder.Find(office, _ => RoomType.None) == null, "no guild door, no hall — nowhere to wait");
        }

        private static BuildingLayout TwoRooms(RoomPartData wall, RoomPartData door, RoomPartData guildDoor, bool joined)
        {
            var layout = new BuildingLayout();
            layout.Add(guildDoor, X(5, 5), 0);
            layout.Add(wall, X(6, 5), 0);
            layout.Add(wall, X(5, 7), 0);
            layout.Add(wall, X(6, 7), 0);
            layout.Add(wall, Z(5, 5), 0);
            layout.Add(wall, Z(5, 6), 0);
            layout.Add(joined ? door : wall, Z(7, 5), 0);
            layout.Add(wall, Z(7, 6), 0);
            layout.Add(wall, X(7, 5), 0);
            layout.Add(wall, X(8, 5), 0);
            layout.Add(wall, X(7, 7), 0);
            layout.Add(wall, X(8, 7), 0);
            layout.Add(wall, Z(9, 5), 0);
            layout.Add(wall, Z(9, 6), 0);
            return layout;
        }

        private static RoomPartData Part(string id, int openingStart, int openingLength, bool guildEntrance)
        {
            var part = ScriptableObject.CreateInstance<RoomPartData>();
            part.name = id;
            part.ApplyRecord(new RoomPartRecord(id, id, null, 10, null, openingStart, openingLength, guildEntrance));
            Made.Add(part);
            return part;
        }

        private static ModuleEdge X(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.X);
        private static ModuleEdge Z(int x, int z) => new(new Vector2Int(x, z), EdgeAxis.Z);

        private static void Expect(bool condition, string what)
        {
            _checks++;
            if (!condition)
                Failures.Add(" - " + what);
        }
    }
}