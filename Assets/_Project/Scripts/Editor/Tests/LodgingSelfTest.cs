// Editor check of lodging: who sleeps where, which items are beds and which is picked, and that a taken bed can't
// be removed while a free one can.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Lodging
{
    public static class LodgingSelfTest
    {
        private static readonly List<string> Failures = new();
        private static readonly List<Object> Made = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Lodging/Run Lodging Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;
            try
            {
                AssignmentCases();
                BedCases();
            }
            finally
            {
                foreach (var made in Made)
                    Object.DestroyImmediate(made);
                Made.Clear();
            }

            if (Failures.Count == 0)
                Debug.Log($"[Lodging self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Lodging self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        // One sleeper per bed, one bed per sleeper — taking a bed moves its last sleeper out.
        private static void AssignmentCases()
        {
            var beds = new BedAssignments();
            beds.Assign(1, 10);
            beds.Assign(2, 11);
            Expect(beds.BedOf(1) == 10 && beds.SleeperOf(11) == 2 && beds.IsTaken(10) && beds.Count == 2,
                "two adventurers in two beds");

            beds.Assign(2, 10);
            Expect(beds.BedOf(2) == 10 && beds.BedOf(1) == 0 && !beds.IsTaken(11) && beds.Count == 1,
                "taking a bed moves whoever slept there out, and frees the taker's old bed");

            Expect(beds.ReleaseBed(10) == 2 && beds.BedOf(2) == 0 && beds.Count == 0 && beds.ReleaseBed(10) == 0,
                "a bed that's gone frees its sleeper (once)");

            beds.Assign(3, 12);
            var saved = beds.ToSaved();
            Expect(saved.Count == 1 && saved[0].AdventurerId == 3 && saved[0].BedId == 12, "assignments are saved as pairs");
        }

        // Lodging stations are the beds (furniture and other stations aren't); the oldest free bed is picked; a taken bed
        // can't be removed, a free one can, and a taken one may still move.
        private static void BedCases()
        {
            var bed = Station("bed", RoomType.Lodging);
            var desk = Station("desk", RoomType.Office);
            var infirmaryBed = Data<FurnitureData>("infirmary_bed");

            var items = new ItemLayout();
            var first = items.Add(bed, Floor(0, 0), 0);
            items.Add(desk, Floor(2, 0), 0);
            items.Add(infirmaryBed, Floor(4, 0), 0);
            var second = items.Add(bed, Floor(6, 0), 0);
            Expect(GuildBeds.Count(items) == 2 && GuildBeds.IsBed(items, first.Id) && !GuildBeds.IsBed(items, 3),
                "only lodging stations are beds (not the desk or the infirmary bed)");

            var taken = new BedAssignments();
            Expect(GuildBeds.TryFree(items, taken, out var pick) && pick == first.Id, "the oldest free bed is picked first");
            taken.Assign(7, first.Id);
            Expect(GuildBeds.TryFree(items, taken, out pick) && pick == second.Id, "then the next one");
            taken.Assign(8, second.Id);
            Expect(!GuildBeds.TryFree(items, taken, out _), "no free bed once both are taken");
            taken.Release(8);

            var rule = new TakenBedRule(id => taken.SleeperOf(id) == 7 ? "Bran" : null);
            Expect(rule.Check(ItemRequest.Remove(first.Id), first, null) == "Bran sleeps in this bed.",
                "removing a bed someone sleeps in is refused");
            Expect(rule.Check(ItemRequest.Remove(second.Id), second, null) == null, "a free bed can be removed");
            Expect(rule.Check(ItemRequest.Move(first.Id, Floor(0, 2)), first.MovedTo(Floor(0, 2)), null) == null,
                "a taken bed can be moved");
        }

        private static RoomStationData Station(string id, RoomType type)
        {
            var station = Data<RoomStationData>(id);
            station.ApplyStation(type, false, Vector2Int.one, false, Vector2Int.one, null);
            return station;
        }

        private static T Data<T>(string id) where T : PlaceableData
        {
            var data = ScriptableObject.CreateInstance<T>();
            data.name = id;
            data.ApplyRecord(new PlaceableRecord(id, id, null, 10, GuildRank.F, null, PlaceableMount.Floor, Vector2Int.one,
                false, 0f));
            Made.Add(data);
            return data;
        }

        private static ItemPlacement Floor(int x, int z) => new ItemPlacement(ItemSurface.Floor, new Vector2Int(x, z), 0);

        private static void Expect(bool condition, string what)
        {
            _checks++;
            if (!condition)
                Failures.Add(" - " + what);
        }
    }
}