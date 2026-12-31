using System.Reflection;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace WanderersGuild
{
    public static class GameEventsRelay
    {
        #region Scene Management
        // An async scene load began. Arg: target scene.
        public static readonly UnityEvent<SceneId> OnSceneLoadStarted = new();

        // Raised every frame while loading. Arg: normalized progress 0-1.
        public static readonly UnityEvent<float> OnSceneLoadProgress = new();
        
        // The scene is activated (before the fade-in). Arg: loaded scene.
        public static readonly UnityEvent<SceneId> OnSceneLoadCompleted = new();
        
        // The fade-in finished and the loader is idle; the scene is visible and interactive. Arg: scene.
        public static readonly UnityEvent<SceneId> OnSceneTransitionCompleted = new();
        #endregion
        
        #region Bootstrap
        // A boot step is starting. Arg: step name.
        public static readonly UnityEvent<string> OnBootstrapStepStarted = new();
        
        // All boot steps finished; the hand-off to the first scene is next.
        public static readonly UnityEvent OnBootstrapCompleted = new();
        #endregion
        
        #region UI
        // Any pixel button became selected (hover or keyboard). Hook for hover SFX.
        public static readonly UnityEvent OnUIButtonFocused = new();
        
        // Any pixel button was clicked or submitted. Hook for click SFX.
        public static readonly UnityEvent OnUIButtonClicked = new();
        #endregion
        
        #region Main Menu
        // The player pressed any key on the title screen; the camera pan begins.
        public static readonly UnityEvent OnTitleScreenDismissed = new();
        
        // The camera reached the menu background; the menu UI may appear.
        public static readonly UnityEvent OnMainMenuReady = new();
        
        // A menu button became selected (hover or keyboard). Arg: its action. Hook for hover SFX.
        public static readonly UnityEvent<MenuAction> OnMenuButtonFocused = new();
        
        // A menu action was activated. Arg: the action. Hook for click SFX.
        public static readonly UnityEvent<MenuAction> OnMenuActionInvoked = new();
        
        // A menu panel finished opening. Arg: the panel. Hook for panel SFX.
        public static readonly UnityEvent<MenuPanelId> OnMenuPanelOpened = new();
        
        // A menu panel finished closing (menu restored). Arg: the panel.
        public static readonly UnityEvent<MenuPanelId> OnMenuPanelClosed = new();
        #endregion
        
        #region Settings
        // Settings were loaded or restored to defaults in bulk; open views should refresh their values.
        public static readonly UnityEvent OnSettingsApplied = new();
        #endregion
        
        #region Internal
        // NOTE: With domain reload disabled, static events keep stale listeners between play sessions.
        // This clears every UnityEvent declared above automatically, including future ones.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetAllListeners()
        {
            var fields = typeof(GameEventsRelay).GetFields(BindingFlags.Public | BindingFlags.Static);
            foreach (var field in fields)
                if (field.GetValue(null) is UnityEventBase unityEvent)
                    unityEvent.RemoveAllListeners();
        }
        #endregion
        
        #region Save Slots
        // The save slots were re-read (open, delete, scene load); slot lists and menu availability should refresh.
        public static readonly UnityEvent OnSaveSlotsChanged = new();
        #endregion
        
        #region Saving
        // A game save began (not raised for exit saves' feedback purposes — check the reason). Arg: why.
        public static readonly UnityEvent<SaveReason> OnGameSaveStarted = new();
        
        // A game save finished. Args: why, and whether every file was written.
        public static readonly UnityEvent<SaveReason, bool> OnGameSaveCompleted = new();
        #endregion
        
        #region Intro
        // The intro cutscene ended (played through or skipped). Arg: true when skipped.
        public static readonly UnityEvent<bool> OnIntroCutsceneFinished = new();
        #endregion
        
        #region Time
        // One simulation tick passed (one in-game minute). Arg: the new time.
        public static readonly UnityEvent<GameDateTime> OnTimeTick = new();

        // A new in-game hour began. Arg: the new time.
        public static readonly UnityEvent<GameDateTime> OnHourStarted = new();

        // A new in-game day began (00:00). Not raised when a game loads. Hook for the daily autosave.
        public static readonly UnityEvent<GameDateTime> OnDayStarted = new();

        // A new month began. Arg: the new time.
        public static readonly UnityEvent<GameDateTime> OnMonthStarted = new();

        // A new season began. Arg: the season.
        public static readonly UnityEvent<Season> OnSeasonStarted = new();

        // A new year began. Arg: the new time.
        public static readonly UnityEvent<GameDateTime> OnYearStarted = new();

        // The day phase changed (also raised once when the game scene starts). Arg: the phase.
        public static readonly UnityEvent<DayPhase> OnDayPhaseChanged = new();

        // The simulation speed changed (Paused included). Arg: the speed.
        public static readonly UnityEvent<GameSpeed> OnGameSpeedChanged = new();
        #endregion
        
        #region World
        // The world render texture was recreated at a new size (window/UI-scale change). Arg: the new size.
        public static readonly UnityEvent<Vector2Int> OnWorldViewResized = new();

        // Daylight changed (once per in-game minute). Arg: 0 = deepest night … 1 = brightest noon.
        public static readonly UnityEvent<float> OnDaylightChanged = new();
        
        // The player moved the camera (keys or a drag) this frame.
        public static readonly UnityEvent OnCameraPannedByPlayer = new();

        // The player zoomed the camera one step.
        public static readonly UnityEvent OnCameraZoomedByPlayer = new();
        #endregion
        
        #region Guild
        // Guild gold changed. Args: new total, applied change (0 = initial value on scene start).
        public static readonly UnityEvent<long, long> OnGoldChanged = new();

        // Reputation changed. Args: new value, applied change (0 = initial value on scene start).
        public static readonly UnityEvent<int, int> OnReputationChanged = new();

        // The reputation level changed (also raised once on scene start). Arg: the level.
        public static readonly UnityEvent<ReputationLevel> OnReputationLevelChanged = new();

        // Rank points changed. Args: current rank, progress toward the next rank (0–1; 1 at the highest rank).
        public static readonly UnityEvent<GuildRank, float> OnRankProgressChanged = new();

        // The guild reached a new rank (once per rank, in order). Not raised on load. Arg: the new rank.
        public static readonly UnityEvent<GuildRank> OnGuildRankUp = new();
        #endregion
        
        #region Quests
        // A request was posted to the board (dawn batch or starting batch). Arg: the request.
        public static readonly UnityEvent<ActiveRequest> OnRequestAdded = new();
        
        // A batch of new requests reached the board (dawn, the starting batch, the batch after the tutorial). Arg: how many.
        public static readonly UnityEvent<int> OnRequestsArrived = new();

        // A request left the board. Args: the request, and why (accepted, dismissed, expired).
        public static readonly UnityEvent<ActiveRequest, RequestEndReason> OnRequestRemoved = new();
        
        // A request was viewed for the first time (its NEW tag cleared). Arg: the request.
        public static readonly UnityEvent<ActiveRequest> OnRequestSeen = new();

        // A request was turned into a posted quest. Arg: the quest.
        public static readonly UnityEvent<Quest> OnQuestPosted = new();

        // A quest changed: an adventurer signed up, or the party departed. Arg: the quest.
        public static readonly UnityEvent<Quest> OnQuestUpdated = new();

        // A quest left the list. Args: the quest, and why (succeeded, failed — only once its deadline has passed — expired,
        // canceled, recalled).
        public static readonly UnityEvent<Quest, QuestEndReason> OnQuestEnded = new();

        // A party failed a quest whose deadline hasn't passed: it's back on the board (waiting, no members). Args: the quest, and
        // the ids of the party that failed. Raised after the outcome's injuries/deaths, and after they were released.
        public static readonly UnityEvent<Quest, int[]> OnQuestAttemptFailed = new();
        
        // A quest's party filled and is waiting for the player's approval. Arg: the quest.
        public static readonly UnityEvent<Quest> OnQuestPartyReady = new();
        
        // The board's contents changed (a quest posted or ended, or quests loaded). The world board's papers follow it.
        public static readonly UnityEvent OnQuestBoardChanged = new();
        #endregion
        
        #region Adventurers
        // New adventurers came to the guild (the dawn roll). Args: how many, and whether they wait at the office as applicants.
        public static readonly UnityEvent<int, bool> OnAdventurersArrived = new();
        
        // An adventurer joined the guild (arrival or starting adventurer). Arg: the adventurer.
        public static readonly UnityEvent<Adventurer> OnAdventurerJoined = new();

        // An adventurer reached a new level (once per level gained). Arg: the adventurer (Level is the new level).
        public static readonly UnityEvent<Adventurer> OnAdventurerLeveledUp = new();
        
        // An adventurer's status or wealth changed (sign-up, departure, return, reward). Arg: the adventurer.
        public static readonly UnityEvent<Adventurer> OnAdventurerChanged = new();
        
        // An adventurer left for a promotion exam. Args: the adventurer, the rank they're testing for.
        public static readonly UnityEvent<Adventurer, GuildRank> OnPromotionExamStarted = new();

        // A promotion exam ended. Args: the adventurer, the rank tested for, whether they passed.
        public static readonly UnityEvent<Adventurer, GuildRank, bool> OnPromotionExamEnded = new();
        
        // An adventurer left the guild (dismissed, died, departed — raised by those systems when they exist).
        // Arg: the adventurer.
        public static readonly UnityEvent<Adventurer> OnAdventurerLeft = new();
        
        // The guild's adventurer capacity changed (a room with beds finished or was demolished). Arg: new capacity.
        public static readonly UnityEvent<int> OnAdventurerCapacityChanged = new();
        
        // An applicant arrived at the Guild Master's Office. Arg: the applicant (an adventurer not in the roster).
        public static readonly UnityEvent<Applicant> OnApplicantArrived = new();

        // An applicant stopped waiting. Args: the applicant, and why (accepted, declined, expired, office closed).
        public static readonly UnityEvent<Applicant, ApplicantEndReason> OnApplicantLeft = new();
        
        // An adventurer was dismissed (raised just before they leave the roster). Args: them, the reputation it cost.
        public static readonly UnityEvent<Adventurer, int> OnAdventurerDismissed = new();
        
        // An advanced class became available to arrivals (someone advanced into it). Arg: the class.
        public static readonly UnityEvent<ClassData> OnClassUnlocked = new();
        #endregion
        
        #region Build
        // A room part was placed (each part a change adds, after the change). Arg: the part.
        public static readonly UnityEvent<PlacedRoomPart> OnRoomPartPlaced = new();

        // A room part was removed or replaced (after the change). Arg: the part that went.
        public static readonly UnityEvent<PlacedRoomPart> OnRoomPartRemoved = new();

        // The rooms were worked out again (after every layout change and on load). Arg: the new map.
        public static readonly UnityEvent<RoomMap> OnRoomsChanged = new();
        
        // The guild door was built for the first time (objectives; adventurers start coming). Arg: the guild door.
        public static readonly UnityEvent<PlacedRoomPart> OnGuildDoorBuilt = new();
        
        // The build tool in hand changed (None when backing out or leaving build mode). Arg: the new tool.
        public static readonly UnityEvent<BuildToolKind> OnBuildToolChanged = new();
        
        // An item (room station, furniture, decoration, light) was placed. Arg: the item.
        public static readonly UnityEvent<PlacedItem> OnItemPlaced = new();

        // An item was moved (same id, new place). Arg: the item as it stands now.
        public static readonly UnityEvent<PlacedItem> OnItemMoved = new();
        
        // An item (room station, furniture) ranked up. Arg: the item as it stands now.
        public static readonly UnityEvent<PlacedItem> OnItemRankChanged = new();

        // An item was removed. Arg: the item that went.
        public static readonly UnityEvent<PlacedItem> OnItemRemoved = new();
        #endregion

        #region Facilities
        // A room was placed (construction started; the Guild Hall arrives already complete). Arg: the room.
        public static readonly UnityEvent<PlacedFacility> OnFacilityPlaced = new();

        // A construction or upgrade finished — the room now works at its new level. Arg: the room.
        public static readonly UnityEvent<PlacedFacility> OnFacilityCompleted = new();

        // An upgrade started. Arg: the room.
        public static readonly UnityEvent<PlacedFacility> OnFacilityUpgradeStarted = new();

        // A room was demolished. Arg: the room (no longer in the guild).
        public static readonly UnityEvent<PlacedFacility> OnFacilityRemoved = new();
        
        // Build mode opened (true) or closed (false).
        public static readonly UnityEvent<bool> OnBuildModeChanged = new();
        
        // An adventurer bought an item at the armory. Args: the adventurer, the item.
        public static readonly UnityEvent<Adventurer, EquipmentData> OnEquipmentBought = new();

        // A morning's armory shopping finished. Args: items sold, the guild's net gold from it.
        public static readonly UnityEvent<int, long> OnArmorySalesCompleted = new();
        
        // The dawn restock ran. Args: units bought, gold spent, units that were missing before it.
        public static readonly UnityEvent<int, long, int> OnArmoryRestocked = new();

        // The armory's stock changed (a sale, a restocking, the armory removed).
        public static readonly UnityEvent OnArmoryStockChanged = new();
        
        // Supper was served. Args: adventurers who ate, adventurers who couldn't pay, gold the guild took.
        public static readonly UnityEvent<int, int, long> OnSupperServed = new();
        
        // A party refused its potion at approval (the share would fall below a member's expectation) and left
        // without it (it stays in stock). Args: the quest, the first member who refused.
        public static readonly UnityEvent<Quest, Adventurer> OnPotionsRefused = new();

        // Morning brew time with free stock slots — the brewing screen answers it (23b). Arg: free slots.
        public static readonly UnityEvent<int> OnBrewPromptRequested = new();

        // Potions were brewed. Args: how many, gold spent.
        public static readonly UnityEvent<int, long> OnPotionsBrewed = new();

        // The potion stock changed (brewed, used, cleared).
        public static readonly UnityEvent OnPotionStockChanged = new();
        
        // Supper for one adventurer at the guild (only with a tavern). Args: them, whether they ate (false = couldn't pay).
        public static readonly UnityEvent<Adventurer, bool> OnSupperOutcome = new();
        #endregion
        
        #region Avatars
        // An adventurer's avatar was clicked: show their floating card. Arg: the adventurer id.
        public static readonly UnityEvent<int> OnAdventurerCardRequested = new();
        
        // A spot someone held (walking to it or at it) went away — its item was moved, ranked up or removed. Their avatar
        // plans again. Raised from ActivitySpotRegistry (inside the model's OnDisable — listeners only mark).
        public static readonly UnityEvent<int> OnActivitySpotLost = new();
        #endregion
        
        #region Navigation
        // The avatars' nav grid was rebuilt after the rooms changed (avatars re-check their routes — 3f).
        public static readonly UnityEvent OnNavigationRebuilt = new();
        #endregion
        
        #region Risks
        // A quest was rolled (before its members are released). Args: quest, members, success, party power ÷ difficulty.
        public static readonly UnityEvent<Quest, List<Adventurer>, bool, float> OnQuestOutcome = new();

        // An adventurer was injured. Args: adventurer, severity, recovery days.
        public static readonly UnityEvent<Adventurer, InjurySeverity, int> OnAdventurerInjured = new();

        // An injured adventurer recovered.
        public static readonly UnityEvent<Adventurer> OnAdventurerRecovered = new();

        // An adventurer died on a quest (already removed from the roster). Args: adventurer, quest.
        public static readonly UnityEvent<Adventurer, Quest> OnAdventurerDied = new();
        #endregion
        
        #region Parties
        public static readonly UnityEvent<GuildParty> OnPartyFormed = new();
        
        // Teamwork or record changed.
        public static readonly UnityEvent<GuildParty> OnPartyChanged = new();
        
        public static readonly UnityEvent<GuildParty, PartyEndReason> OnPartyDisbanded = new();
        #endregion
        
        #region Lodging
        // An adventurer's lodging changed. Args: adventurer, room id (0 = outside), whether they moved in from outside.
        public static readonly UnityEvent<Adventurer, int, bool> OnLodgingChanged = new();

        // Finished starter bedrooms changed. Args: finished, total wanted.
        public static readonly UnityEvent<int, int> OnStarterLodgingsChanged = new();
        
        // A bedroom was clicked in the world: show its room card. Arg: the room id.
        public static readonly UnityEvent<int> OnRoomCardRequested = new();
        
        // A new member joined with no room (after the tutorial, rooms are the player's choice). Arg: the adventurer.
        public static readonly UnityEvent<Adventurer> OnAdventurerNeedsRoom = new();
        
        // A member got a bed (bedId = its item id; 0 = they lost theirs and none was free). Raised by BedManager.
        public static readonly UnityEvent<Adventurer, int> OnBedChanged = new(); 
        #endregion
        
        #region Recall
        // A recalled adventurer arrived back at the guild (now Idle).
        public static readonly UnityEvent<Adventurer> OnAdventurerReturned = new();
        #endregion
        
        #region Advancement
        // An adventurer passed a class trial. Args: adventurer, old class, new class.
        public static readonly UnityEvent<Adventurer, ClassData, ClassData> OnClassAdvanced = new();

        // An adventurer failed a class trial. Args: adventurer, the class they tried for.
        public static readonly UnityEvent<Adventurer, ClassData> OnClassTrialFailed = new();
        
        // An adventurer started a class trial. Args: adventurer, the class they're trying for.
        public static readonly UnityEvent<Adventurer, ClassData> OnClassTrialStarted = new();
        #endregion
        
        #region Tutorial
        // The player chose to play the guided start tutorial.
        public static readonly UnityEvent OnTutorialStarted = new();

        // The start tutorial is over. Arg: true if it was skipped (the start state was built instead).
        public static readonly UnityEvent<bool> OnTutorialCompleted = new();
        
        // The room guides' goal line changed. Arg: the line, or null when no guide is active.
        public static readonly UnityEvent<string> OnRoomGuideGoalChanged = new();

        // A room guide has something to say (its room can be built, or was built). Args: title, message.
        public static readonly UnityEvent<string, string> OnRoomGuideMessage = new();
        #endregion
        
        #region Satisfaction
        // An adventurer's satisfaction level changed. Args: them, the new level.
        public static readonly UnityEvent<Adventurer, SatisfactionLevel> OnMoodChanged = new();

        // A Miserable adventurer will leave at the next dawn unless their mood lifts. Arg: them.
        public static readonly UnityEvent<Adventurer> OnAdventurerLeavingSoon = new();

        // An adventurer quit over their mood (raised just before they leave the roster). Args: them, the reputation it cost.
        public static readonly UnityEvent<Adventurer, int> OnAdventurerQuit = new();
        #endregion
        
        #region Log Book
        // A line was written to the office log book. Arg: the entry.
        public static readonly UnityEvent<LogEntry> OnLogEntryAdded = new();
        #endregion
    }
}