// Build mode for the new build system: B toggles it, the toolbar or hotkeys pick a tool (Wall, Door, Guild Door, Remove), the
// item menu (I) picks an item to place, and with no tool in hand a click picks an item up to move. The current tool gets the
// pointer every frame. Esc cancels a drag, then backs out (a held item goes back), then closes the menu, then leaves.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Game scene and build sandbox. LateUpdate runs after the camera rig
    // (order 110), so ghosts use this frame's pose. Opening a menu panel closes build mode.
    [DefaultExecutionOrder(110)]
    public class BuildToolController : Singleton<BuildToolController>
    {
        [SerializeField] private Camera worldCamera;
        [Tooltip("The game's world view (Game scene). Empty = read the pointer straight from the camera (the build sandbox).")]
        [SerializeField] private WorldViewPresenter worldView;
        [SerializeField] private BuildWorldPresenter presenter;
        [Tooltip("Shows the items; the item tools hide models through it (a picked-up item, the item about to be removed).")]
        [SerializeField] private ItemWorldPresenter itemPresenter;
        [Tooltip("The BuildTools UIDocument.")]
        [SerializeField] private UIDocument document;
        [Tooltip("The game's panel host (Game scene): build mode won't open over a panel. Empty in the build sandbox.")]
        [SerializeField] private GamePanelHost panels;

        private readonly Dictionary<BuildToolKind, IBuildTool> _tools = new();
        private readonly List<ScopedActionListener> _listeners = new();
        private InputAction _point, _click;
        private BuildToolbarView _toolbar;
        private BuildItemMenuView _itemMenu;
        private IWorldPointer _pointer;
        private PartGhostPool _ghosts;
        private BuildToolContext _context;
        private ItemPickUp _pickUp;
        private PlaceItemTool _placeItem;
        private MoveItemTool _moveItem;
        private IBuildTool _tool;
        private int _escapeFrame = -1;

        public bool IsActive { get; private set; }
        public BuildToolKind CurrentTool => _tool?.Kind ?? BuildToolKind.None;

        // True while build mode is open or used Esc this frame — the pause menu ignores that Esc.
        public bool BlocksEscape => IsActive || _escapeFrame == Time.frameCount;

        private static BuildToolSettings Settings => GameConfig.Instance.BuildTools;

        // NOTE: Not over an open or opening panel, nor while a scene loads.
        private bool CanEnter =>
            !(panels && (panels.HasOpenPanel || panels.IsBusy)) &&
            !(SceneLoader.HasInstance && SceneLoader.Instance.IsBusy);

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
            _listeners.Add(new ScopedActionListener(bindings.BuildItems, _ => ToggleItems()));
            _listeners.Add(new ScopedActionListener(bindings.BuildRotate, _ => Rotate()));
            _point = Enable(bindings.Point);
            _click = Enable(bindings.WorldClick);
            GameEventsRelay.OnMenuPanelOpened.AddListener(OnPanelOpened);
        }

        private void OnDisable()
        {
            foreach (var listener in _listeners)
                listener.Dispose();
            _listeners.Clear();
            GameEventsRelay.OnMenuPanelOpened.RemoveListener(OnPanelOpened);
        }

        private void Start()
        {
            var root = document ? document.rootVisualElement : null;
            _toolbar = BuildToolbarView.Bind(root, Pick, ToggleItems);
            _itemMenu = BuildItemMenuView.Bind(root, PickItem);
            if (_toolbar == null || _itemMenu == null)
            {
                Debug.LogError("[BuildToolController] Missing elements in BuildTools.uxml (or no UIDocument).", this);
                enabled = false;
                return;
            }
            _toolbar.AddBlocker(_itemMenu.Panel);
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

        // NOTE: The tools are made on first entry — the presenters' world views only exist after their Start.
        public void Enter()
        {
            if (IsActive || !CanEnter || _toolbar == null || !BuildManager.HasInstance || !presenter || presenter.View == null)
                return;
            if (!ItemManager.HasInstance || !itemPresenter || itemPresenter.View == null)
            {
                Debug.LogError("[BuildToolController] Needs an ItemManager and an Item Presenter (ItemWorldPresenter).", this);
                return;
            }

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
            CloseItems();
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

        // Item menu button: the item goes in hand for placing (picking the one in hand puts it down).
        public void PickItem(PlaceableData item)
        {
            if (!IsActive || !item)
                return;
            if (CurrentTool == BuildToolKind.PlaceItem && _placeItem.Item == item)
            {
                SetTool(BuildToolKind.None);
                return;
            }
            _placeItem.Item = item;
            SetTool(BuildToolKind.PlaceItem);
        }

        public void ToggleItems()
        {
            if (!IsActive)
                return;
            if (_itemMenu.IsOpen)
                CloseItems();
            else
            {
                _itemMenu.Open(ItemManager.Instance.Catalog, ItemManager.Instance.GuildRank);
                _itemMenu.SetSelected(CurrentTool == BuildToolKind.PlaceItem ? _placeItem.Item : null);
                _toolbar.SetItemsOpen(true);
            }
        }

        private void LateUpdate()
        {
            if (!IsActive || _point == null)
                return;

            var screen = _point.ReadValue<Vector2>();
            var hasPoint = _pointer.TryRead(screen, _toolbar, out var floor, out var panel);
            var space = presenter.View.Space;
            var cell = hasPoint ? space.ToCell(floor) : default;
            var pressed = hasPoint && _click != null && _click.WasPressedThisFrame();
            var released = _click != null && _click.WasReleasedThisFrame();
            var input = new BuildToolInput(hasPoint, cell, panel, pressed, released);
            _context.ViewDirection = ViewDirection(space);

            if (_tool == null)
            {
                var picked = _pickUp.Tick(input);
                if (picked != null)
                {
                    _moveItem.Hold(picked);
                    SetTool(BuildToolKind.MoveItem);
                }
                return;
            }

            _tool.Tick(input);
            if (_tool == _moveItem && _moveItem.Done)
                SetTool(BuildToolKind.None);
        }

        // NOTE: Esc first cancels a drag, then backs out of the tool (a held item goes back), then closes the item menu,
        // then leaves build mode.
        private void OnEscape()
        {
            if (!IsActive)
                return;
            _escapeFrame = Time.frameCount;
            if (_tool != null)
            {
                if (!_tool.Cancel())
                    SetTool(BuildToolKind.None);
            }
            else if (_itemMenu.IsOpen)
                CloseItems();
            else
                Exit();
        }

        // NOTE: Any menu panel (the pause menu from the HUD button, a screen) closes build mode — a held item goes back.
        private void OnPanelOpened(MenuPanelId _) => Exit();

        // Right-click: out of the tool (a drag in progress is dropped with it, a held item goes back).
        private void BackOut()
        {
            if (IsActive && _tool != null)
                SetTool(BuildToolKind.None);
        }

        private void Rotate()
        {
            if (IsActive && _tool is IRotatableTool rotatable)
                rotatable.Rotate();
        }

        private void SetTool(BuildToolKind kind)
        {
            _tool?.Exit();
            _tool = kind == BuildToolKind.None ? null : _tools.GetValueOrDefault(kind);
            _tool?.Enter();
            _toolbar.SetSelected(CurrentTool);
            _toolbar.SetHint(BuildToolLabels.Hint(CurrentTool));
            _toolbar.HideCursor();
            _itemMenu.SetSelected(CurrentTool == BuildToolKind.PlaceItem ? _placeItem.Item : null);
            GameEventsRelay.OnBuildToolChanged.Invoke(CurrentTool);
        }

        private void CloseItems()
        {
            _itemMenu.Close();
            _toolbar.SetItemsOpen(false);
        }

        private void CreateTools()
        {
            var view = presenter.View;
            var views = GameConfig.Instance.BuildViews;
            _ghosts = new PartGhostPool(transform, view.Space, views, Settings.GhostMaterial);
            _context = new BuildToolContext(new PlanPreview(view, _ghosts, Settings),
                new ItemPreview(_ghosts, itemPresenter, view.Space, views.WallThickness), _toolbar, Settings);

            _tools[BuildToolKind.Wall] = new WallTool(_context);
            _tools[BuildToolKind.Door] = new PlacePartTool(_context, BuildToolKind.Door, () => BuildManager.Instance.FindPart(Settings.DoorPartId));
            _tools[BuildToolKind.GuildDoor] = new PlacePartTool(_context, BuildToolKind.GuildDoor, FindGuildDoorPart);
            _tools[BuildToolKind.Remove] = new RemoveTool(_context);
            _tools[BuildToolKind.PlaceItem] = _placeItem = new PlaceItemTool(_context);
            _tools[BuildToolKind.MoveItem] = _moveItem = new MoveItemTool(_context);
            _pickUp = new ItemPickUp(_context);
        }

        private void RefreshButtons()
        {
            var manager = BuildManager.Instance;
            _toolbar.SetButtonText(BuildToolKind.Wall, BuildToolLabels.Button("Wall", manager.PlainWall));
            _toolbar.SetButtonText(BuildToolKind.Door, BuildToolLabels.Button("Door", manager.FindPart(Settings.DoorPartId)));
            _toolbar.SetButtonText(BuildToolKind.GuildDoor, BuildToolLabels.Button("Guild Door", FindGuildDoorPart()));
            _toolbar.SetButtonText(BuildToolKind.Remove, "Remove");
        }

        // The camera's forward in cell space (x, z), flattened — wall items go on the side of a wall it sees.
        private Vector2 ViewDirection(BuildWorldSpace space)
        {
            if (!worldCamera)
                return Vector2.zero;
            var origin = space.ToCell(Vector3.zero);
            var direction = space.ToCell(worldCamera.transform.forward) - origin;
            return direction.sqrMagnitude > 1e-6f ? direction.normalized : Vector2.zero;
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