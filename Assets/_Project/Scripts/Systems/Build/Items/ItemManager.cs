// Owns the guild's items (room stations, furniture, decorations, lights): loads and saves them, checks and carries out
// item changes (paying and refunding, rank-ups), and keeps room-part changes from breaking items or room stations.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Order −29: right after BuildManager (−30), whose evaluator it
    // hooks into (ItemsFitRule, RoomStationsRule; ItemRoomContents for Active rooms). Logic only — ItemWorldPresenter shows
    // the items.
    [DefaultExecutionOrder(-29)]
    public class ItemManager : Singleton<ItemManager>, ISaveContributor
    {
        private readonly List<IItemChangeValidator> _validators = new();
        private Dictionary<string, PlaceableData> _catalog = new();
        private float _refundShare;

        public ItemLayout Items { get; private set; } = new();
        public IEnumerable<PlaceableData> Catalog => _catalog.Values;

        // NOTE: Without a GuildManager (the build sandbox) every item is unlocked.
        public GuildRank GuildRank => GuildManager.HasInstance ? GuildManager.Instance.Rank.Rank : GuildRank.National;

        protected override void OnSingletonAwake()
        {
            var settings = GameConfig.Instance.Build;
            _refundShare = settings.ItemRefund;
            if (settings.Placeables)
                _catalog = settings.Placeables.BuildLookup();
            if (_catalog.Count == 0)
                Debug.LogWarning("[ItemManager] The placeable database is empty or unassigned (GameConfig › Build).", this);

            if (!BuildManager.HasInstance)
            {
                Debug.LogError("[ItemManager] Needs a BuildManager in the scene.", this);
                enabled = false;
                return;
            }

            // NOTE: Same rule as BuildManager: a save with room parts keeps its own items (maybe none); a new guild — or a save
            // from before the build system — gets the starting layout's items for free.
            var data = SaveGameService.HasInstance ? SaveGameService.Instance.LoadedData : null;
            if (data != null && data.Items.Count > 0)
                Items = ItemPersistence.FromSave(data.Items, data.NextItemId, Find);
            else if (data == null || data.RoomParts.Count == 0)
                Items = ItemPersistence.FromStartingLayout(settings.StartingLayout);

            AddValidator(new StationRoomRule());
            AddValidator(new PermanentStationRule());
            var build = BuildManager.Instance;
            build.Evaluator.AddValidator(new ItemsFitRule(() => Items));
            build.Evaluator.AddValidator(new RoomStationsRule(() => Items));
            build.Evaluator.Contents = new ItemRoomContents(() => Items, build.Grid);
            build.RefreshRoomStates();
        }

        private void Start()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Register(this);
        }

        protected override void OnDestroy()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Unregister(this);
            base.OnDestroy();
        }

        public PlaceableData Find(string itemId) =>
            itemId != null && _catalog.TryGetValue(itemId, out var data) ? data : null;

        // A room's type, from its room stations (None = a hallway). For code and editor tools — never shown to the player.
        public RoomType RoomTypeOf(Room room) => ItemRooms.TypeOf(room, BuildManager.Instance.Rooms, Items);

        // Item rules beyond the fit rules (StationRoomRule, PermanentStationRule, then any added by game systems — the bed
        // rule), asked in the order added.
        public void AddValidator(IItemChangeValidator validator)
        {
            if (validator != null && !_validators.Contains(validator))
                _validators.Add(validator);
        }

        public void RemoveValidator(IItemChangeValidator validator) => _validators.Remove(validator);

        // Checks a request against the current building, items, rank and gold.
        public ItemPlan Plan(in ItemRequest request)
        {
            var build = BuildManager.Instance;
            var site = new ItemSiteContext(build.Layout, build.Rooms, Items);
            return ItemPlanner.Plan(request, site, GuildRank, build.Wallet.Gold, _refundShare, _validators);
        }

        // Carries out an allowed plan: pays (or refunds), swaps in its item layout, raises the item events. Rank-ups go
        // through here too (ItemRequest.RankUp) — the station / furniture panels call it after the UI overhaul.
        // NOTE: A plan made before the items or the building last changed is checked again first.
        public bool TryCommit(ItemPlan plan)
        {
            if (plan is not { Allowed: true })
                return false;

            var build = BuildManager.Instance;
            if (plan.ItemVersion != Items.Version || plan.BuildingVersion != build.Layout.Version)
            {
                plan = Plan(plan.Request);
                if (!plan.Allowed)
                    return false;
            }

            var cost = plan.Check.NetCost;
            switch (cost)
            {
                case > 0 when !build.Wallet.TrySpend(cost):
                    return false;
                case < 0:
                    build.Wallet.Refund(-cost);
                    break;
            }

            Items = plan.Preview;
            switch (plan.Request.Kind)
            {
                case ItemChangeKind.Place:
                    GameEventsRelay.OnItemPlaced.Invoke(plan.Item);
                    break;
                case ItemChangeKind.Move:
                    GameEventsRelay.OnItemMoved.Invoke(plan.Item);
                    foreach (var carried in plan.Carried)
                        GameEventsRelay.OnItemMoved.Invoke(carried);
                    break;
                case ItemChangeKind.RankUp:
                    GameEventsRelay.OnItemRankChanged.Invoke(plan.Item);
                    return true;
                default:
                    GameEventsRelay.OnItemRemoved.Invoke(plan.Item);
                    break;
            }

            // NOTE: A station coming, going or changing rooms can change room states (Hallway ↔ Active).
            if (plan.Item.Data is RoomStationData)
                build.RefreshRoomStates();
            return true;
        }

        public void WriteTo(GameSaveData data) => ItemPersistence.WriteTo(data, Items);
    }
}