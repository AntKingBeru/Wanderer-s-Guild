// Keeps the avatars' navigation in step with the building: rebuilds the edge nav grid and the guild door's lane whenever the
// rooms change (Observer), and the furniture blocks whenever furniture comes or goes.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Build sandbox until the switch-over (3f), when the AvatarManager
    // takes its navigator from here. Listens from OnEnable, so it catches BuildManager's first OnRoomsChanged (its Start).
    public class GuildNavigationHost : Singleton<GuildNavigationHost>
    {
        [Tooltip("Unity Grid with Cell Size 1 and Cell Swizzle XZY — the same grid the build presenter uses.")]
        [SerializeField] private Grid grid;

        private readonly EdgeNavGrid _navGrid = new();

        public GuildNavigator Navigator { get; private set; }
        public EdgeNavGrid NavGrid => _navGrid;

        // The guild door's kept-clear lane (HasDoorLane false before the guild door exists).
        public GuildDoorLane DoorLane { get; private set; }
        public bool HasDoorLane { get; private set; }

        // NOTE: Goes up on every rebuild — rooms or furniture. Debug views and probes re-check when it changes.
        public int Version { get; private set; }

        protected override void OnSingletonAwake()
        {
            if (!grid)
                Debug.LogError("[GuildNavigationHost] Assign the scene's Grid (furniture can't block cells without it).", this);
            Navigator = new GuildNavigator(grid, _navGrid);
        }

        private void OnEnable() => GameEventsRelay.OnRoomsChanged.AddListener(OnRoomsChanged);
        private void OnDisable() => GameEventsRelay.OnRoomsChanged.RemoveListener(OnRoomsChanged);

        // NOTE: Only when the first OnRoomsChanged was missed (the host was enabled late).
        private void Start()
        {
            if (_navGrid.Version == 0 && BuildManager.HasInstance)
                OnRoomsChanged(BuildManager.Instance.Rooms);
        }

        private void Update()
        {
            if (Navigator.RefreshObstacles())
                Version++;
        }

        // The grid cell under a world point (X/Z), as the avatars count it.
        public Vector2Int CellOf(Vector3 world)
        {
            var cell = grid.WorldToCell(world);
            return new Vector2Int(cell.x, cell.y);
        }

        // A cell's center in the world at a height above the grid.
        public Vector3 CellCentre(Vector2Int cell, float height = 0f)
        {
            var corner = grid.CellToWorld(new Vector3Int(cell.x, cell.y, 0));
            return new Vector3(corner.x + 0.5f, corner.y + height, corner.z + 0.5f);
        }

        private void OnRoomsChanged(RoomMap map)
        {
            if (!BuildManager.HasInstance || map == null)
                return;

            var layout = BuildManager.Instance.Layout;
            _navGrid.Rebuild(layout, map);
            Navigator.Refresh();
            HasDoorLane = GuildDoorLanes.TryFind(layout, map, out var lane);
            DoorLane = lane;
            Version++;
            GameEventsRelay.OnNavigationRebuilt.Invoke();
        }
    }
}