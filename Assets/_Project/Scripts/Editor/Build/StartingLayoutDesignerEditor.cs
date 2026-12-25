// Inspector of the Starting Layout Designer (UI Toolkit): Snap, Validate and Capture buttons with a report under them —
// for the room parts and the items placed under Pieces Root.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Build
{
    [CustomEditor(typeof(StartingLayoutDesigner))]
    public class StartingLayoutDesignerEditor : UnityEditor.Editor
    {
        // What every button works with: the grid maths, the config and the asset lists.
        private sealed class DesignContext
        {
            public BuildWorldSpace Space;
            public GameConfig Config;
            public IReadOnlyList<RoomPartData> Parts;
            public IReadOnlyList<PlaceableData> Items;
            public float WallThickness => Config.BuildViews.WallThickness;
        }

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

            _report = new HelpBox("Place room part and item prefabs under Pieces Root, then Snap, Validate and Capture.",
                HelpBoxMessageType.Info) { style = { marginTop = 4 } };
            root.Add(_report);
            return root;
        }

        private StartingLayoutDesigner Designer => (StartingLayoutDesigner)target;

        // NOTE: Parts first (a whole-layout move takes the items along), then the items onto their own spots.
        private void OnSnap()
        {
            if (!TryContext(out var context))
                return;

            var items = new List<ScannedItem>();
            var pieces = LayoutPieceScanner.Scan(Designer.PiecesRoot, context.Space, context.Parts, context.Items, items);
            var message = LayoutPieceScanner.Snap(pieces, items, context.Space);
            LayoutItemLocator.Locate(items, context.Space, context.WallThickness);
            Show($"{message} Snapped {LayoutItemLocator.Snap(items)} item(s).", HelpBoxMessageType.Info);
        }

        // NOTE: Not named OnValidate — Unity would call that by itself on every editor.
        private void ValidateLayout()
        {
            if (TryCheck(out var report, out _, out _))
                Show(report.ToString(), report.Warnings.Count > 0 ? HelpBoxMessageType.Warning : HelpBoxMessageType.Info);
        }

        // NOTE: Writes nothing unless every piece and item is snapped and the layout passes every rule.
        private void OnCapture()
        {
            if (!TryCheck(out var report, out var entries, out var itemEntries))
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
            asset.SetLayout(entries.ToArray(), report.HomeModules, itemEntries.ToArray());
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);

            TryContext(out var context);
            LayoutPreviewBuilder.Rebuild(Designer, context.Space, context.Config.BuildViews, report.Layout, report.Map);
            Show($"Captured {entries.Count} parts, {itemEntries.Count} items and {report.HomeModules.Length} home room(s) into " +
                 $"'{asset.name}'.\n" + report, HelpBoxMessageType.Info);
        }

        // Scans and checks; false (with the problems shown) when any object isn't a snapped room part or item.
        private bool TryCheck(out LayoutReport report, out List<LayoutPieceEntry> entries, out List<LayoutItemEntry> itemEntries)
        {
            report = null;
            entries = new List<LayoutPieceEntry>();
            itemEntries = new List<LayoutItemEntry>();
            if (!TryContext(out var context))
                return false;

            var items = new List<ScannedItem>();
            var problems = new List<string>();
            foreach (var piece in LayoutPieceScanner.Scan(Designer.PiecesRoot, context.Space, context.Parts, context.Items, items))
            {
                if (!string.IsNullOrEmpty(piece.Problem))
                    problems.Add("✗ " + piece.Problem);
                else
                    entries.Add(new LayoutPieceEntry(piece.Part, piece.Edge));
            }

            LayoutItemLocator.Locate(items, context.Space, context.WallThickness);
            problems.AddRange(from item in items where !string.IsNullOrEmpty(item.Problem) select "✗ " + item.Problem);

            if (problems.Count > 0)
            {
                Show(string.Join("\n", problems), HelpBoxMessageType.Error);
                return false;
            }

            report = StartingLayoutValidator.Validate(entries, context.Space.Build);
            itemEntries = LayoutItemLocator.Entries(items);
            StartingItemsValidator.Validate(itemEntries, report.Layout, report.Map, report);
            return true;
        }

        private bool TryContext(out DesignContext context)
        {
            context = null;
            var config = Designer.Config;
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

            // NOTE: No placeable database yet = no items (room parts still work).
            context = new DesignContext
            {
                Space = new BuildWorldSpace(Designer.Grid, BuildGrid.From(config.Build)),
                Config = config,
                Parts = config.Build.RoomParts.Parts,
                Items = config.Build.Placeables ? config.Build.Placeables.Items : (IReadOnlyList<PlaceableData>)Array.Empty<PlaceableData>()
            };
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