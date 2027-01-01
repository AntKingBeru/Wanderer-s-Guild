// The full game state written to a slot's game.json; each system fills its part through ISaveContributor.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [Serializable]
    public class GameSaveData
    {
        // NOTE: v18 = the build system (room parts, items) — older saves aren't supported.
        // v19 - removed old facility system-related variables and methods
        public const int CurrentVersion = 19;
        public const int MinimumCompatibleVersion = 19;

        // NOTE: Generous upper bound (~114 years) — anything above means a corrupted file.
        private const double MaxPlayTimeSeconds = 3.6e9;

        [SerializeField] private int version = CurrentVersion;
        [SerializeField] private long totalMinutes;
        [SerializeField] private double playTimeSeconds;

        [SerializeField] private long gold;
        [SerializeField] private int reputation;
        [SerializeField] private long rankPoints;
        [SerializeField] private GuildRank rank;

        [SerializeField] private List<SavedRequest> requests = new();
        [SerializeField] private int nextRequestId = 1;
        [SerializeField] private bool requestsInitialized;

        [SerializeField] private List<SavedAdventurer> adventurers = new();
        [SerializeField] private int nextAdventurerId = 1;

        [SerializeField] private List<SavedQuest> quests = new();
        [SerializeField] private int nextQuestId = 1;
        
        [SerializeField] private List<SavedRoomPart> roomParts = new();
        [SerializeField] private int nextRoomPartId = 1;
        [SerializeField] private List<SavedRoomAnchor> roomAnchors = new();
        [SerializeField] private int nextRoomId = 1;
        [SerializeField] private List<Vector2Int> homeModules = new();
        [SerializeField] private List<SavedItem> items = new();
        [SerializeField] private int nextItemId = 1;

        [SerializeField] private List<SavedApplicant> applicants = new();
        
        [SerializeField] private List<SavedParty> parties = new();
        [SerializeField] private List<SavedLineup> partyLineups = new();
        [SerializeField] private int nextPartyId = 1;
        
        [SerializeField] private List<SavedBed> beds = new();
        
        [SerializeField] private string[] unlockedClassIds = Array.Empty<string>();
        
        [SerializeField] private List<SavedMood> moods = new();
        [SerializeField] private List<LogEntry> logEntries = new();

        public int Version => version;

        // True when this data carries the guild state (v2+); older saves start the guild from defaults.
        public bool HasGuildState => version >= 2;

        // In-game time (minutes since Year 1, Month 1, Day 1, 00:00). Written by TimeManager.
        public long TotalMinutes
        {
            get => totalMinutes;
            set => totalMinutes = Math.Max(0L, value);
        }

        // Real seconds played. Written by PlayTimeTracker.
        public double PlayTimeSeconds
        {
            get => playTimeSeconds;
            set => playTimeSeconds = Math.Clamp(value, 0d, MaxPlayTimeSeconds);
        }

        // Guild gold (never negative). Written by GuildManager.
        public long Gold
        {
            get => gold;
            set => gold = Math.Max(0L, value);
        }

        // Guild reputation. Written by GuildManager (clamped there to the configured range).
        public int Reputation
        {
            get => reputation;
            set => reputation = value;
        }

        // Cumulative rank points. Written by GuildManager.
        public long RankPoints
        {
            get => rankPoints;
            set => rankPoints = Math.Max(0L, value);
        }

        // Guild rank (also shown in the slot header). Written by GuildManager.
        public GuildRank Rank
        {
            get => rank;
            set => rank = value;
        }

        // Open requests on the board. Written by RequestManager.
        public IReadOnlyList<SavedRequest> Requests => requests ?? (IReadOnlyList<SavedRequest>)Array.Empty<SavedRequest>();

        public void SetRequests(IEnumerable<SavedRequest> saveItems) => requests = saveItems != null ? new List<SavedRequest>(saveItems) : new List<SavedRequest>();

        // Next request instance id (keeps ids unique across saves). Written by RequestManager.
        public int NextRequestId
        {
            get => nextRequestId;
            set => nextRequestId = Math.Max(1, value);
        }

        // True once the new guild's starting batch has been posted. Written by RequestManager.
        public bool RequestsInitialized
        {
            get => requestsInitialized;
            set => requestsInitialized = value;
        }

        // The roster. Written by AdventurerManager.
        public IReadOnlyList<SavedAdventurer> Adventurers => adventurers ?? (IReadOnlyList<SavedAdventurer>)Array.Empty<SavedAdventurer>();

        public void SetAdventurers(IEnumerable<SavedAdventurer> saveItems) =>
            adventurers = saveItems != null ? new List<SavedAdventurer>(saveItems) : new List<SavedAdventurer>();

        // Next adventurer id — shared with applicants (keeps ids unique across saves). Written by AdventurerManager.
        public int NextAdventurerId
        {
            get => nextAdventurerId;
            set => nextAdventurerId = Math.Max(1, value);
        }

        // Posted quests (waiting, ready or in progress). Written by QuestManager.
        public IReadOnlyList<SavedQuest> Quests => quests ?? (IReadOnlyList<SavedQuest>)Array.Empty<SavedQuest>();

        public void SetQuests(IEnumerable<SavedQuest> saveItems) => quests = saveItems != null ? new List<SavedQuest>(saveItems) : new List<SavedQuest>();

        // Next quest id (keeps ids unique across saves). Written by QuestManager.
        public int NextQuestId
        {
            get => nextQuestId;
            set => nextQuestId = Math.Max(1, value);
        }
        
        // The building's room parts. Written by BuildManager.
        public IReadOnlyList<SavedRoomPart> RoomParts => roomParts ?? (IReadOnlyList<SavedRoomPart>)Array.Empty<SavedRoomPart>();

        public void SetRoomParts(IEnumerable<SavedRoomPart> saveItems) =>
            roomParts = saveItems != null ? new List<SavedRoomPart>(saveItems) : new List<SavedRoomPart>();

        // Next room part id (removed parts' ids are never reused). Written by BuildManager.
        public int NextRoomPartId
        {
            get => nextRoomPartId;
            set => nextRoomPartId = Math.Max(1, value);
        }

        // One module per room with its id, so room ids survive a reload. Written by BuildManager.
        public IReadOnlyList<SavedRoomAnchor> RoomAnchors => roomAnchors ?? (IReadOnlyList<SavedRoomAnchor>)Array.Empty<SavedRoomAnchor>();

        public void SetRoomAnchors(IEnumerable<SavedRoomAnchor> saveItems) =>
            roomAnchors = saveItems != null ? new List<SavedRoomAnchor>(saveItems) : new List<SavedRoomAnchor>();

        // Next room id. Written by BuildManager.
        public int NextRoomId
        {
            get => nextRoomId;
            set => nextRoomId = Math.Max(1, value);
        }
        
        // One module per starting room (home rooms, usable before the guild door exists). Written by BuildManager.
        public IReadOnlyList<Vector2Int> HomeModules => homeModules ?? (IReadOnlyList<Vector2Int>)Array.Empty<Vector2Int>();

        public void SetHomeModules(IEnumerable<Vector2Int> saveItems) =>
            homeModules = saveItems != null ? new List<Vector2Int>(saveItems) : new List<Vector2Int>();
        
        // The guild's items (room stations, furniture, decorations, lights). Written by ItemManager.
        public IReadOnlyList<SavedItem> Items => items ?? (IReadOnlyList<SavedItem>)Array.Empty<SavedItem>();

        public void SetItems(IEnumerable<SavedItem> list) =>
            items = list != null ? new List<SavedItem>(list) : new List<SavedItem>();

        // Next item id (removed items' ids are never reused). Written by ItemManager.
        public int NextItemId
        {
            get => nextItemId;
            set => nextItemId = Math.Max(1, value);
        }

        // Applicants waiting to be accepted. Written by RecruitmentManager.
        public IReadOnlyList<SavedApplicant> Applicants => applicants ?? (IReadOnlyList<SavedApplicant>)Array.Empty<SavedApplicant>();

        public void SetApplicants(IEnumerable<SavedApplicant> saveItems) =>
            applicants = saveItems != null ? new List<SavedApplicant>(saveItems) : new List<SavedApplicant>();
        
        // Permanent parties and the groups bonding toward one. Written by PartyManager.
        public IReadOnlyList<SavedParty> Parties => parties ?? (IReadOnlyList<SavedParty>)Array.Empty<SavedParty>();
        public IReadOnlyList<SavedLineup> PartyLineups => partyLineups ?? (IReadOnlyList<SavedLineup>)Array.Empty<SavedLineup>();
        
        public void SetParties(IEnumerable<SavedParty> saveItems, IEnumerable<SavedLineup> lineups)
        {
            parties = saveItems != null ? new List<SavedParty>(saveItems) : new List<SavedParty>();
            partyLineups = lineups != null ? new List<SavedLineup>(lineups) : new List<SavedLineup>();
        }

        public int NextPartyId
        {
            get => nextPartyId;
            set => nextPartyId = Math.Max(1, value);
        }
        
        // Who sleeps in which bed (bed = a lodging station's item id). Written by BedManager.
        public IReadOnlyList<SavedBed> Beds => beds ?? (IReadOnlyList<SavedBed>)Array.Empty<SavedBed>();
        
        public void SetBeds(IEnumerable<SavedBed> saveItems) =>
            beds = saveItems != null ? new List<SavedBed>(saveItems) : new List<SavedBed>();
        
        // Advanced classes someone has advanced into (they may now arrive). Written by AdvancementManager.
        public IReadOnlyList<string> UnlockedClassIds => unlockedClassIds ?? Array.Empty<string>();
        
        public void SetUnlockedClasses(IEnumerable<string> ids) =>
            unlockedClassIds = ids != null ? new List<string>(ids).ToArray() : Array.Empty<string>();
        
        // Each member's satisfaction memories and dawn counters. Written by SatisfactionManager (empty before v14 — everyone
        // starts fresh on load).
        public IReadOnlyList<SavedMood> Moods => moods ?? (IReadOnlyList<SavedMood>)Array.Empty<SavedMood>();

        public void SetMoods(IEnumerable<SavedMood> saveItems) =>
            moods = saveItems != null ? new List<SavedMood>(saveItems) : new List<SavedMood>();
        
        // The office log book, oldest first. Written by GuildLog. NOTE: Older saves have none (an empty log).
        public IReadOnlyList<LogEntry> LogEntries => logEntries ?? (IReadOnlyList<LogEntry>)Array.Empty<LogEntry>();

        public void SetLogEntries(IEnumerable<LogEntry> saveItems) =>
            logEntries = saveItems != null ? new List<LogEntry>(saveItems) : new List<LogEntry>();

        public bool IsValid =>
            version is >= MinimumCompatibleVersion and <= CurrentVersion &&
            totalMinutes >= 0 &&
            playTimeSeconds is >= 0d and <= MaxPlayTimeSeconds &&
            gold >= 0 && rankPoints >= 0 &&
            Enum.IsDefined(typeof(GuildRank), rank);

        // A deep copy marked as the current version — the starting point of every save, so a system that's
        // absent this session keeps its last saved values instead of being written as defaults.
        public GameSaveData CloneAsCurrent()
        {
            var copy = JsonUtility.FromJson<GameSaveData>(JsonUtility.ToJson(this));
            copy.version = CurrentVersion;
            return copy;
        }
    }
}