// Build mode for the new build system: B toggles it, the toolbar or hotkeys pick a tool (Wall, Door, Guild Door, Remove),
// and the current tool gets the pointer every frame. Esc cancels a drag, then backs out; right-click backs out of a tool.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Lives in the build sandbox until the switch-over (3f), where it
    // replaces the old BuildModeController. LateUpdate runs after the camera rig (order 110), so ghosts use this frame's pose.
    [DefaultExecutionOrder(110)]
    public class BuildToolController : Singleton<BuildToolController>
    {
        [SerializeField] private Camera worldCamera;
        [Tooltip("The game's world view (Game scene). Empty = read the pointer straight from the camera (the build sandbox).")]
        [SerializeField] private WorldViewPresenter worldView;
        [SerializeField] private BuildWorldPresenter presenter;
        [Tooltip("The BuildTools UIDocument.")]
        [SerializeField] private UIDocument document;

        private readonly Dictionary<BuildToolKind, IBuildTool> _tools = new();
        private readonly List<ScopedActionListener> _listeners = new();
        private InputAction _point, _click;
        private BuildToolbarView _toolbar;
        private IWorldPointer _pointer;
        private PartGhostPool _ghosts;
        private IBuildTool _tool;
        private int _escapeFrame = -1;

        public bool IsActive { get; private set; }
        public BuildToolKind CurrentTool => _tool?.Kind ?? BuildToolKind.None;

        // True while build mode is open or used Esc this frame — the pause menu ignores that Esc (3f).
        public bool BlocksEscape => IsActive || _escapeFrame == Time.frameCount;

        private static BuildToolSettings Settings => GameConfig.Instance.BuildTools;

        private void OnEnable()
        {
            var bindings = GameConfig.Instance.InputBindings;
            _listeners.Add(new ScopedActionListener(bindings.BuildMode, _ => Toggle()));
            _listeners.Add(new ScopedActionListener(bindings.BuildCancel, _ => BackOut()));
            _listeners.Add(new ScopedActionListener(bindings.PauseMenu, _ => OnEscape()));
            _listeners.Add(new ScopedActionListener(bindings.BuildToolWall, _ => Pick(BuildToolKind.Wall)));
            _listeners.Add(new ScopedActionListener(bindings.BuildToolDoor, _ => Pick(BuildToolKind.Door)));
            _listeners.Add(new ScopedActionListener(bindings.BuildToolGuildDoor, _ => Pick(BuildToolKind.GuildDoor)));
            _listeners.Add(new ScopedActionListener(bindings.BuildToolRemove, _ => Pick(BuildToolKind.Remove)));
            _point = Enable(bindings.Point);
            _click = Enable(bindings.WorldClick);
        }

        private void OnDisable()
        {
            foreach (var listener in _listeners)
                listener.Dispose();
            _listeners.Clear();
        }

        private void Start()
        {
            _toolbar = BuildToolbarView.Bind(document ? document.rootVisualElement : null, Pick);
            if (_toolbar == null)
            {
                Debug.LogError("[BuildToolController] Missing elements in BuildTools.uxml (or no UIDocument).", this);
                enabled = false;
                return;
            }
            _toolbar.Hide();

            var floor = Settings.FloorHeight;
            _pointer = worldView
                ? new ViewWorldPointer(worldCamera, worldView, floor)
                : new CameraWorldPointer(worldCamera, floor);
        }

        protected override void OnDestroy()
        {
            _ghosts?.Clear();
            base.OnDestroy();
        }

        public void Toggle()
        {
            if (IsActive)
                Exit();
            else
                Enter();
        }

        // NOTE: The tools are made on first entry — the presenter's world view only exists after its Start.
        public void Enter()
        {
            if (IsActive || _toolbar == null || !BuildManager.HasInstance || !presenter || presenter.View == null)
                return;

            if (_tools.Count == 0)
                CreateTools();
            IsActive = true;
            RefreshButtons();
            _toolbar.Show();
            SetTool(BuildToolKind.None);
            GameEventsRelay.OnBuildModeChanged.Invoke(true);
        }

        public void Exit()
        {
            if (!IsActive)
                return;
            SetTool(BuildToolKind.None);
            _toolbar.Hide();
            IsActive = false;
            GameEventsRelay.OnBuildModeChanged.Invoke(false);
        }

        // Toolbar button or hotkey: picks a tool, or puts it down when it's already in hand.
        public void Pick(BuildToolKind tool)
        {
            if (IsActive)
                SetTool(tool == CurrentTool ? BuildToolKind.None : tool);
        }

        private void LateUpdate()
        {
            if (!IsActive || _tool == null || _point == null)
                return;

            var screen = _point.ReadValue<Vector2>();
            var hasPoint = _pointer.TryRead(screen, _toolbar, out var floor, out var panel);
            var cell = hasPoint ? presenter.View.Space.ToCell(floor) : default;
            var pressed = hasPoint && _click != null && _click.WasPressedThisFrame();
            var released = _click != null && _click.WasReleasedThisFrame();
            _tool.Tick(new BuildToolInput(hasPoint, cell, panel, pressed, released));
        }

        // NOTE: Esc first cancels a drag, then backs out of the tool, then leaves build mode.
        private void OnEscape()
        {
            if (!IsActive)
                return;
            _escapeFrame = Time.frameCount;
            if (_tool == null)
                Exit();
            else if (!_tool.Cancel())
                SetTool(BuildToolKind.None);
        }

        // Right-click: out of the tool (a drag in progress is dropped with it).
        private void BackOut()
        {
            if (IsActive && _tool != null)
                SetTool(BuildToolKind.None);
        }

        private void SetTool(BuildToolKind kind)
        {
            _tool?.Exit();
            _tool = kind == BuildToolKind.None ? null : _tools.GetValueOrDefault(kind);
            _tool?.Enter();
            _toolbar.SetSelected(CurrentTool);
            _toolbar.SetHint(BuildToolLabels.Hint(CurrentTool));
            GameEventsRelay.OnBuildToolChanged.Invoke(CurrentTool);
        }

        private void CreateTools()
        {
            var view = presenter.View;
            _ghosts = new PartGhostPool(transform, view.Space, GameConfig.Instance.BuildViews, Settings.GhostMaterial);
            var context = new BuildToolContext(new PlanPreview(view, _ghosts, Settings), _toolbar, Settings);

            _tools[BuildToolKind.Wall] = new WallTool(context);
            _tools[BuildToolKind.Door] = new PlacePartTool(context, BuildToolKind.Door, () => BuildManager.Instance.FindPart(Settings.DoorPartId));
            _tools[BuildToolKind.GuildDoor] = new PlacePartTool(context, BuildToolKind.GuildDoor, FindGuildDoorPart);
            _tools[BuildToolKind.Remove] = new RemoveTool(context);
        }

        private void RefreshButtons()
        {
            var manager = BuildManager.Instance;
            _toolbar.SetButtonText(BuildToolKind.Wall, BuildToolLabels.Button("Wall", manager.PlainWall));
            _toolbar.SetButtonText(BuildToolKind.Door, BuildToolLabels.Button("Door", manager.FindPart(Settings.DoorPartId)));
            _toolbar.SetButtonText(BuildToolKind.GuildDoor, BuildToolLabels.Button("Guild Door", FindGuildDoorPart()));
            _toolbar.SetButtonText(BuildToolKind.Remove, "Remove");
        }

        // NOTE: The guild door is whichever room part is marked Guild Entrance (one is expected).
        private static RoomPartData FindGuildDoorPart() =>
            BuildManager.Instance.Catalog.FirstOrDefault(part => part && part.IsGuildEntrance);

        private static InputAction Enable(InputActionReference reference)
        {
            var action = reference ? reference.action : null;
            if (action is { enabled: false })
                action.Enable();
            return action;
        }
    }
}