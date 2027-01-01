// What every build tool works with: the build and item managers, the previews, the cursor label, the camera's facing and
// the settings.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class BuildToolContext
    {
        public BuildToolContext(PlanPreview preview, ItemPreview itemPreview, BuildToolbarView toolbar, BuildToolSettings settings)
        {
            Preview = preview;
            ItemPreview = itemPreview;
            Toolbar = toolbar;
            Settings = settings;
        }

        public PlanPreview Preview { get; }
        public ItemPreview ItemPreview { get; }
        public BuildToolbarView Toolbar { get; }
        public BuildToolSettings Settings { get; }
        public BuildManager Manager => BuildManager.Instance;
        public ItemManager Items => ItemManager.Instance;
        public BuildGrid Grid => Manager.Grid;

        // NOTE: The camera's forward in cell space (x, z), set by the controller every frame — wall items go on the side of
        // a wall the camera sees.
        public Vector2 ViewDirection { get; set; }

        // NOTE: Part of every tool's cache key — a plan is made again when the layout or the gold changes.
        public long Gold => Manager.Wallet.Gold;

        public void ShowLabel(in BuildToolInput input, string text, bool valid) =>
            Toolbar.ShowCursor(text, valid, input.PanelPosition + Settings.CursorLabelOffset);

        public Color Tint(bool valid) => valid ? Settings.ValidColor : Settings.InvalidColor;

        // NOTE: Both previews share one ghost pool — clearing either hides every ghost; the item preview also shows hidden
        // item models again, the part preview hidden walls.
        public void HideAll()
        {
            ItemPreview.Clear();
            Preview.Clear();
            Toolbar.HideCursor();
        }
    }
}