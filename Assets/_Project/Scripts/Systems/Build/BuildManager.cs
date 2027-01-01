// Owns the guild's building: the room-part layout and its rooms. Loads them (save or starting layout), checks and carries
// out changes (paying and refunding), raises the build events and saves them.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Order −30 like the old FacilityManager: after SaveGameService
    // (−50) has loaded. Logic only — BuildWorldPresenter shows it.
    [DefaultExecutionOrder(-30)]
    public class BuildManager : Singleton<BuildManager>, ISaveContributor
    {
        private readonly IBuildWallet _guildWallet = new GuildBuildWallet();
        private readonly IBuildWallet _freeWallet = new UnlimitedBuildWallet();
        private BuildSettings _settings;
        private Dictionary<string, RoomPartData> _parts = new();

        public BuildGrid Grid { get; private set; }
        public BuildingLayout Layout { get; private set; }
        public RoomMap Rooms { get; private set; }

        // NOTE: Validators (3e) and room contents are added to this; tools plan every change through Plan().
        public RoomChangeEvaluator Evaluator { get; private set; }

        public RoomPartData PlainWall => FindPart(_settings.PlainWallId);
        public IEnumerable<RoomPartData> Catalog => _parts.Values;

        // NOTE: Without a GuildManager (the build sandbox) building is free.
        public IBuildWallet Wallet => GuildManager.HasInstance ? _guildWallet : _freeWallet;

        // NOTE: False until the player builds the guild door (an objective) — adventurers don't come before that (3f).
        // It can't be removed, only moved, so once true it stays true.
        public bool HasGuildDoor => Layout.GuildDoor != null;

        protected override void OnSingletonAwake()
        {
            _settings = GameConfig.Instance.Build;
            if (_settings.RoomParts)
                _parts = _settings.RoomParts.BuildLookup();
            if (_parts.Count == 0)
                Debug.LogWarning("[BuildManager] The room part database is empty or unassigned (GameConfig › Build).", this);

            Grid = BuildGrid.From(_settings);
            if (!Grid.FitsEvenly)
                Debug.LogWarning("[BuildManager] GameConfig › Build › Area doesn't split into whole modules; the rest is unused.", this);

            Evaluator = new RoomChangeEvaluator(_settings.RoomPartRefund);
            Evaluator.AddValidator(new GuildDoorLaneRule());
            Restore(SaveGameService.HasInstance ? SaveGameService.Instance.LoadedData : null);
        }

        private void Start()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Register(this);
            GameEventsRelay.OnRoomsChanged.Invoke(Rooms);
        }

        protected override void OnDestroy()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Unregister(this);
            base.OnDestroy();
        }

        public RoomPartData FindPart(string partId) =>
            partId != null && _parts.TryGetValue(partId, out var part) ? part : null;

        // Checks a planned change against the current layout and gold (planReason: why the planner gave none).
        public RoomPartPlan Plan(LayoutChange change, string planReason = null) =>
            Evaluator.Evaluate(Layout, Rooms, change, Wallet.Gold, planReason);

        // Carries out an allowed plan: pays (or refunds), swaps in its layout and rooms, raises the events.
        // NOTE: A plan made before the layout last changed is checked again first.
        public bool TryCommit(RoomPartPlan plan)
        {
            if (plan == null || !plan.Allowed)
                return false;
            if (plan.BaseVersion != Layout.Version)
            {
                plan = Plan(plan.Change);
                if (!plan.Allowed)
                    return false;
            }

            var cost = plan.Check.NetCost;
            switch (cost)
            {
                case > 0 when !Wallet.TrySpend(cost):
                    return false;
                case < 0:
                    Wallet.Refund(-cost);
                    break;
            }

            var hadGuildDoor = HasGuildDoor;
            Layout = plan.Preview;
            Rooms = plan.After;

            foreach (var removed in plan.Change.Removals)
                GameEventsRelay.OnRoomPartRemoved.Invoke(removed);
            foreach (var addition in plan.Change.Additions)
                if (Layout.TryGet(addition.Edge, out var placed))
                    GameEventsRelay.OnRoomPartPlaced.Invoke(placed);
            GameEventsRelay.OnRoomsChanged.Invoke(Rooms);

            // NOTE: Only the first one — moving the guild door later doesn't raise it again.
            if (!hadGuildDoor && HasGuildDoor)
                GameEventsRelay.OnGuildDoorBuilt.Invoke(Layout.GuildDoor);
            return true;
        }

        // Works the room states out again (3e: when room stations come or go).
        public void RefreshRoomStates()
        {
            RoomStates.Refresh(Rooms, Evaluator.Contents);
            GameEventsRelay.OnRoomsChanged.Invoke(Rooms);
        }

        public void WriteTo(GameSaveData data) => LayoutSaver.WriteTo(data, Layout, Rooms);

        // NOTE: A save with room parts brings them (and the room ids and home rooms) back; otherwise — a new guild, or a save
        // from before the build system — the starting layout is laid down for free.
        private void Restore(GameSaveData data)
        {
            if (data != null && data.RoomParts.Count > 0)
            {
                Layout = LayoutLoader.FromSave(data.RoomParts, data.NextRoomPartId, FindPart);
                Rooms = RoomMapBuilder.Build(Layout, Grid, LayoutLoader.Anchors(data.RoomAnchors), data.NextRoomId,
                    Evaluator.Contents, data.HomeModules);
            }
            else
            {
                var start = _settings.StartingLayout;
                if (!start)
                    Debug.LogError("[BuildManager] No starting layout (GameConfig › Build › Starting Layout).", this);
                Layout = LayoutLoader.FromStartingLayout(start);
                Rooms = RoomMapBuilder.Build(Layout, Grid, null, 1, Evaluator.Contents, start ? start.HomeModules : null);
            }

            if (Layout.Count > 0 && (!RoomPartNetwork.IsConnected(Layout) || (HasGuildDoor && Rooms.GuildDoorRoom == null)))
                Debug.LogWarning("[BuildManager] The loaded building breaks the build rules (parts standing alone, or a guild " +
                                 "door not leading outside). Check the starting layout with its designer.", this);
        }
    }
}