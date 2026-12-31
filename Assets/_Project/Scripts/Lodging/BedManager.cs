// Game-scene owner of beds: gives each member a free bed automatically (the oldest first), keeps it theirs through moves and
// rank-ups, refuses removing a taken bed, and saves who sleep where.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Restores in Start, after AdventurerManager (roster) and ItemManager
    // (items) have loaded in their Awakes; joins before then are caught by Start's housing pass. Order −20: beds are known
    // before AvatarManager's Start decides who is at the guild tonight. A member without a bed (only after a save lost one)
    // lodges outside — away at night — until one is free. No switching beds for now.
    [DefaultExecutionOrder(-20)]
    public class BedManager : Singleton<BedManager>, ISaveContributor
    {
        private readonly BedAssignments _assignments = new();
        private TakenBedRule _rule;
        private IReadOnlyList<SavedBed> _pending;
        private bool _isReady;

        // Every bed in the guild (lodging stations) — the roster's capacity from 3f-2b.
        public int BedCount => ItemManager.HasInstance ? GuildBeds.Count(ItemManager.Instance.Items) : 0;
        public int FreeBeds => Mathf.Max(0, BedCount - _assignments.Count);
        public bool HasVacancy => FreeBeds > 0;

        // Their bed's item id (0 = none).
        public int BedOf(int adventurerId) => _assignments.BedOf(adventurerId);
        public bool HasBed(int adventurerId) => _assignments.BedOf(adventurerId) != 0;

        // The card's / roster's bed line: "No bed", or empty when they have one (it's outlined while their card is open).
        public string LineFor(int adventurerId) => HasBed(adventurerId) ? string.Empty : "No bed";

        protected override void OnSingletonAwake()
        {
            var data = SaveGameService.HasInstance ? SaveGameService.Instance.LoadedData : null;
            _pending = data?.Beds;
        }

        private void OnEnable()
        {
            GameEventsRelay.OnAdventurerJoined.AddListener(OnJoined);
            GameEventsRelay.OnAdventurerLeft.AddListener(OnLeft);
            GameEventsRelay.OnItemPlaced.AddListener(OnItemPlaced);
            GameEventsRelay.OnItemRemoved.AddListener(OnItemRemoved);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnAdventurerJoined.RemoveListener(OnJoined);
            GameEventsRelay.OnAdventurerLeft.RemoveListener(OnLeft);
            GameEventsRelay.OnItemPlaced.RemoveListener(OnItemPlaced);
            GameEventsRelay.OnItemRemoved.RemoveListener(OnItemRemoved);
        }

        private void Start()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Register(this);
            if (!ItemManager.HasInstance || !AdventurerManager.HasInstance)
            {
                Debug.LogError("[BedManager] Needs an ItemManager and an AdventurerManager in the scene.", this);
                return;
            }

            _rule = new TakenBedRule(SleeperName);
            ItemManager.Instance.AddValidator(_rule);
            Restore();
            _isReady = true;
            HouseEveryone();
            RefreshCapacity();
        }

        protected override void OnDestroy()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Unregister(this);
            if (_rule != null && ItemManager.HasInstance)
                ItemManager.Instance.RemoveValidator(_rule);
            base.OnDestroy();
        }

        public void WriteTo(GameSaveData data) => data.SetBeds(_assignments.ToSaved());

        // ---------- Events ----------

        private void OnJoined(Adventurer adventurer)
        {
            if (_isReady)
                House(adventurer);
        }

        // NOTE: Their bed frees up — anyone still without one gets it.
        private void OnLeft(Adventurer adventurer)
        {
            if (_isReady && _assignments.Release(adventurer.Id))
                HouseEveryone();
        }

        private void OnItemPlaced(PlacedItem item)
        {
            if (!_isReady || !GuildBeds.IsBed(item))
                return;
            HouseEveryone();
            RefreshCapacity();
        }

        // NOTE: TakenBedRule keeps a taken bed from being removed; this only catches a bed gone some other way (debug tools).
        // Its sleeper gets another bed, or none (then they lodge outside — told through OnBedChanged with 0).
        private void OnItemRemoved(PlacedItem item)
        {
            if (!_isReady || !GuildBeds.IsBed(item))
                return;

            var sleeper = Find(_assignments.ReleaseBed(item.Id));
            if (sleeper != null)
            {
                House(sleeper);
                if (!HasBed(sleeper.Id))
                    GameEventsRelay.OnBedChanged.Invoke(sleeper, 0);
            }
            RefreshCapacity();
        }

        // ---------- Housing ----------

        private void House(Adventurer adventurer)
        {
            if (adventurer == null || HasBed(adventurer.Id))
                return;
            if (!GuildBeds.TryFree(ItemManager.Instance.Items, _assignments, out var bedId))
                return;

            _assignments.Assign(adventurer.Id, bedId);
            GameEventsRelay.OnBedChanged.Invoke(adventurer, bedId);
        }

        // NOTE: In roster order (who joined first), until the free beds run out.
        private void HouseEveryone()
        {
            foreach (var adventurer in AdventurerManager.Instance.Adventurers)
            {
                if (FreeBeds <= 0)
                    return;
                House(adventurer);
            }
        }

        // NOTE: Saved pairs whose adventurer or bed is gone, or that clash with one already restored, are dropped (re-housed
        // in Start). No events — avatars appear later and read BedOf.
        private void Restore()
        {
            if (_pending == null)
                return;

            var items = ItemManager.Instance.Items;
            foreach (var saved in _pending)
            {
                if (Find(saved.AdventurerId) == null || !GuildBeds.IsBed(items, saved.BedId))
                    continue;
                if (_assignments.IsTaken(saved.BedId) || HasBed(saved.AdventurerId))
                    continue;
                _assignments.Assign(saved.AdventurerId, saved.BedId);
            }
            _pending = null;
        }

        // For TakenBedRule: who sleeps in this bed (their given name), or null when it's free.
        private string SleeperName(int bedId)
        {
            var sleeperId = _assignments.SleeperOf(bedId);
            if (sleeperId == 0)
                return null;
            var sleeper = Find(sleeperId);
            return sleeper != null ? AdventurerFormatter.GivenName(sleeper.Name) : "Someone";
        }

        private static Adventurer Find(int adventurerId) =>
            adventurerId != 0 && AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(adventurerId) : null;

        private static void RefreshCapacity()
        {
            if (AdventurerManager.HasInstance)
                AdventurerManager.Instance.RefreshCapacity();
        }
    }
}