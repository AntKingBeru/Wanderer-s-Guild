// Inspector of the Starting Layout Designer (UI Toolkit): Snap, Validate and Capture buttons with a report under them.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Build
{
    [CustomEditor(typeof(StartingLayoutDesigner))]
    public class StartingLayoutDesignerEditor : UnityEditor.Editor
    {
        private HelpBox _report;

        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            var buttons = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 6 } };
            buttons.Add(new Button(OnSnap) { text = "Snap Pieces" });
            buttons.Add(new Button(ValidateLayout) { text = "Validate" });
            buttons.Add(new Button(OnCapture) { text = "Capture Starting Layout" });
            root.Add(buttons);

            _report = new HelpBox("Place room part prefabs under Pieces Root, then Snap, Validate and Capture.",
                HelpBoxMessageType.Info) { style = { marginTop = 4 } };
            root.Add(_report);
            return root;
        }

        private StartingLayoutDesigner Designer => (StartingLayoutDesigner)target;

        private void OnSnap()
        {
            if (!TryContext(out var space, out _, out var parts))
                return;
            var pieces = LayoutPieceScanner.Scan(Designer.PiecesRoot, space, parts);
            Show(LayoutPieceScanner.Snap(pieces, space), HelpBoxMessageType.Info);
        }

        // NOTE: Not named OnValidate — Unity would call that by itself on every editor.
        private void ValidateLayout()
        {
            if (TryCheck(out var report, out _))
                Show(report.ToString(), report.Warnings.Count > 0 ? HelpBoxMessageType.Warning : HelpBoxMessageType.Info);
        }

        // NOTE: Writes nothing unless every piece is a snapped room part and the layout passes every rule.
        private void OnCapture()
        {
            if (!TryCheck(out var report, out var entries))
                return;
            if (!report.IsValid)
            {
                Show("Not captured:\n" + report, HelpBoxMessageType.Error);
                return;
            }

            var asset = Designer.Target;
            if (!asset)
            {
                Show("Assign a Starting Layout asset to Target first.", HelpBoxMessageType.Error);
                return;
            }

            Undo.RecordObject(asset, "Capture Starting Layout");
            asset.SetLayout(entries.ToArray(), report.HomeModules);
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);

            TryContext(out var space, out var config, out _);
            LayoutPreviewBuilder.Rebuild(Designer, space, config.BuildViews, report.Layout, report.Map);
            Show($"Captured {entries.Count} parts and {report.HomeModules.Length} home room(s) into '{asset.name}'.\n" + report,
                HelpBoxMessageType.Info);
        }

        // Scans and checks; false (with the problems shown) when any object isn't a snapped room part.
        private bool TryCheck(out LayoutReport report, out List<LayoutPieceEntry> entries)
        {
            report = null;
            entries = new List<LayoutPieceEntry>();
            if (!TryContext(out var space, out _, out var parts))
                return false;

            var problems = new List<string>();
            foreach (var piece in LayoutPieceScanner.Scan(Designer.PiecesRoot, space, parts))
            {
                if (!string.IsNullOrEmpty(piece.Problem))
                    problems.Add("✗ " + piece.Problem);
                else
                    entries.Add(new LayoutPieceEntry(piece.Part, piece.Edge));
            }

            if (problems.Count > 0)
            {
                Show(string.Join("\n", problems), HelpBoxMessageType.Error);
                return false;
            }

            report = StartingLayoutValidator.Validate(entries, space.Build);
            return true;
        }

        private bool TryContext(out BuildWorldSpace space, out GameConfig config, out IReadOnlyList<RoomPartData> parts)
        {
            space = null;
            parts = null;
            config = Designer.Config;
            if (!config || !Designer.Grid || !Designer.PiecesRoot)
            {
                Show("Assign Config (the GameConfig prefab), Grid and Pieces Root.", HelpBoxMessageType.Error);
                return false;
            }
            if (!config.Build.RoomParts)
            {
                Show("GameConfig › Build › Room Parts isn't assigned.", HelpBoxMessageType.Error);
                return false;
            }

            space = new BuildWorldSpace(Designer.Grid, BuildGrid.From(config.Build));
            parts = config.Build.RoomParts.Parts;
            return true;
        }

        private void Show(string message, HelpBoxMessageType type)
        {
            if (_report == null)
                return;
            _report.text = message;
            _report.messageType = type;
        }
    }
}