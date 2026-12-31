// Game-scene owner of avatars: one per adventurer at the guild; arrivals one at a time and quest parties leaving together
// by the guild door's lane; daily schedule at activity spots (their own bed, supper, shopping, leisure); fix-ups on changes.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Walks on GuildNavigationHost's navigator (the build system's rooms
    // and items). Everyone at the guild appears once that grid is first built; join events before Start are ignored.
    // NOTE: No `using System;` — it would make Random ambiguous (System.Action is written out instead).
    public class AvatarManager : Singleton<AvatarManager>, IGuestAvatarHost
    {
        [SerializeField] private Grid grid;
        [SerializeField] private Camera worldCamera;
        [Tooltip("Spawned avatars go under this.")]
        [SerializeField] private Transform avatarsParent;

        private readonly Dictionary<int, AdventurerAvatar> _avatars = new();
        private readonly List<AdventurerAvatar> _snapshot = new();
        private readonly List<Vector2Int> _path = new();
        private readonly ArrivalQueue _arrivals = new();
        private readonly FurnitureExits _exits = new();
        private readonly List<Adventurer> _waitingInjured = new();
        private GuildNavigationHost _host;
        private GuildNavigator _navigator;
        private PartyProcessions _processions;
        private GuestAvatars _guests;
        private AvatarSettings _settings;
        private Vector2Int _entrance;
        private SidestepSolver _sidesteps;
        private bool _hasEntrance;
        private bool _isReady;
        private bool _spawnPending;
        private int _navVersion = -1;

        public IReadOnlyDictionary<int, AdventurerAvatar> Avatars => _avatars;
        public GuildNavigator Navigator => _navigator;
        // Avatars of non-members (applicants) — walked and fixed up here, sent around by ApplicantAvatars.
        public GuestAvatars Guests => _guests;

        private static long Now => RequestManager.NowMinutes;
        private static bool IsAtGuild(Adventurer a) =>
            a.Status is AdventurerStatus.Idle or AdventurerStatus.SignedUp or AdventurerStatus.Injured;

        // NOTE: At the guild — and during sleep hours only with a bed (a member without one lodges outside for the night).
        private bool IsPresent(Adventurer a)
        {
            if (!IsAtGuild(a))
                return false;
            if (!BedManager.HasInstance || BedManager.Instance.HasBed(a.Id))
                return true;

            var minuteOfDay = (int)(Now % GameCalendar.MinutesPerDay);
            return !AvatarSchedule.IsSleepTime(minuteOfDay, _settings);
        }

        protected override void OnSingletonAwake()
        {
            _settings = GameConfig.Instance.Avatars;
            _processions = new PartyProcessions(this);
            _guests = new GuestAvatars(this);
            _sidesteps = new SidestepSolver(CellOf);
        }

        private void OnEnable()
        {
            GameEventsRelay.OnAdventurerJoined.AddListener(OnAdventurerJoined);
            GameEventsRelay.OnAdventurerLeft.AddListener(OnAdventurerLeft);
            GameEventsRelay.OnAdventurerChanged.AddListener(OnAdventurerChanged);
            GameEventsRelay.OnNavigationRebuilt.AddListener(OnNavigationRebuilt);
            GameEventsRelay.OnHourStarted.AddListener(OnHourStarted);
            GameEventsRelay.OnBedChanged.AddListener(OnBedChanged);
            GameEventsRelay.OnActivitySpotLost.AddListener(OnSpotLost);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnAdventurerJoined.RemoveListener(OnAdventurerJoined);
            GameEventsRelay.OnAdventurerLeft.RemoveListener(OnAdventurerLeft);
            GameEventsRelay.OnAdventurerChanged.RemoveListener(OnAdventurerChanged);
            GameEventsRelay.OnNavigationRebuilt.RemoveListener(OnNavigationRebuilt);
            GameEventsRelay.OnHourStarted.RemoveListener(OnHourStarted);
            GameEventsRelay.OnBedChanged.RemoveListener(OnBedChanged);
            GameEventsRelay.OnActivitySpotLost.RemoveListener(OnSpotLost);
        }

        // NOTE: The host makes its navigator in Awake, but builds the grid on the build system's first OnRoomsChanged — which
        // may come after this Start. Until then nobody can stand anywhere, so the first appearance waits for it.
        private void Start()
        {
            if (!GuildNavigationHost.HasInstance)
            {
                Debug.LogError("[AvatarManager] Needs a GuildNavigationHost in the scene.", this);
                enabled = false;
                return;
            }

            _host = GuildNavigationHost.Instance;
            _navigator = _host.Navigator;
            _isReady = true;
            if (_host.NavGrid.Version > 0)
                SpawnEveryone();
            else
                _spawnPending = true;
        }

        // NOTE: Everyone at the guild appears at a random free cell, then plans their first activity next frame.
        private void SpawnEveryone()
        {
            _spawnPending = false;
            ResolveEntrance();
            if (!AdventurerManager.HasInstance)
                return;
            foreach (var adventurer in AdventurerManager.Instance.Adventurers)
            {
                if (IsPresent(adventurer))
                    Spawn(adventurer, atEntrance: false);
            }
        }

        protected override void OnDestroy()
        {
            ActivitySpotRegistry.ClearReservations();
            PlaceholderAvatarSheets.Clear();
            AvatarFactory.ResetWarnings();
            base.OnDestroy();
        }

        public bool TryGet(int adventurerId, out AdventurerAvatar avatar) => _avatars.TryGetValue(adventurerId, out avatar);

        // Debug and testing: removes every avatar and spawns everyone at the guild again.
        public void RespawnAll()
        {
            _processions.Clear();
            _arrivals.Clear();
            foreach (var avatar in new List<AdventurerAvatar>(_avatars.Values))
                Despawn(avatar.AdventurerId);
            if (_isReady)
                SpawnEveryone();
        }

        // ---------- Frame: furniture, processions, arrivals, the schedule ----------

        // NOTE: The entrance is re-snapped whenever the host's blocked cells change (items, furniture). Processions and
        // arrivals run on scaled time (pause freezes them, like walking). Then one schedule read per frame: an avatar
        // re-plans when the schedule's activity differs from what it planned for, or when its leisure dwell runs out.
        // Leavers (incl. gathering parties) are skipped.
        private void Update()
        {
            if (!_isReady || _spawnPending)
                return;

            if (_host.Version != _navVersion)
                ResolveEntrance();

            var delta = Time.deltaTime;
            _processions.Tick(delta);
            TickArrivals(delta);

            if (_avatars.Count == 0 && _guests.Count == 0)
                return;

            var now = Now;
            var desired = DesiredNow(now);

            _snapshot.Clear();
            _snapshot.AddRange(_avatars.Values);
            foreach (var avatar in _snapshot)
            {
                if (!avatar || avatar.IsLeaving)
                    continue;

                var adventurer = AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(avatar.AdventurerId) : null;
                var wanted = adventurer is { Status: AdventurerStatus.Injured } ? AvatarActivity.Rest : desired;

                var scheduleChanged = avatar.PlannedFor != wanted;
                var dwellOver = !avatar.IsWalking && now >= avatar.NextDecisionAt;
                if (scheduleChanged || dwellOver)
                    Plan(avatar, wanted, now);
            }
            
            // NOTE: After planning — routes set this frame are what walkers ease around (the snapshot holds every avatar,
            // guests included — added after the planning loop, which never plans them).
            _guests.AddTo(_snapshot);
            _sidesteps.Solve(_snapshot, _navigator, GameConfig.Instance.AvatarSidestep);
        }

        // NOTE: Whoever's turn it is appears at the entrance — if still at the guild and not already shown.
        private void TickArrivals(float deltaTime)
        {
            var gap = GameConfig.Instance.Processions.ArrivalGapSeconds;
            while (_arrivals.TryNext(deltaTime, gap, out var id))
            {
                deltaTime = 0f;
                var adventurer = AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(id) : null;
                if (adventurer != null && IsPresent(adventurer))
                    Spawn(adventurer, atEntrance: true);
            }
        }

        private AvatarActivity DesiredNow(long now)
        {
            var minuteOfDay = (int)(now % GameCalendar.MinutesPerDay);
            var hasTavern = TavernManager.HasInstance && TavernManager.Instance.Best.effect;
            var hasArmory = ArmoryManager.HasInstance && ArmoryManager.Instance.StockTier > 0;
            return AvatarSchedule.Desired(minuteOfDay, _settings, hasTavern, hasArmory,
                                          GameConfig.Instance.Tavern.SupperHour, GameConfig.Instance.Equipment.ShoppingHour);
        }

        // NOTE: Spot kind by activity. Resting (injured) tries a free infirmary bed first, then their own bed, then a seat;
        // sleeping uses their own bed, then a seat; everything falls back to wandering. Spot activities hold until the
        // schedule changes, an infirmary bed frees up (SendInjuredToInfirmary) or their spot goes (OnSpotLost); leisure
        // re-decides after its dwell.
        private void Plan(AdventurerAvatar avatar, AvatarActivity activity, long now)
        {
            ActivitySpotRegistry.Release(avatar.AdventurerId);
            avatar.PlannedFor = activity;

            var atSpot = activity switch
            {
                AvatarActivity.Rest => TryGoToSpot(avatar, SpotKind.Bed, IsUsableInfirmaryBed) ||
                                       TryGoToSpot(avatar, SpotKind.Bed, OwnBed(avatar)) ||
                                       TryGoToSpot(avatar, SpotKind.Seat),
                AvatarActivity.Sleep => TryGoToSpot(avatar, SpotKind.Bed, OwnBed(avatar)) || TryGoToSpot(avatar, SpotKind.Seat),
                AvatarActivity.Supper => TryGoToSpot(avatar, SpotKind.Table),
                AvatarActivity.Shop => TryGoToSpot(avatar, SpotKind.Counter),
                _ => Random.value < _settings.SeatChance && TryGoToSpot(avatar, SpotKind.Seat)
            };

            var holds = atSpot && activity != AvatarActivity.Leisure;
            avatar.NextDecisionAt = holds ? long.MaxValue : now + Random.Range(_settings.DwellMinutes.x, _settings.DwellMinutes.y + 1);

            if (!atSpot)
                WanderTo(avatar);
        }

        // NOTE: Only the Bed spot in their own bed's model — never someone else's. No bed (or a model without a spot, like a
        // placeholder box) offers nothing, so they take a seat.
        private System.Func<ActivitySpot, bool> OwnBed(AdventurerAvatar avatar)
        {
            var bedId = BedManager.HasInstance ? BedManager.Instance.BedOf(avatar.AdventurerId) : 0;
            return spot => bedId != 0 && spot.ItemId == bedId && _navigator.IsWalkable(CellOf(spot.Position));
        }

        // NOTE: Public for guests (applicants sent to the office's spots); members go through Plan.
        public bool TryGoToSpot(AdventurerAvatar avatar, SpotKind kind, int roomId = -1) =>
            TryGoToSpot(avatar, kind, spot =>
            {
                var cell = CellOf(spot.Position);
                return _navigator.IsWalkable(cell) && (roomId == -1 || _navigator.RoomOf(cell) == roomId);
            });

        // NOTE: Only spots passing `usable` are offered. Spots on furniture (chairs, beds) sit on blocked cells: the path ends
        // at the nearest free cell beside the spot (on the avatar's side), which is remembered as where they'll get up later;
        // then the final step goes onto the spot, they face its arrow and sit / lie at its height (counters: standing) — and
        // the spot is marked reached (an infirmary patient starts recovering faster only from then on).
        private bool TryGoToSpot(AdventurerAvatar avatar, SpotKind kind, System.Func<ActivitySpot, bool> usable)
        {
            if (!ActivitySpotRegistry.TryReserve(kind, avatar.AdventurerId, usable, out var target))
                return false;

            if (!_navigator.TryNearestFree(CellOf(target.Position), avatar.Cell, out var approach) || !TryRouteTo(avatar, approach))
            {
                ActivitySpotRegistry.Release(avatar.AdventurerId);
                return false;
            }

            _exits.Remember(avatar.AdventurerId, approach);
            var adventurerId = avatar.AdventurerId;
            var facing = target.Facing;
            var surface = target.Position.y;
            var pose = PoseFor(kind);
            avatar.Walk(_path, target.Position, () =>
            {
                avatar.FaceTowards(facing);
                avatar.SetPose(pose, surface);
                ActivitySpotRegistry.MarkReached(target, adventurerId);
            });
            return true;
        }

        // A patient bed someone can reach: infirmary bed furniture working in an infirmary (InfirmaryCare).
        private bool IsUsableInfirmaryBed(ActivitySpot spot) =>
            _navigator.IsWalkable(CellOf(spot.Position)) && InfirmaryCare.IsInfirmaryBed(spot);

        private static bool HoldsInfirmaryBed(int adventurerId) =>
            ActivitySpotRegistry.TryGetHeld(adventurerId, out var spot) && InfirmaryCare.IsInfirmaryBed(spot);
        
        // NOTE: Fills _path from the avatar to goal. An avatar on furniture (sitting/lying on a blocked cell, whose neighbors
        // may all be blocked too — a bed between beds) first gets up onto a free cell beside it, the side it came from; it's
        // moved there only once the whole route exists, so a failed route leaves it where it is.
        private bool TryRouteTo(AdventurerAvatar avatar, Vector2Int goal)
        {
            var start = avatar.Cell;
            if (_navigator.IsFree(start) || !_navigator.IsWalkable(start))
                return _navigator.TryFindPath(start, goal, _settings.MaxPathNodes, _path);

            if (!_exits.TryResolve(_navigator, avatar.AdventurerId, start, out var exit) ||
                !_navigator.TryFindPath(exit, goal, _settings.MaxPathNodes, _path))
                return false;

            avatar.PlaceAt(exit); // Stands up beside the furniture (PlaceAt stops and stands them).
            return true;
        }

        // NOTE: Free cells only. No path → just stand (or stay seated); the next dwell or schedule change tries again.
        private void WanderTo(AdventurerAvatar avatar)
        {
            if (!_navigator.TryRandomFreeCell(out var target))
                return;

            if (TryRouteTo(avatar, target))
                avatar.Walk(_path, null, null);
            else
                avatar.Stop();
        }

        // NOTE: Seats, tables and waiting chairs (applicants in the office) seat them; beds lay them down; counters keep them
        // standing.
        private static AvatarPose PoseFor(SpotKind kind) => kind switch
        {
            SpotKind.Seat or SpotKind.Table or SpotKind.Waiting => AvatarPose.Sit,
            SpotKind.Bed => AvatarPose.Sleep,
            _ => AvatarPose.Stand
        };

        // ---------- Arrivals / departures ----------

        private void OnAdventurerJoined(Adventurer adventurer)
        {
            if (_isReady && IsPresent(adventurer))
                _arrivals.Enqueue(adventurer.Id);
        }

        private void OnAdventurerLeft(Adventurer adventurer)
        {
            _arrivals.Remove(adventurer.Id);
            Despawn(adventurer.Id);
        }

        // NOTE: Only at-guild ↔ away transitions matter (Signed up ↔ Idle keeps them here). Arrivals wait their turn at the
        // entrance; a quest party's members join its procession, everyone else walks out alone.
        private void OnAdventurerChanged(Adventurer adventurer)
        {
            if (!_isReady)
                return;

            var here = IsPresent(adventurer);
            var hasAvatar = _avatars.TryGetValue(adventurer.Id, out var avatar);

            switch (here)
            {
                case true when !hasAvatar:
                    _arrivals.Enqueue(adventurer.Id);
                    break;
                case true when avatar.IsLeaving:
                    avatar.IsLeaving = false; // Called back before reaching the door (a procession drops them next tick).
                    avatar.PlannedFor = AvatarActivity.None;
                    break;
                case false when hasAvatar && !avatar.IsLeaving:
                    if (!_processions.TryJoin(avatar, adventurer))
                        Leave(avatar);
                    break;
            }
        }

        // NOTE: At the entrance, or a random FREE cell (never on furniture). Never for an id that's a guest (an applicant
        // being accepted is adopted instead — AdoptGuest).
        private void Spawn(Adventurer adventurer, bool atEntrance)
        {
            if (_avatars.ContainsKey(adventurer.Id) || _guests.Contains(adventurer.Id))
                return;

            Vector2Int cell;
            if (atEntrance && _hasEntrance)
                cell = _entrance;
            else if (!_navigator.TryRandomFreeCell(out cell))
                return;

            _avatars[adventurer.Id] = CreateAvatar(adventurer, cell);
        }

        // NOTE: Frees their spot, walks to the entrance (getting up off furniture first), then disappears; with no path,
        // disappears right away.
        private void Leave(AdventurerAvatar avatar)
        {
            ActivitySpotRegistry.Release(avatar.AdventurerId);
            avatar.IsLeaving = true;
            var id = avatar.AdventurerId;

            if (_hasEntrance && TryRouteTo(avatar, _entrance))
                avatar.Walk(_path, null, () =>
                {
                    if (avatar.IsLeaving)
                        Despawn(id);
                });
            else
                Despawn(id);
        }

        private void Despawn(int adventurerId)
        {
            ActivitySpotRegistry.Release(adventurerId);
            _exits.Forget(adventurerId);
            if (!_avatars.Remove(adventurerId, out var avatar))
                return;

            if (avatar)
                Destroy(avatar.gameObject);
        }

        // ---------- IProcessionHost ----------

        public bool TryGetEntrance(out Vector2Int cell)
        {
            cell = _entrance;
            return _hasEntrance;
        }

        public bool TryWalkTo(AdventurerAvatar avatar, Vector2Int cell, System.Action onArrived)
        {
            if (!avatar || !TryRouteTo(avatar, cell))
                return false;

            avatar.Walk(_path, null, onArrived);
            return true;
        }

        public void WalkOut(AdventurerAvatar avatar)
        {
            if (avatar)
                Leave(avatar);
        }

        public Vector3 CellCentre(Vector2Int cell)
        {
            var corner = grid.CellToWorld(new Vector3Int(cell.x, cell.y, 0));
            return new Vector3(corner.x + 0.5f, _settings.FloorHeight, corner.z + 0.5f);
        }
        
        // ---------- Guests (IGuestAvatarHost) ----------

        public AdventurerAvatar CreateAvatar(Adventurer adventurer, Vector2Int cell)
        {
            var parent = avatarsParent ? avatarsParent : transform;
            var avatar = AvatarFactory.Create(adventurer, parent, worldCamera, grid, _settings);
            avatar.PlaceAt(cell);
            avatar.PlannedFor = AvatarActivity.None;
            avatar.NextDecisionAt = Now;
            return avatar;
        }

        public void ForgetExit(int adventurerId) => _exits.Forget(adventurerId);

        // An accepted applicant: their guest avatar becomes a member's avatar where it stands and starts the daily schedule
        // (or walks out if it's their time to be away). False = they had no avatar (the arrival queue brings them in).
        // NOTE: Their spot reservation and furniture exit carry over — the first Plan releases the spot and gets them up.
        public bool AdoptGuest(int adventurerId)
        {
            if (!_guests.TryRelease(adventurerId, out var avatar))
                return false;

            _arrivals.Remove(adventurerId);
            if (!_avatars.TryAdd(adventurerId, avatar))
            {
                Destroy(avatar.gameObject);
                return true;
            }

            avatar.IsLeaving = false;
            avatar.PlannedFor = AvatarActivity.None;
            avatar.NextDecisionAt = Now;

            var adventurer = AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(adventurerId) : null;
            if (adventurer == null || !IsPresent(adventurer))
                Leave(avatar);
            return true;
        }

        // ---------- Grid upkeep ----------

        // NOTE: The host rebuilt the grid (rooms changed). Processions are dropped first (their cells and paths may be gone);
        // then avatars on cells that are no longer walkable go to the entrance; everyone re-plans, and leavers (incl. former
        // procession members) re-path to the door. Guests get the same fix-up; ApplicantAvatars sends them on next frame.
        private void OnNavigationRebuilt()
        {
            if (!_isReady)
                return;
            if (_spawnPending)
            {
                SpawnEveryone();
                return;
            }

            _processions.Clear();
            ResolveEntrance();
            foreach (var avatar in new List<AdventurerAvatar>(_avatars.Values))
            {
                if (!_navigator.IsWalkable(avatar.Cell))
                {
                    if (_hasEntrance)
                        avatar.PlaceAt(_entrance);
                    else
                    {
                        Despawn(avatar.AdventurerId);
                        continue;
                    }
                }

                if (avatar.IsLeaving)
                    Leave(avatar);
                else
                {
                    ActivitySpotRegistry.Release(avatar.AdventurerId);
                    avatar.Stop();
                    avatar.PlannedFor = AvatarActivity.None;
                }
            }

            _guests.AfterRoomsChanged(_navigator);
        }

        // NOTE: Members without a bed walk out at bedtime and come back at dawn (OnAdventurerChanged does the spawn/leave);
        // then injured adventurers resting elsewhere move into any free infirmary beds.
        private void OnHourStarted(GameDateTime _)
        {
            if (!_isReady || !AdventurerManager.HasInstance)
                return;
            foreach (var adventurer in AdventurerManager.Instance.Adventurers)
                OnAdventurerChanged(adventurer);

            SendInjuredToInfirmary();
        }

        // NOTE: At most one per free infirmary bed, worst injuries first — they re-plan next frame (Rest tries the infirmary
        // first). Anyone already holding an infirmary bed (lying there or on the way) stays put; the rest keep resting.
        private void SendInjuredToInfirmary()
        {
            var free = ActivitySpotRegistry.CountFree(SpotKind.Bed, IsUsableInfirmaryBed);
            if (free <= 0)
                return;

            _waitingInjured.Clear();
            foreach (var adventurer in from avatar in _avatars.Values where avatar && !avatar.IsLeaving && !HoldsInfirmaryBed(avatar.AdventurerId)
                     select AdventurerManager.Instance.Find(avatar.AdventurerId) into adventurer where adventurer is { Status: AdventurerStatus.Injured } select adventurer)
            {
                _waitingInjured.Add(adventurer);
            }

            _waitingInjured.Sort((a, b) => b.Injury.CompareTo(a.Injury));
            for (var i = 0; i < _waitingInjured.Count && i < free; i++)
            {
                if (_avatars.TryGetValue(_waitingInjured[i].Id, out var avatar))
                    avatar.PlannedFor = AvatarActivity.None;
            }
        }

        // NOTE: They got a bed (or lost theirs): presence is checked again first (someone given a bed at night comes in now;
        // someone losing theirs at night walks out; a newcomer is only queued once), then they re-plan where they sleep.
        private void OnBedChanged(Adventurer adventurer, int _)
        {
            OnAdventurerChanged(adventurer);
            if (_avatars.TryGetValue(adventurer.Id, out var avatar) && !avatar.IsLeaving)
                avatar.PlannedFor = AvatarActivity.None;
        }

        // NOTE: The spot they held went away (its item was moved, ranked up or removed — the model is made again). They plan
        // again next frame; a guest is left to ApplicantAvatars. Only marks — this runs from inside the model's OnDisable.
        private void OnSpotLost(int adventurerId)
        {
            if (_avatars.TryGetValue(adventurerId, out var avatar) && avatar && !avatar.IsLeaving)
                avatar.PlannedFor = AvatarActivity.None;
        }

        // NOTE: Where arrivals appear and leavers walk to: the guild door lane's cell on the grounds' edge, snapped to the
        // nearest free cell. No guild door yet = no entrance (arrivals then appear at a random free cell; leavers vanish where
        // they stand).
        private void ResolveEntrance()
        {
            _navVersion = _host.Version;
            _hasEntrance = _host.HasDoorLane &&
                           _navigator.TryNearestFree(_host.DoorLane.ArrivalCell, _host.DoorLane.InsideCell, out _entrance);
        }

        private Vector2Int CellOf(Vector3 position)
        {
            var cell = grid.WorldToCell(position);
            return new Vector2Int(cell.x, cell.y);
        }
    }
}