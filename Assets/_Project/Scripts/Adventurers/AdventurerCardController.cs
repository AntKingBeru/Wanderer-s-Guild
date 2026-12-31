// Shows the floating card for a clicked adventurer, keeps it beside them, outlines their bed, and closes it on click-away,
// Esc, panels, build mode, or them leaving.
using UnityEngine;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    // NOTE: After the interaction controller (100) and the avatars' billboards (120), so it sees this frame's click and pose.
    [DefaultExecutionOrder(130)]
    public class AdventurerCardController : Singleton<AdventurerCardController>
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private WorldViewPresenter view;
        [SerializeField] private GamePanelHost panels;

        private ScopedActionListener _escapeListener;
        private InputAction _point, _click;
        private AdventurerCardView _card;
        private int _outlinedBed;
        private int _adventurerId = -1;
        private int _openedFrame = -1;
        private int _escapeFrame = -1;

        public bool IsOpen => _adventurerId >= 0;
        
        // The adventurer whose card is open (−1 = none).
        public int OpenAdventurerId => _adventurerId;

        // True while the card is open or Esc closed it this frame — the pause menu ignores that Esc.
        public bool BlocksEscape => IsOpen || _escapeFrame == Time.frameCount;

        private void OnEnable()
        {
            var bindings = GameConfig.Instance.InputBindings;
            _escapeListener = new ScopedActionListener(bindings.PauseMenu, _ => OnEscape());
            _point = Enable(bindings.Point);
            _click = Enable(bindings.WorldClick);

            GameEventsRelay.OnAdventurerCardRequested.AddListener(Open);
            GameEventsRelay.OnAdventurerChanged.AddListener(OnAdventurerEvent);
            GameEventsRelay.OnAdventurerLeveledUp.AddListener(OnAdventurerEvent);
            GameEventsRelay.OnHourStarted.AddListener(OnHourStarted);
            GameEventsRelay.OnMenuPanelOpened.AddListener(OnPanelOpened);
            GameEventsRelay.OnBuildModeChanged.AddListener(OnBuildModeChanged);
            GameEventsRelay.OnBedChanged.AddListener(OnBedChanged);
            GameEventsRelay.OnMoodChanged.AddListener(OnMoodChanged);
        }

        private void OnDisable()
        {
            _escapeListener?.Dispose();
            GameEventsRelay.OnAdventurerCardRequested.RemoveListener(Open);
            GameEventsRelay.OnAdventurerChanged.RemoveListener(OnAdventurerEvent);
            GameEventsRelay.OnAdventurerLeveledUp.RemoveListener(OnAdventurerEvent);
            GameEventsRelay.OnHourStarted.RemoveListener(OnHourStarted);
            GameEventsRelay.OnMenuPanelOpened.RemoveListener(OnPanelOpened);
            GameEventsRelay.OnBuildModeChanged.RemoveListener(OnBuildModeChanged);
            GameEventsRelay.OnBedChanged.RemoveListener(OnBedChanged);
            GameEventsRelay.OnMoodChanged.RemoveListener(OnMoodChanged);
            Close();
        }

        private void Start()
        {
            _card = view ? AdventurerCardView.Bind(view.DocumentRoot, OpenDetails, Close) : null;
            if (_card == null)
                Debug.LogError("[AdventurerCardController] Missing 'world-card' elements in WorldView.uxml.", this);
        }

        // Shows (or moves) the card to this adventurer and outlines their bed.
        public void Open(int adventurerId)
        {
            if (_card == null || !AdventurerManager.HasInstance)
                return;

            var adventurer = AdventurerManager.Instance.Find(adventurerId);
            if (adventurer == null)
                return;

            _adventurerId = adventurerId;
            _openedFrame = Time.frameCount;
            RefreshContent(adventurer);
            _card.Show();
            Follow();
            OutlineBedOf(adventurerId);
        }

        public void Close()
        {
            ClearBedOutline();
            _adventurerId = -1;
            _card?.Hide();
        }

        // NOTE: A click this frame that opened the card is ignored; any other press outside UI closes it (another avatar's
        // click re-targets it first, through the event).
        private void LateUpdate()
        {
            if (!IsOpen)
                return;

            if (!AvatarManager.HasInstance || !AvatarManager.Instance.TryGet(_adventurerId, out _) ||
                _click != null && _click.WasPressedThisFrame() &&
                Time.frameCount != _openedFrame && !view.IsPointerOverUI(_point.ReadValue<Vector2>()))
            {
                Close();
                return;
            }

            Follow();
        }

        private void RefreshContent(Adventurer adventurer) =>
            _card.SetContent(adventurer, RequestManager.NowMinutes, PartyName(adventurer), BedLine(adventurer), MoodOf(adventurer));

        private static MoodSnapshot? MoodOf(Adventurer adventurer) =>
            SatisfactionManager.HasInstance ? SatisfactionManager.Instance.Snapshot(adventurer) : null;

        private void OnMoodChanged(Adventurer adventurer, SatisfactionLevel _) => OnAdventurerEvent(adventurer);

        private void Follow()
        {
            if (!AvatarManager.Instance.TryGet(_adventurerId, out var avatar) ||
                !avatar.TryGetComponent(out AvatarInteractable interactable))
                return;

            var viewport = worldCamera.WorldToViewportPoint(interactable.LabelAnchor);
            if (viewport.z <= 0f)
            {
                _card.Hide();
                return;
            }

            var settings = GameConfig.Instance.Avatars;
            var scale = view.PixelScale;
            var size = view.RenderSize;
            var pixel = new Vector2(viewport.x * size.x, (1f - viewport.y) * size.y) + settings.CardOffset * scale;
            var local = view.ViewToLocal(pixel);
            Rect area = new(Vector2.zero, view.ViewToLocal(size));

            _card.Show();
            _card.Place(local, area, view.ViewToLocal(new Vector2(0f, settings.CardTopMargin * scale)).y);
        }

        // ---------- Bed outline ----------

        // NOTE: Through ItemHighlights (by item id), so the outline stays on while the bed's model is made again (a move or a
        // rank-up) and no other outline owner clears it.
        private void OutlineBedOf(int adventurerId)
        {
            ClearBedOutline();
            _outlinedBed = BedManager.HasInstance ? BedManager.Instance.BedOf(adventurerId) : 0;
            if (_outlinedBed != 0)
                ItemHighlights.Add(_outlinedBed);
        }

        private void ClearBedOutline()
        {
            if (_outlinedBed != 0)
                ItemHighlights.Remove(_outlinedBed);
            _outlinedBed = 0;
        }

        // ---------- Buttons / input ----------

        // NOTE: Opens the roster with this adventurer selected (one-shot), then closes the card.
        private void OpenDetails()
        {
            if (!IsOpen || !panels || panels.IsBusy || panels.HasOpenPanel)
                return;

            var id = _adventurerId;
            Close();
            RosterPanel.SelectOnNextOpen(id);
            panels.Open(MenuPanelId.Roster);
        }

        private void OnEscape()
        {
            if (!IsOpen)
                return;
            _escapeFrame = Time.frameCount;
            Close();
        }

        // ---------- Events ----------

        private void OnAdventurerEvent(Adventurer adventurer)
        {
            if (IsOpen && adventurer.Id == _adventurerId) RefreshContent(adventurer);
        }

        private void OnHourStarted(GameDateTime _)
        {
            if (!IsOpen || !AdventurerManager.HasInstance)
                return;

            var adventurer = AdventurerManager.Instance.Find(_adventurerId);
            if (adventurer != null)
                RefreshContent(adventurer);
        }

        // NOTE: They got a bed (or lost theirs) while the card is open: new text and the new bed outlined.
        private void OnBedChanged(Adventurer adventurer, int _)
        {
            if (!IsOpen || adventurer.Id != _adventurerId)
                return;

            RefreshContent(adventurer);
            OutlineBedOf(_adventurerId);
        }

        private void OnPanelOpened(MenuPanelId _) => Close();

        private void OnBuildModeChanged(bool active)
        {
            if (active)
                Close();
        }

        private static string PartyName(Adventurer adventurer)
        {
            var party = PartyManager.HasInstance ? PartyManager.Instance.PartyOf(adventurer.Id) : null;
            return party != null ? party.Name : string.Empty;
        }

        // "No bed", or nothing when they have one (it's outlined instead).
        private static string BedLine(Adventurer adventurer) =>
            BedManager.HasInstance ? BedManager.Instance.LineFor(adventurer.Id) : string.Empty;

        private static InputAction Enable(InputActionReference reference)
        {
            var action = reference ? reference.action : null;
            action?.Enable();
            return action;
        }
    }
}