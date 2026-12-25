// Editor check of the build tools' pointer maths and labels: nearest vertex / edge, straight drag ends, cost text.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class BuildToolRulesSelfTest
    {
        private static readonly List<string> Failures = new();
        private static int _checks;

        [MenuItem("Tools/Wanderer's Guild/Build/Run Tool Rules Self-Test")]
        public static void Run()
        {
            Failures.Clear();
            _checks = 0;

            // NOTE: The game's area: module corners at cells 4k + 2, so module (15,15) spans cells −2..2 around the origin.
            var grid = new BuildGrid(new RectInt(-62, -62, 124, 124), 4);

            Expect(BuildPicker.NearestVertex(new Vector2(1.9f, 2.1f), grid) == new Vector2Int(16, 16), "a point by a corner picks it");
            Expect(BuildPicker.NearestVertex(new Vector2(0f, 0f), grid) == new Vector2Int(16, 16),
                "a module's centre (exactly between corners) rounds up");

            var edge = BuildPicker.NearestEdge(new Vector2(0.3f, 1.6f), grid, out var distance);
            Expect(edge == new ModuleEdge(new Vector2Int(15, 16), EdgeAxis.X) && Mathf.Abs(distance - 0.1f) < 1e-4f,
                $"near the top wall of the middle module, its X edge is picked ({edge}, {distance})");
            edge = BuildPicker.NearestEdge(new Vector2(-1.7f, -0.4f), grid, out distance);
            Expect(edge == new ModuleEdge(new Vector2Int(15, 15), EdgeAxis.Z) && distance < 0.1f,
                $"near the left wall, its Z edge is picked ({edge})");
            BuildPicker.NearestEdge(new Vector2(0f, 0.2f), grid, out distance);
            Expect(distance > 0.4f, "the middle of a module is far from every edge (Remove ignores it)");

            var start = new Vector2Int(10, 10);
            Expect(BuildPicker.StraightEnd(start, new Vector2Int(14, 11)) == new Vector2Int(14, 10), "a mostly-sideways drag stays on x");
            Expect(BuildPicker.StraightEnd(start, new Vector2Int(9, 6)) == new Vector2Int(10, 6), "a mostly-down drag stays on z");

            Expect(BuildToolLabels.Cost(30) == "30g" && BuildToolLabels.Cost(-10) == "+10g" && BuildToolLabels.Cost(0) == "Free",
                "cost text: paid, refunded, free");
            Expect(BuildToolLabels.Walls(1, 10) == "1 wall · 10g" && BuildToolLabels.Walls(3, 30) == "3 walls · 30g", "wall counts");

            if (Failures.Count == 0)
                Debug.Log($"[Build tool self-test] All {_checks} checks passed.");
            else
                Debug.LogError($"[Build tool self-test] {Failures.Count} of {_checks} checks failed:\n" + string.Join("\n", Failures));
        }

        private static void Expect(bool condition, string what)
        {
            _checks++;
            if (!condition)
                Failures.Add(" - " + what);
        }
    }
}