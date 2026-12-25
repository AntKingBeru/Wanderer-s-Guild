// What every build tool works with: the build manager, the preview, the cursor label and the settings.
namespace WanderersGuild
{
    public sealed class BuildToolContext
    {
        public BuildToolContext(PlanPreview preview, BuildToolbarView toolbar, BuildToolSettings settings)
        {
            Preview = preview;
            Toolbar = toolbar;
            Settings = settings;
        }

        public PlanPreview Preview { get; }
        public BuildToolbarView Toolbar { get; }
        public BuildToolSettings Settings { get; }
        public BuildManager Manager => BuildManager.Instance;
        public BuildGrid Grid => Manager.Grid;

        // NOTE: Part of every tool's cache key — a plan is made again when the layout or the gold changes.
        public long Gold => Manager.Wallet.Gold;

        public void ShowLabel(in BuildToolInput input, string text, bool valid) =>
            Toolbar.ShowCursor(text, valid, input.PanelPosition + Settings.CursorLabelOffset);

        public void HideAll()
        {
            Preview.Clear();
            Toolbar.HideCursor();
        }
    }
}