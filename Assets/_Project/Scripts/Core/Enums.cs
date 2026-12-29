namespace WanderersGuild
{
    #region Scene Management
    // Logical scene identifiers. Keep mapped to actual scene names in GameConfig.Scenes.
    public enum SceneId
    {
        Bootstrap = 0,
        MainMenu = 1,
        Intro = 2,
        Game = 3
    }
    #endregion
    
    #region Audio
    // Music tracks the MusicPlayer can play (GameConfig › Music › Tracks maps each to a clip).
    public enum MusicTrackId
    {
        None = 0,
        MainMenu = 1,
        Intro = 2,
        Splash = 3, // The studio splash (usually Play Once).
        Day = 4, // The game scene from dawn to dusk.
        Night = 5 // The game scene at night.
    }
    
    // Mixer channels the player controls in Options. Each maps to one exposed mixer parameter.
    public enum AudioChannel
    {
        Master = 0,
        Music = 1,
        Sfx = 2,
        Character = 3
    }
    #endregion
    
    #region UI
    // Which arrow keys move focus in a MenuNavigation (Tab / Shift+Tab always work).
    public enum NavigationAxis
    {
        Vertical = 0,
        Horizontal = 1
    }
    
    // Which way a dropdown's list opens from its field.
    public enum DropdownDirection
    {
        Down = 0,
        Up = 1 // NOTE: For fields near the bottom of a panel (the roster's Room button).
    }
    #endregion
    
    #region Menu
    // Every main-menu button. Each maps to a UXML element and an IMenuCommand.
    public enum MenuAction
    {
        Continue = 0,
        NewGame = 1,
        LoadGame = 2,
        Options = 3,
        Credits = 4,
        QuitGame = 5
    }
    
    // Every panel the main menu can open through MenuPanelHost.
    public enum MenuPanelId
    {
        Credits = 0,
        QuitConfirmation = 1,
        Options = 2,
        LoadGame = 3,
        NewGameSlots = 4,
        Pause = 5,
        RequestBoard = 6,
        Roster = 7,
        Quests = 8,
        ReceptionDesk = 9,
        Applications = 10,
        Recruits = 11,
        Armory = 12,
        Alchemy = 13,
        TutorialPrompt = 14,
        LogBook = 15
    }
    
    // How a ParallaxGroup reacts to the pointer (strength + follow speed set in GameConfig › Parallax).
    public enum ParallaxMotion
    {
        Background = 0,
        Character = 1
    }
    #endregion
    
    #region Settings
    // The Options panel's tabs, in on-screen order.
    public enum SettingsTab
    {
        Audio = 0,
        Display = 1,
        Controls = 2
    }
    
    // Window modes offered in Options. NOTE: The order matches the window-mode cycle labels.
    public enum WindowModeSetting
    {
        Fullscreen = 0,
        Borderless = 1,
        Windowed = 2
    }
    
    // Which tutorial controls card a control appears on (Options › Controls lists them all).
    public enum ControlGroup
    {
        Camera = 0,
        Time = 1,
        Menus = 2,
        Building = 3
    }
    #endregion
    
    #region Guild
    // Guild prestige tiers, lowest first (Systems HLD › Guild Rank).
    public enum GuildRank
    {
        F = 0,
        E = 1,
        D = 2,
        C = 3,
        B = 4,
        A = 5,
        S = 6,
        National = 7
    }

    // Public standing bands; thresholds and colors in GameConfig › Reputation. NOTE: Ordered worst → best.
    public enum ReputationLevel
    {
        Despised = 0,
        Distrusted = 1,
        Neutral = 2,
        Respected = 3,
        Renowned = 4
    }
    
    // What changed reputation (Systems HLD › Reputation sources). For logging and later reactions.
    public enum ReputationSource
    {
        QuestSucceeded = 0,
        FacilityBuilt = 1,
        AdventurerAchievement = 2,
        QuestFailed = 3,
        AdventurerDied = 4,
        RequestExpired = 5,
        AdventurerDismissed = 6,
        AdventurerDeparted = 7,
        RequestDismissed = 8,
        ArmoryRestockFailed = 9,
        QuestRecalled = 10,
        Debug = 99
    }
    
    // Why guild gold moved (Systems HLD › Economy). For logging and later reactions.
    public enum GoldReason
    {
        QuestReward = 0,
        AdventurerPurchase = 1,
        GuildService = 2,
        Construction = 3,
        FacilityUpgrade = 4,
        OperationalCost = 5,
        PromotionFee = 6,
        EquipmentSales = 7,
        ArmoryRestock = 8,
        TavernMeals = 9,
        PotionIngredients = 10,
        Debug = 99
    }
    #endregion
    
    #region Save Slots
    // What a slot holds. NOTE: Empty must stay 0 — default SaveSlotInfo values mean "empty".
    public enum SaveSlotState
    {
        Empty = 0,
        Ready = 1,
        Corrupted = 2 // Header present but unreadable: can't be loaded, can be deleted/overwritten.
    }
    
    // What a SaveSlotPanel instance is for.
    public enum SaveSlotPanelMode
    {
        Load = 0,     // Load or delete a guild.
        NewGame = 1   // Pick a slot for a new guild (used slots ask before overwriting).
    }
    #endregion
    
    #region Saving
    // Why a save happened (drives feedback — exit saves are silent).
    public enum SaveReason
    {
        Manual = 0,
        Autosave = 1,
        Exit = 2
    }
    #endregion
    
    #region Time
    // Simulation speed. NOTE: Order matches the HUD speed buttons.
    public enum GameSpeed
    {
        Paused = 0,
        Normal = 1,
        Fast = 2,
        VeryFast = 3
    }

    public enum Season
    {
        Spring = 0,
        Summer = 1,
        Autumn = 2,
        Winter = 3
    }
    
    // Parts of the in-game day; their start hours are set in GameConfig › Time.
    public enum DayPhase
    {
        Dawn = 0,
        Day = 1,
        Dusk = 2,
        Night = 3
    }
    #endregion
    
    #region Pause Menu
    public enum ExitDestination
    {
        MainMenu = 0,
        Desktop = 1
    }
    #endregion
    
    #region Quests
    // What a request or quest is about. NOTE: Shared with the request database tool.
    public enum QuestCategory
    {
        Combat = 0,
        Exploration = 1,
        Escort = 2,
        Investigation = 3,
        Gathering = 4,
        Diplomacy = 5,
        Dungeon = 6 // NOTE: Never random - comes from in-game events, rank D or higher, stats set per request.
    }

    // Who issued a request (Systems HLD › Request Generation).
    public enum RequestSource
    {
        Kingdom,
        Nobility,
        Merchant,
        Traveler,
        Settlement,
        Organization
    }

    // Why a request left the board.
    public enum RequestEndReason
    {
        Accepted = 0,
        Dismissed = 1,
        Expired = 2
    }
    
    // Where a posted quest is. NOTE: Values are saved.
    public enum QuestState
    {
        Waiting = 0,
        InProgress = 1,
        Ready = 2
    }
    
    // How a quest left the guild's list.
    public enum QuestEndReason
    {
        Succeeded = 0,
        Failed = 1,
        Expired = 2,
        Cancelled = 3,
        Recalled = 4
    }
    #endregion
    
    #region Adventurers
    // The six adventurer stats in display order. NOTE: StatBlock, the studios, and every stat line follow this order.
    public enum StatType
    {
        Strength = 0,
        Agility = 1,
        Vitality = 2,
        Intelligence = 3,
        Faith = 4,
        Charm = 5
    }
    
    // What an adventurer is doing. NOTE: Values are saved; append new ones (OnQuest, Resting…) at the end.
    public enum AdventurerStatus
    {
        Idle = 0,
        SignedUp = 1,
        OnQuest = 2,
        InExam = 3,
        Injured = 4,
        Returning = 5,
        InTrial = 6
    }
    
    // Why an applicant stopped waiting.
    public enum ApplicantEndReason
    {
        Accepted = 0,
        Declined = 1,
        Expired = 2,
        OfficeClosed = 3
    }
    
    // What a roster row flags: ready for a promotion exam, or for a class advancement trial (gold aside).
    public enum RosterReadiness
    {
        None = 0,
        Promotion = 1,
        Advancement = 2
    }
    
    // How the roster list is ordered. NOTE: Values are the sort list's item indices — keep them 0, 1, 2… in order.
    public enum RosterSort
    {
        Rank = 0,
        Level = 1,
        Class = 2,
        Status = 3,
        Name = 4,
        Mood = 5
    }

    // Which adventurers the roster lists (combinable): every ticked flag adds its group. None = everyone ("All").
    [System.Flags]
    public enum RosterFilter
    {
        None = 0,
        Idle = 1,
        Busy = 2,
        Injured = 4,
        Ready = 8
    }
    #endregion
    
    #region Build
    // Which way a module edge runs from its vertex: X = along +x, Z = along +z (grid y = world z).
    public enum EdgeAxis
    {
        X = 0,
        Z = 1
    }

    // What a room can do: Unusable (no door, or not reachable from the guild door), Hallway (reachable, no room station),
    // Active (reachable, has a room station).
    public enum RoomState
    {
        Unusable = 0,
        Hallway = 1,
        Active = 2
    }
    
    // How walls between the camera and a room get out of the way: Lower = cut down to a stub, Fade = dithered see-through
    // Off = always full height
    public enum WallCutawayMode
    {
        Lower = 0,
        Fade = 1,
        Off = 2 
    }
    
    // The build-mode tool in hand (None = build mode open, no toll picked)
    public enum BuildToolKind
    {
        None = 0,
        Wall = 1,
        Door = 2,
        GuildDoor = 3,
        Remove = 4, 
        PlaceItem = 5,
        MoveItem = 6
    }
    
    // Where an item type is put: on a room's floor, or hung on the room side of a wall.
    public enum PlaceableMount
    {
        Floor = 0,
        Wall = 1
    }

    // Where one placed item actually stands — a decoration or light may also go on top of another item. NOTE: Saved.
    public enum ItemSurface
    {
        Floor = 0,
        Wall = 1,
        OnItem = 2
    }

    // The Build Studio tab an item type belongs to.
    public enum PlaceableKind
    {
        RoomStation = 0,
        Furniture = 1,
        Decoration = 2,
        Light = 3
    }

    // What an item change does.
    public enum ItemChangeKind
    {
        Place = 0,
        Move = 1,
        Remove = 2,
        RankUp = 3 // One rank up (cost added to what was paid)
    }
    
    // The kind of room a room station makes. For code and editor tools only — the player never sees it.
    // NOTE: Values are saved in station assets; append new ones at the end.
    public enum RoomType
    {
        None = 0, // Not set (a hallway has no stations; a station left at None is refused).
        Office = 1,
        GuildHall = 2,
        Lodging = 3,
        Tavern = 4,
        Alchemist = 5,
        Infirmary = 6,
        Armory = 7
    }
    #endregion
    
    #region Facilities
    // Where a placed room is. NOTE: Values are saved.
    public enum FacilityState
    {
        Building = 0,
        Complete = 1,
        Upgrading = 2
    }
    
    // Grid facing; order matters — rotating a room adds its rotation steps (N → E → S → W, clockwise from above).
    public enum CardinalDirection
    {
        North = 0,
        East = 1,
        South = 2,
        West = 3
    }
    
    // Where an item is worn. NOTE: Values index the saved equipment ids; append new ones at the end.
    public enum EquipmentSlot
    {
        Weapon = 0,
        Offhand = 1,
        Armor = 2
    }
    
    // What an item is: decides its slot and which classes may use it.
    // NOTE: Saves in assets - append new values, never reorder.
    public enum EquipmentType
    {
        Robes = 0,
        LightArmor = 1,
        MediumArmor = 2,
        HeavyArmor = 3,
        Sword = 4,
        Axe = 5,
        Hammer = 6,
        Staff = 7,
        Mace = 8,
        Bow = 9, // NOTE: Always two-handed.
        Dagger = 10, // NOTE: Never two-handed.
        Shield = 11,
        Talisman = 12
    }
    #endregion
    
    #region Avatars
    // Which row of an avatar sprite sheet to show, relative to the camera. NOTE: Order = sheet rows top → bottom.
    public enum AvatarFacing
    {
        Down = 0,
        Left = 1,
        Right = 2,
        Up = 3
    }
    
    // What an activity spot is for (a marker in a room prefab).
    public enum SpotKind
    {
        Seat = 0,
        Table = 1,
        Counter = 2,
        Bed = 3,
        Waiting = 4,
        Work = 5 // Where a worker stands or sits to work
    }

    // What the schedule wants an avatar doing right now. None = not planned yet (fresh avatar, after a change).
    public enum AvatarActivity
    {
        None = 0,
        Leisure = 1,
        Shop = 2,
        Supper = 3,
        Sleep = 4,
        Rest = 5
    }
    
    // How an avatar is posed (faked from their sheet: sit = cropped + lowered idle, sleep = laid flat.)
    public enum AvatarPose
    {
        Stand = 0,
        Sit = 1,
        Sleep = 2
    }
    
    // When avatars bob while walking (the stand-in until walk animations exist).
    public enum AvatarBobMode
    {
        WithoutWalkFrames = 0, // Only sheets that have just the idle column.
        Always = 1,
        Never = 2
    }
    #endregion
    
    #region Risks
    // How badly an adventurer is hurt. NOTE: Saved by value; append new ones at the end.
    public enum InjurySeverity
    {
        None = 0,
        Light = 1,
        Serious = 2,
        Grave = 3
    }
    #endregion
    
    #region Parties
    // Why a party broke up.
    public enum PartyEndReason
    {
        Death = 0,
        Failures = 1,
        Player = 2,
        Dismissed = 3, // A member was dismissed from the guild.
        Left = 4 // A member quit the guild (too unhappy).
    }
    #endregion
    
    #region Speech
    // What a speech bubble is about. Chatter is resolved when it shows to the activity's own kind (meal, shop, rest, sleep).
    public enum SpeechTopic
    {
        Departing = 0,
        QuestSucceeded = 1,
        QuestFailed = 2,
        CameBack = 3,
        LeveledUp = 4,
        Injured = 5,
        WellFed = 6,
        Chatter = 7,
        MealChatter = 8,
        ShopChatter = 9,
        RestChatter = 10,
        Sleeping = 11,
        HappyChatter = 12, // Chatter from a Happy adventurer (now and then).
        UnhappyChatter = 13, // Chatter from an Unhappy or Miserable adventurer (now and then).
        FedUp = 14 // Said when they're warned they may leave tomorrow.
    }
    #endregion
    
    #region Processions
    // A departing quest party's walk-out: wait for everyone to join → walk to the gathering cells → stand together → file out.
    public enum ProcessionPhase
    {
        Starting = 0,
        Gathering = 1,
        Huddling = 2,
        Filing = 3
    }
    #endregion
    
    #region Tutorial
    // Where the guild is with the start tutorial (saved as done / not done).
    public enum TutorialStage
    {
        Pending = 0, // Not chosen yet — the play / skip prompt is (about to be) up.
        Running = 1, // The guided tutorial is under way.
        Done = 2 // Finished or skipped (and every save from before the tutorial existed).
    }
    
    // What a tutorial step lets build mode do.
    public enum TutorialBuildAccess
    {
        Closed = 0, // Build mode can't be entered.
        Open = 1, // It can be entered and left.
        Kept = 2  // It can't be left (the building steps — 28b-2).
    }
    #endregion
    
    #region Satisfaction
    // How an adventurer feels, from their satisfaction score (thresholds in GameConfig › Satisfaction).
    public enum SatisfactionLevel
    {
        Miserable = 0,
        Unhappy = 1,
        Content = 2,
        Happy = 3
    }

    // Why an adventurer's mood moved: memories (fading) and situations (while they last).
    public enum MoodReason
    {
        NewArrival = 0,
        AteSupper = 1,
        WentHungry = 2,
        QuestSucceeded = 3,
        QuestFailed = 4,
        GoodPay = 5,
        PoorPay = 6,
        Injured = 7,
        InfirmaryCare = 8,
        PromotionPassed = 9,
        ExamFailed = 10,
        ClassAdvanced = 11,
        TrialFailed = 12,
        PartyFormed = 13,
        PartyBrokeUp = 14,
        Recalled = 15,
        LodgingOutside = 50, // Situation.
        OwnBed = 51, // Situation.
        IdleTooLong = 52, // Situation.
        Debug = 99
    }
    #endregion
    
    #region Log Book
    // What a log book entry is about (saved — keep the values).
    public enum LogCategory
    {
        Quest = 0,
        Promotion = 1,
        Advancement = 2,
        Arrival = 3,
        Departure = 4
    }

    // How an entry reads in the log book: plain, good news (green) or bad news (red). Saved — keep the values.
    public enum LogTone
    {
        Normal = 0,
        Good = 1,
        Bad = 2
    }
    #endregion
}