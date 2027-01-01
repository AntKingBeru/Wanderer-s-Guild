// Tools › Wanderer's Guild › Cleanup › Reorganize Project: shows the folder map's dry run (problems, deletes, moves) and applies it.
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ReorgWindow : EditorWindow
    {
        private static readonly Color ProblemColor = new(0.9f, 0.4f, 0.35f);

        private readonly List<string> _lines = new();
        private ReorgPlan _plan;
        private Label _summary;
        private Button _apply;
        private ListView _list;

        [MenuItem("Tools/Wanderer's Guild/Cleanup/Reorganize Project")]
        private static void Open() => GetWindow<ReorgWindow>("Reorganize Project");

        private void CreateGUI()
        {
            var bar = new VisualElement { style = { flexDirection = FlexDirection.Row } };
            bar.Add(new Button(RefreshPlan) { text = "Refresh plan" });
            _apply = new Button(ApplyPlan) { text = "Apply" };
            bar.Add(_apply);

            _summary = new Label { style = { marginTop = 4, marginBottom = 4 } };
            _list = new ListView
            {
                itemsSource = _lines,
                fixedItemHeight = 18,
                makeItem = () => new Label(),
                bindItem = (element, index) => ((Label)element).text = _lines[index],
                style = { flexGrow = 1 }
            };

            rootVisualElement.Add(bar);
            rootVisualElement.Add(_summary);
            rootVisualElement.Add(_list);
            RefreshPlan();
        }

        // NOTE: Problems first — Apply stays off until there are none.
        private void RefreshPlan()
        {
            _plan = ReorgPlanner.Build(ReorgMap.Rules, ReorgMap.Deletes);

            _lines.Clear();
            foreach (var problem in _plan.Problems)
                _lines.Add("PROBLEM  " + problem);
            foreach (var path in _plan.Deletes)
                _lines.Add("DELETE   " + ReorgMap.Short(path));
            foreach (var move in _plan.Moves)
                _lines.Add($"{ReorgMap.Short(move.From)}  →  {ReorgMap.Short(move.To)}");

            _summary.text = $"{_plan.Moves.Count} moves · {_plan.Deletes.Count} deletes · {_plan.Problems.Count} problems · " +
                            $"{_plan.Done} rules already applied";
            _summary.style.color = _plan.Problems.Count > 0 ? new StyleColor(ProblemColor) : new StyleColor(StyleKeyword.Null);
            _apply.SetEnabled(_plan.CanApply);
            _list.Rebuild();
        }

        private void ApplyPlan()
        {
            if (_plan is not { CanApply: true })
                return;
            if (!EditorUtility.DisplayDialog("Reorganize project",
                    $"Move {_plan.Moves.Count} assets and delete {_plan.Deletes.Count}? Commit or stash first, so this is one " +
                    "clean diff of renames.", "Apply", "Cancel"))
                return;

            var errors = ReorgApplier.Apply(_plan);
            foreach (var error in errors)
                Debug.LogError($"[Reorganize] {error}");
            Debug.Log($"[Reorganize] Done — {_plan.Moves.Count} moves, {_plan.Deletes.Count} deletes, {errors.Count} errors.");
            RefreshPlan();
        }
    }
}