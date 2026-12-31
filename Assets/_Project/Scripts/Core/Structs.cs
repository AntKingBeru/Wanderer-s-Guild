using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Scene Management
    // Maps a logical SceneId to the scene name listed in the Build Profile.
    [Serializable]
    public struct SceneEntry
    {
        [SerializeField] private SceneId id;
        [SerializeField] private string sceneName;

        public SceneEntry(SceneId id, string sceneName)
        {
            this.id = id;
            this.sceneName = sceneName;
        }
        
        public SceneId Id => id;
        public string SceneName => sceneName;
    }
    #endregion
    
    #region Bootstrap
    // One studio splash slide: what to show and its fade timings (seconds), unscaled).
    [Serializable]
    public struct SplashSlide
    {
        [Tooltip("Logo to display. Leave empty to show the placeholder text instead.")]
        [SerializeField] private Sprite logo;
        [SerializeField] private string placeholderText;
        [SerializeField, Min(0f)] private float delayBefore;
        [SerializeField, Min(0f)] private float fadeInDuration;
        [SerializeField, Min(0f)] private float holdDuration;
        [SerializeField, Min(0f)] private float fadeOutDuration;
        
        public SplashSlide(string placeholderText, float delayBefore, float fadeInDuration, float holdDuration, float fadeOutDuration)
        {
            logo = null;
            this.placeholderText = placeholderText;
            this.delayBefore = delayBefore;
            this.fadeInDuration = fadeInDuration;
            this.holdDuration = holdDuration;
            this.fadeOutDuration = fadeOutDuration;
        }

        public Sprite Logo => logo;
        public string PlaceholderText => placeholderText;
        public float DelayBefore => delayBefore;
        public float FadeInDuration => fadeInDuration;
        public float HoldDuration => holdDuration;
        public float FadeOutDuration => fadeOutDuration;
    }
    #endregion
    
    #region Audio
    // Maps a MusicTrackId to its clip, a per-track loudness balance, and whether it loops.
    [Serializable]
    public struct MusicTrackEntry
    {
        [SerializeField] private MusicTrackId id;
        [Tooltip("Leave empty until the track exists; the game stays silent for this id.")]
        [SerializeField] private AudioClip clip;
        [Tooltip("Per-track loudness balance (0–1), applied before the mixer.")]
        [SerializeField, Range(0f, 1f)] private float volume;
        [Tooltip("Play the clip once instead of looping (e.g. the splash).")]
        [SerializeField] private bool playOnce; // NOTE: false = loop, so entries saved before this field existed keep looping.

        public MusicTrackEntry(MusicTrackId id, float volume, bool playOnce = false)
        {
            this.id = id;
            clip = null;
            this.volume = volume;
            this.playOnce = playOnce;
        }

        public MusicTrackId Id => id;
        public AudioClip Clip => clip;
        public float Volume => volume;
        public bool PlayOnce => playOnce;
    }
    
    // A UI sound: an optional clip plus its playback volume. A missing clip simply plays nothing.
    [Serializable]
    public struct UISoundClip
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume;

        public UISoundClip(float volume)
        {
            clip = null;
            this.volume = volume;
        }

        public AudioClip Clip => clip;
        public float Volume => volume;
    }
    #endregion
    
    #region MainMenu
    // One frame of a pixel-step animation: a whole-pixel offset from rest, shown for a duration (seconds).
    [Serializable]
    public struct PixelStep
    {
        [SerializeField] private Vector2Int offset;
        [SerializeField, Min(0.01f)] private float duration;

        public PixelStep(Vector2Int offset, float duration)
        {
            this.offset = offset;
            this.duration = duration;
        }

        public Vector2Int Offset => offset;
        public float Duration => duration;
    }
    #endregion
    
    #region Credits
    // One credits block: a heading (e.g. "Programming") and the names listed under it.
    [Serializable]
    public struct CreditsSection
    {
        [SerializeField] private string heading;
        [SerializeField] private string[] names;

        public string Heading => heading;

        // Never null, even for a section created with no names.
        public IReadOnlyList<string> Names => names ?? Array.Empty<string>();
    }
    #endregion
    
    #region Settings
    // The display settings that change the screen itself (and so need the keep prompt). Width/height 0 = native.
    public readonly struct ScreenModeSnapshot : IEquatable<ScreenModeSnapshot>
    {
        public ScreenModeSnapshot(int width, int height, WindowModeSetting windowMode, int monitorIndex)
        {
            Width = width;
            Height = height;
            WindowMode = windowMode;
            MonitorIndex = monitorIndex;
        }

        public int Width { get; }
        public int Height { get; }
        public WindowModeSetting WindowMode { get; }
        public int MonitorIndex { get; }

        public ScreenModeSnapshot WithResolution(int width, int height) => new(width, height, WindowMode, MonitorIndex);
        public ScreenModeSnapshot WithWindowMode(WindowModeSetting windowMode) => new(Width, Height, windowMode, MonitorIndex);
        public ScreenModeSnapshot WithMonitor(int monitorIndex) => new(Width, Height, WindowMode, monitorIndex);

        public bool Equals(ScreenModeSnapshot other) =>
            Width == other.Width && Height == other.Height && WindowMode == other.WindowMode && MonitorIndex == other.MonitorIndex;

        public override bool Equals(object obj) => obj is ScreenModeSnapshot other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Width, Height, (int)WindowMode, MonitorIndex);
    }
    #endregion
    
    #region Time
    // An in-game calendar date (1-based). Calendar rules (month/season lengths) come with the time system.
    [Serializable]
    public struct GameDateStamp
    {
        [SerializeField] private int year;
        [SerializeField] private int month;
        [SerializeField] private int day;

        public GameDateStamp(int year, int month, int day)
        {
            this.year = year;
            this.month = month;
            this.day = day;
        }

        public int Year => year;
        public int Month => month;
        public int Day => day;
        public bool IsValid => year >= 1 && month >= 1 && day >= 1;
    }
    
    // One calendar month: its display name and the season it belongs to.
    [Serializable]
    public struct MonthDefinition
    {
        [SerializeField] private string name;
        [SerializeField] private Season season;

        public MonthDefinition(string name, Season season)
        {
            this.name = name;
            this.season = season;
        }

        public string Name => name;
        public Season Season => season;
    }
    
    // A moment of in-game time, fully broken down. TotalMinutes is the source of truth.
    public readonly struct GameDateTime : IEquatable<GameDateTime>
    {
        public GameDateTime(long totalMinutes, int year, int month, int day, int hour, int minute, Season season, DayPhase phase)
        {
            TotalMinutes = totalMinutes;
            Year = year;
            Month = month;
            Day = day;
            Hour = hour;
            Minute = minute;
            Season = season;
            Phase = phase;
        }

        // Minutes since Year 1, Month 1, Day 1, 00:00.
        public long TotalMinutes { get; }
        public int Year { get; }
        public int Month { get; }
        public int Day { get; }
        public int Hour { get; }
        public int Minute { get; }
        public Season Season { get; }
        public DayPhase Phase { get; }

        public GameDateStamp Date => new(Year, Month, Day);

        public bool Equals(GameDateTime other) => TotalMinutes == other.TotalMinutes;
        public override bool Equals(object obj) => obj is GameDateTime other && Equals(other);
        public override int GetHashCode() => TotalMinutes.GetHashCode();
    }
    #endregion
    
    #region Lighting
    // The sun's look at one moment of the day (from DayNightCycle).
    public readonly struct SunState
    {
        public SunState(Quaternion rotation, Color color, float intensity, Color ambient, float daylight)
        {
            Rotation = rotation;
            Color = color;
            Intensity = intensity;
            Ambient = ambient;
            Daylight = daylight;
        }

        public Quaternion Rotation { get; }
        public Color Color { get; }
        public float Intensity { get; }
        public Color Ambient { get; }

        // 0 = deepest night … 1 = brightest noon (for interior lights later).
        public float Daylight { get; }
    }
    #endregion
    
    #region Save Slots
    // One slot as read from disk. Header == null unless State is Ready.
    public readonly struct SaveSlotInfo
    {
        public SaveSlotInfo(int index, SaveSlotState state, SaveSlotHeader header)
        {
            Index = index;
            State = state;
            Header = header;
        }

        public int Index { get; }
        public SaveSlotState State { get; }
        public SaveSlotHeader Header { get; }
    }
    #endregion
    
    #region Intro
    // One cutscene slide: an image (or a placeholder color until art exists) and its narration line(s).
    [Serializable]
    public struct CutsceneSlide
    {
        [Tooltip("320×180 pixel-art image. Leave empty to show the placeholder colour.")]
        [SerializeField] private Sprite image;
        [SerializeField] private Color placeholderColor;

        [Tooltip("Plain text — press Enter in this field for a line break. Rich-text tags or a stray '<' would break the typewriter.")]
        [SerializeField, TextArea(3, 10)] private string text;

        public Sprite Image => image;
        public Color PlaceholderColor => placeholderColor;

        // NOTE: Pasted text may carry Windows line endings; the typewriter counts characters, so they become '\n'.
        public string Text => string.IsNullOrEmpty(text) ? string.Empty : text.Replace("\r\n", "\n").Replace('\r', '\n');
    }
    #endregion
    
    #region Guild
    // One guild rank's cumulative rank-point requirement and its display color.
    [Serializable]
    public struct RankDefinition
    {
        [SerializeField] private GuildRank rank;
        [SerializeField, Min(0)] private long pointsRequired;
        [SerializeField] private Color color;

        public RankDefinition(GuildRank rank, long pointsRequired, Color color)
        {
            this.rank = rank;
            this.pointsRequired = pointsRequired;
            this.color = color;
        }

        public GuildRank Rank => rank;
        public long PointsRequired => pointsRequired;
        public Color Color => color;
    }
    
    // One reputation level: the lowest value that counts as this level, and its display color.
    [Serializable]
    public struct ReputationLevelDefinition
    {
        [SerializeField] private ReputationLevel level;
        [SerializeField] private int minimumValue;
        [SerializeField] private Color color;

        public ReputationLevelDefinition(ReputationLevel level, int minimumValue, Color color)
        {
            this.level = level;
            this.minimumValue = minimumValue;
            this.color = color;
        }

        public ReputationLevel Level => level;
        public int MinimumValue => minimumValue;
        public Color Color => color;
    }
    #endregion
    
    #region Quests
    // One validated row of the Requests sheet, handed to RequestData.ApplyImport by the importer.
    public readonly struct RequestImportRow
    {
        public RequestImportRow(string id, string displayName, string objective, QuestCategory category, GuildRank recommendedRank,
            RequestSource source, int recommendedPartySize, RewardData reward, int durationDays)
        {
            Id = id;
            DisplayName = displayName;
            Objective = objective;
            Category = category;
            RecommendedRank = recommendedRank;
            Source = source;
            RecommendedPartySize = recommendedPartySize;
            Reward = reward;
            DurationDays = durationDays;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string Objective { get; }
        public QuestCategory Category { get; }
        public GuildRank RecommendedRank { get; }
        public RequestSource Source { get; }
        public int RecommendedPartySize { get; }
        public RewardData Reward { get; }
        public int DurationDays { get; }
    }
    
    // What completing a request pays. Gold only for now. NOTE: Field name "gold" is used by the database tool.
    [Serializable]
    public struct RewardData
    {
        [SerializeField, Min(0)] private int gold;

        public RewardData(int gold) => this.gold = Mathf.Max(0, gold);

        public int Gold => gold;
    }

    // An open request as stored in game.json: which template, and when it was issued / expires (in-game minutes).
    [Serializable]
    public struct SavedRequest
    {
        [SerializeField] private int instanceId;
        [SerializeField] private string templateId;
        [SerializeField] private long issuedAtMinutes;
        [SerializeField] private long expiresAtMinutes;
        [SerializeField] private bool seen;

        public SavedRequest(int instanceId, string templateId, long issuedAtMinutes, long expiresAtMinutes, bool seen)
        {
            this.instanceId = instanceId;
            this.templateId = templateId;
            this.issuedAtMinutes = issuedAtMinutes;
            this.expiresAtMinutes = expiresAtMinutes;
            this.seen = seen;
        }

        public int InstanceId => instanceId;
        public string TemplateId => templateId;
        public long IssuedAtMinutes => issuedAtMinutes;
        public long ExpiresAtMinutes => expiresAtMinutes;
        public bool Seen => seen;
    }
    
    // The player's posting terms: share of the request's gold offered to the party, minimum adventurer rank, party size.
    public readonly struct QuestTerms
    {
        public QuestTerms(int rewardSharePercent, GuildRank minRank, int partySize)
        {
            RewardSharePercent = rewardSharePercent;
            MinRank = minRank;
            PartySize = partySize;
        }

        public int RewardSharePercent { get; }
        public GuildRank MinRank { get; }
        public int PartySize { get; }
    }
    
    // One quest category's stat leanings (GameConfig › Quests › Category Profiles): the stat that counts most in party power and
    // the one that counts least.
    [Serializable]
    public struct CategoryProfile
    {
        [SerializeField] private QuestCategory category;
        [SerializeField] private StatType preferred;
        [SerializeField] private StatType notPreferred;

        public CategoryProfile(QuestCategory category, StatType preferred, StatType notPreferred)
        {
            this.category = category;
            this.preferred = preferred;
            this.notPreferred = notPreferred;
        }

        public QuestCategory Category => category;
        public StatType Preferred => preferred;
        public StatType NotPreferred => notPreferred;

        // NOTE: The same stat as preferred and not-preferred = no leaning (every stat counts 1).
        public bool IsBalanced => preferred == notPreferred;

        // The same category with other stats (Dungeon requests set their own).
        public CategoryProfile WithStats(StatType newPreferred, StatType newNotPreferred) =>
            new(category, newPreferred, newNotPreferred);

        public static CategoryProfile Balanced(QuestCategory category) => new(category, StatType.Strength, StatType.Strength);
    }
    
    // A posted quest in the save (Quest.ToSaved / QuestManager.Restore).
    [Serializable]
    public struct SavedQuest
    {
        [SerializeField] private int id;
        [SerializeField] private string requestId;
        [SerializeField] private long postedAtMinutes;
        [SerializeField] private long expiresAtMinutes;
        [SerializeField] private int rewardSharePercent;
        [SerializeField] private GuildRank minRank;
        [SerializeField] private int partySize;
        [SerializeField] private QuestState state;
        [SerializeField] private int[] memberIds;
        [SerializeField] private long departedAtMinutes;
        [SerializeField] private long returnsAtMinutes;
        [SerializeField] private int[] declinedIds;
        [SerializeField] private long[] declinedUntilMinutes;
        [SerializeField] private int potionTier;
        [SerializeField] private int potionShareCut;
        [SerializeField] private float potionChanceBonus;
        [SerializeField] private bool willSucceed;

        public SavedQuest(int id, string requestId, long postedAtMinutes, long expiresAtMinutes, QuestTerms terms,
                          QuestState state, int[] memberIds, long departedAtMinutes, long returnsAtMinutes,
                          int[] blockedIds, long[] blockedUntilMinutes, int potionTier, int potionShareCut, float potionChanceBonus,
                          bool willSucceed)
        {
            this.id = id;
            this.requestId = requestId;
            this.postedAtMinutes = postedAtMinutes;
            this.expiresAtMinutes = expiresAtMinutes;
            rewardSharePercent = terms.RewardSharePercent;
            minRank = terms.MinRank;
            partySize = terms.PartySize;
            this.state = state;
            this.memberIds = memberIds;
            this.departedAtMinutes = departedAtMinutes;
            this.returnsAtMinutes = returnsAtMinutes;
            declinedIds = blockedIds;
            declinedUntilMinutes = blockedUntilMinutes;
            this.potionTier = potionTier;
            this.potionShareCut = potionShareCut;
            this.potionChanceBonus = potionChanceBonus;
            this.willSucceed = willSucceed;
        }

        public int Id => id;
        public string RequestId => requestId;
        public long PostedAtMinutes => postedAtMinutes;
        public long ExpiresAtMinutes => expiresAtMinutes;
        public QuestTerms Terms => new(rewardSharePercent, minRank, partySize);
        public QuestState State => state;
        public int[] MemberIds => memberIds ?? Array.Empty<int>();
        public long DepartedAtMinutes => departedAtMinutes;
        public long ReturnsAtMinutes => returnsAtMinutes;

        // Adventurers blocked from this quest (declined, or for a party that failed it), and until when (paired by index).
        // NOTE: The field names are kept from when only declines were stored.
        public int[] BlockedIds => declinedIds ?? Array.Empty<int>();
        public long[] BlockedUntilMinutes => declinedUntilMinutes ?? Array.Empty<long>();

        // Potions taken at departure (0 = none).
        public int PotionTier => potionTier;
        public int PotionShareCut => potionShareCut;
        public float PotionChanceBonus => potionChanceBonus;

        // The outcome rolled at departure (in progress only).
        public bool WillSucceed => willSucceed;
    }
    
    // One entry of the QuestCategoryIcons asset: a category and its 12×12 icon.
    [Serializable]
    public struct CategoryIconEntry
    {
        [SerializeField] private QuestCategory category;
        [SerializeField] private Sprite icon;

        public QuestCategory Category => category;
        public Sprite Icon => icon;
    }
    #endregion
    
    #region Adventurers
    // One adventurer a new guild starts with (GameConfig › Adventurers › Starting Party). Empty name = random.
    [Serializable]
    public struct StartingAdventurerSpec
    {
        [SerializeField] private SpeciesData species;
        [SerializeField] private ClassData classData;
        [SerializeField, Min(1)] private int level;
        [Tooltip("Optional fixed name; empty = a random one.")]
        [SerializeField] private string name;

        public SpeciesData Species => species;
        public ClassData Class => classData;
        public int Level => Mathf.Max(1, level);
        public string Name => name;
        public bool IsValid => species && classData;
    }
    
    // The four adventurer stats. Sheet format "Str,Agi,Int,Vit" (whole numbers).
    [Serializable]
    public struct StatBlock : IEquatable<StatBlock>
    {
        public const int Count = 6;

        // NOTE: Every stat in display order — loop over this rather than Enum.GetValues (fixed order, no allocation).
        public static readonly IReadOnlyList<StatType> Order = new[]
        {
            StatType.Strength, StatType.Agility, StatType.Vitality, StatType.Intelligence, StatType.Faith, StatType.Charm
        };

        [SerializeField] private int strength;
        [SerializeField] private int agility;
        [SerializeField] private int vitality;
        [SerializeField] private int intelligence;
        [SerializeField] private int faith;
        [SerializeField] private int charm;

        public StatBlock(int strength, int agility, int vitality, int intelligence, int faith, int charm)
        {
            this.strength = strength;
            this.agility = agility;
            this.vitality = vitality;
            this.intelligence = intelligence;
            this.faith = faith;
            this.charm = charm;
        }

        public int Strength => strength;
        public int Agility => agility;
        public int Vitality => vitality;
        public int Intelligence => intelligence;
        public int Faith => faith;
        public int Charm => charm;
        public int Total => strength + agility + vitality + intelligence + faith + charm;

        // The plain average (every stat counts the same): exams, gear for a class without affinities.
        public float Average => Total / (float)Count;

        public int this[StatType stat] => stat switch
        {
            StatType.Strength => strength,
            StatType.Agility => agility,
            StatType.Vitality => vitality,
            StatType.Intelligence => intelligence,
            StatType.Faith => faith,
            StatType.Charm => charm,
            _ => 0
        };

        // A copy with one stat replaced (an unknown StatType changes nothing).
        public StatBlock With(StatType stat, int value)
        {
            var copy = this;
            switch (stat)
            {
                case StatType.Strength: copy.strength = value; break;
                case StatType.Agility: copy.agility = value; break;
                case StatType.Vitality: copy.vitality = value; break;
                case StatType.Intelligence: copy.intelligence = value; break;
                case StatType.Faith: copy.faith = value; break;
                case StatType.Charm: copy.charm = value; break;
            }
            return copy;
        }

        // Just one stat (e.g. a class's +1 to its primary stat); the rest 0.
        public static StatBlock Of(StatType stat, int value) => default(StatBlock).With(stat, value);

        public static StatBlock operator +(StatBlock a, StatBlock b) =>
            new(a.strength + b.strength, a.agility + b.agility, a.vitality + b.vitality, a.intelligence + b.intelligence,
                a.faith + b.faith, a.charm + b.charm);

        public static StatBlock operator *(StatBlock a, int factor) =>
            new(a.strength * factor, a.agility * factor, a.vitality * factor, a.intelligence * factor, a.faith * factor,
                a.charm * factor);

        // Each stat raised to at least <paramref name="minimum"/>.
        public StatBlock AtLeast(int minimum) =>
            new(Mathf.Max(minimum, strength), Mathf.Max(minimum, agility), Mathf.Max(minimum, vitality),
                Mathf.Max(minimum, intelligence), Mathf.Max(minimum, faith), Mathf.Max(minimum, charm));

        // How far each stat of <paramref name="have"/> is below <paramref name="want"/> (0 where it isn't).
        public static StatBlock Shortfall(StatBlock want, StatBlock have) =>
            new(Mathf.Max(0, want.strength - have.strength), Mathf.Max(0, want.agility - have.agility),
                Mathf.Max(0, want.vitality - have.vitality), Mathf.Max(0, want.intelligence - have.intelligence),
                Mathf.Max(0, want.faith - have.faith), Mathf.Max(0, want.charm - have.charm));

        public bool Equals(StatBlock other) =>
            strength == other.strength && agility == other.agility && vitality == other.vitality &&
            intelligence == other.intelligence && faith == other.faith && charm == other.charm;

        public override bool Equals(object obj) => obj is StatBlock other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(strength, agility, vitality, intelligence, faith, charm);

        public override string ToString() =>
            $"STR {strength}  AGI {agility}  VIT {vitality}  INT {intelligence}  FAI {faith}  CHA {charm}";
    }
    
    // An adventurer as stored in game.json (species, class and gear by id; level comes from experience).
    [Serializable]
    public struct SavedAdventurer
    {
        [SerializeField] private int id;
        [SerializeField] private string name;
        [SerializeField] private string speciesId;
        [SerializeField] private string classId;
        [SerializeField] private long experience;
        [SerializeField] private GuildRank rank;
        [SerializeField] private int wealth;
        [SerializeField] private AdventurerStatus status;
        [SerializeField] private long joinedAtMinutes;
        [SerializeField] private StatBlock classGrowth;
        [SerializeField] private float rankProgress;
        [SerializeField] private long examReturnsAtMinutes;
        [SerializeField] private string[] equipmentIds;
        [SerializeField] private float wellFedBonus;
        [SerializeField] private InjurySeverity injury;
        [SerializeField] private long injuredUntilMinutes;
        [SerializeField] private long returningUntilMinutes;
        [SerializeField] private string trialClassId;
        [SerializeField] private long trialReturnsAtMinutes;

        public SavedAdventurer(int id, string name, string speciesId, string classId, long experience, GuildRank rank,
                               int wealth, AdventurerStatus status, long joinedAtMinutes, StatBlock classGrowth,
                               float rankProgress, long examReturnsAtMinutes, string[] equipmentIds, float wellFedBonus,
                               InjurySeverity injury, long injuredUntilMinutes, long returningUntilMinutes,
                               string trialClassId, long trialReturnsAtMinutes)
        {
            this.id = id;
            this.name = name;
            this.speciesId = speciesId;
            this.classId = classId;
            this.experience = experience;
            this.rank = rank;
            this.wealth = wealth;
            this.status = status;
            this.joinedAtMinutes = joinedAtMinutes;
            this.classGrowth = classGrowth;
            this.rankProgress = rankProgress;
            this.examReturnsAtMinutes = examReturnsAtMinutes;
            this.equipmentIds = equipmentIds;
            this.wellFedBonus = wellFedBonus;
            this.injury = injury;
            this.injuredUntilMinutes = injuredUntilMinutes;
            this.returningUntilMinutes = returningUntilMinutes;
            this.trialClassId = trialClassId;
            this.trialReturnsAtMinutes = trialReturnsAtMinutes;
        }

        public int Id => id;
        public string Name => name;
        public string SpeciesId => speciesId;
        public string ClassId => classId;
        public long Experience => experience;
        public GuildRank Rank => rank;
        public int Wealth => wealth;
        public AdventurerStatus Status => status;
        public long JoinedAtMinutes => joinedAtMinutes;
        public StatBlock ClassGrowth => classGrowth;

        // Progress toward the next rank.
        public float RankProgress => rankProgress;

        // When a running promotion exam ends; 0 = no exam.
        public long ExamReturnsAtMinutes => examReturnsAtMinutes;

        // Item ids by EquipmentSlot index (empty / null entries = nothing worn).
        public string[] EquipmentIds => equipmentIds ?? Array.Empty<string>();
        
        // The supper bonus they're carrying (0 = not well-fed)
        public float WellFedBonus => wellFedBonus;
        
        public InjurySeverity Injury => injury;
        public long InjuredUntilMinutes => injuredUntilMinutes;
        
        // When a recalled adventurer gets back (0 = not returning; 0 in saves from before Session 22).
        public long ReturningUntilMinutes => returningUntilMinutes;
        
        // A running class trial: the class they're trying for and when they're back (empty / 0 = none).
        public string TrialClassId => trialClassId;
        public long TrialReturnsAtMinutes => trialReturnsAtMinutes;
        
    }

    // A class as the Data Studio saves it (ClassData.ApplyRecord).
    public readonly struct ClassRecord
    {
        public ClassRecord(string id, string displayName, Sprite icon, Texture2D classSheet, int growthPoints, StatBlock growth,
            GuildRank minRank, GuildRank maxRank, QuestCategory[] affinities, EquipmentType[] usableTypes,
            string upgradesFromId)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            ClassSheet = classSheet;
            GrowthPoints = growthPoints;
            Growth = growth;
            MinRank = minRank;
            MaxRank = maxRank;
            Affinities = affinities;
            UsableTypes = usableTypes;
            UpgradesFromId = upgradesFromId;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public Texture2D ClassSheet { get; }
        public int GrowthPoints { get; }
        public StatBlock Growth { get; }
        public GuildRank MinRank { get; }
        public GuildRank MaxRank { get; }
        public QuestCategory[] Affinities { get; }
        public EquipmentType[] UsableTypes { get; }
        public string UpgradesFromId { get; }
    }

    // A species as the Data Studio saves it (SpeciesData.ApplyRecord).
    public readonly struct SpeciesRecord
    {
        public SpeciesRecord(string id, string displayName, Texture2D baseSheet, StatBlock statBoost, QuestCategory affinity)
        {
            Id = id;
            DisplayName = displayName;
            BaseSheet = baseSheet;
            StatBoost = statBoost;
            Affinity = affinity;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Texture2D BaseSheet { get; }
        public StatBlock StatBoost { get; }
        public QuestCategory Affinity { get; }
    }
    
    // Whether an adventurer can take a promotion exam now: the target rank, its fee, or why not.
    public readonly struct PromotionCheck
    {
        private PromotionCheck(bool canPromote, bool hasTarget, GuildRank target, long fee, string reason)
        {
            CanPromote = canPromote;
            HasTarget = hasTarget;
            Target = target;
            Fee = fee;
            Reason = reason;
        }

        public bool CanPromote { get; }

        // False at the highest rank (no next rank to test for).
        public bool HasTarget { get; }
        public GuildRank Target { get; }
        public long Fee { get; }

        // Why not (empty when CanPromote).
        public string Reason { get; }

        public static PromotionCheck Eligible(GuildRank target, long fee) => new(true, true, target, fee, string.Empty);
        public static PromotionCheck Blocked(GuildRank target, long fee, string reason) => new(false, true, target, fee, reason);
        public static PromotionCheck HighestRank() => new(false, false, GuildRank.National, 0, "Highest rank");
    }
    
    // A waiting applicant as stored in game.json: the adventurer they'd become, and when they leave.
    [Serializable]
    public struct SavedApplicant
    {
        [SerializeField] private SavedAdventurer adventurer;
        [SerializeField] private long expiresAtMinutes;

        public SavedApplicant(SavedAdventurer adventurer, long expiresAtMinutes)
        {
            this.adventurer = adventurer;
            this.expiresAtMinutes = expiresAtMinutes;
        }

        public SavedAdventurer Adventurer => adventurer;
        public long ExpiresAtMinutes => expiresAtMinutes;
    }
    
    // Whether an adventurer can be dismissed now, what it costs the guild in reputation, and why not.
    public readonly struct DismissalCheck
    {
        public bool Allowed { get; }
        public int ReputationLoss { get; }
        public string Reason { get; }

        private DismissalCheck(bool allowed, int reputationLoss, string reason)
        {
            Allowed = allowed;
            ReputationLoss = reputationLoss;
            Reason = reason;
        }

        public static DismissalCheck Ok(int reputationLoss) => new(true, reputationLoss, string.Empty);
        public static DismissalCheck No(string reason, int reputationLoss = 0) => new(false, reputationLoss, reason);
    }
    #endregion
    
    #region Facilities
    // One validated row of the Facilities sheet, handed to FacilityData.ApplyImport by the importer.
    public readonly struct FacilityImportRow
    {
        public FacilityImportRow(string id, string displayName, string description, Vector2Int size, int maxLevel,
            long[] costs, int[] buildDays, GuildRank[] unlockRanks, int limit)
        {
            Id = id;
            DisplayName = displayName;
            Description = description;
            Size = size;
            MaxLevel = maxLevel;
            Costs = costs;
            BuildDays = buildDays;
            UnlockRanks = unlockRanks;
            Limit = limit;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public string Description { get; }
        public Vector2Int Size { get; }
        public int MaxLevel { get; }
        public long[] Costs { get; }
        public int[] BuildDays { get; }
        public GuildRank[] UnlockRanks { get; }
        public int Limit { get; }
    }
    
    // A placed room as stored in game.json (facility by sheet id).
    [Serializable]
    public struct SavedFacility
    {
        [SerializeField] private int id;
        [SerializeField] private string facilityId;
        [SerializeField] private Vector2Int origin;
        [SerializeField] private int rotation;
        [SerializeField] private int level;
        [SerializeField] private int targetLevel;
        [SerializeField] private FacilityState state;
        [SerializeField] private long finishAtMinutes;
        [SerializeField] private long totalSpent;

        public SavedFacility(int id, string facilityId, Vector2Int origin, int rotation, int level, int targetLevel,
            FacilityState state, long finishAtMinutes, long totalSpent)
        {
            this.id = id;
            this.facilityId = facilityId;
            this.origin = origin;
            this.rotation = rotation;
            this.level = level;
            this.targetLevel = targetLevel;
            this.state = state;
            this.finishAtMinutes = finishAtMinutes;
            this.totalSpent = totalSpent;
        }

        public int Id => id;
        public string FacilityId => facilityId;
        public Vector2Int Origin => origin;
        public int Rotation => rotation;
        public int Level => level;
        public int TargetLevel => targetLevel;
        public FacilityState State => state;
        public long FinishAtMinutes => finishAtMinutes;
        public long TotalSpent => totalSpent;
    }
    
    // A door in the room's unrotated footprint: its first cell (lower x for north/south doors, lower z for
    // east/west doors — the second cell is the next one along the edge) and which way it faces.
    public readonly struct ConnectorSpec
    {
        public ConnectorSpec(Vector2Int cell, CardinalDirection facing)
        {
            Cell = cell;
            Facing = facing;
        }

        public Vector2Int Cell { get; }
        public CardinalDirection Facing { get; }
    }
    
    // Whether a build, upgrade or demolish is allowed now: its cost (or refund) and, if not, why.
    public readonly struct FacilityCheck
    {
        private FacilityCheck(bool allowed, long gold, string reason)
        {
            Allowed = allowed;
            Gold = gold;
            Reason = reason;
        }

        public bool Allowed { get; }

        // The cost (build / upgrade) or the refund (demolish).
        public long Gold { get; }
        public string Reason { get; }

        public static FacilityCheck Ok(long gold) => new(true, gold, string.Empty);
        public static FacilityCheck No(string reason, long gold = 0) => new(false, gold, reason);
    }
    
    // A 2-cell-wide door on the grid: both cells (kept in a fixed order, so equal doors compare equal at any
    // rotation) and its facing.
    public readonly struct WorldDoor : IEquatable<WorldDoor>
    {
        public WorldDoor(Vector2Int a, Vector2Int b, CardinalDirection facing)
        {
            var swap = b.x < a.x || (b.x == a.x && b.y < a.y);
            A = swap ? b : a;
            B = swap ? a : b;
            Facing = facing;
        }

        public Vector2Int A { get; }
        public Vector2Int B { get; }
        public CardinalDirection Facing { get; }

        // The door that would meet this one: both cells just outside it, facing back.
        public WorldDoor Partner
        {
            get
            {
                var step = FacilityFootprint.Step(Facing);
                return new WorldDoor(A + step, B + step, FacilityFootprint.Opposite(Facing));
            }
        }

        public bool Equals(WorldDoor other) => A == other.A && B == other.B && Facing == other.Facing;
        public override bool Equals(object obj) => obj is WorldDoor other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(A, B, (int)Facing);
    }
    
    // One card of the build catalog: the facility, why it can't be chosen (empty = selectable), and affordability.<
    public readonly struct BuildCatalogEntry
    {
        public BuildCatalogEntry(FacilityData data, string lockReason, bool affordable)
        {
            Data = data;
            LockReason = lockReason ?? string.Empty;
            Affordable = affordable;
        }

        public FacilityData Data { get; }
        public string LockReason { get; }
        public bool IsLocked => LockReason.Length > 0;
        public bool Affordable { get; }
    }
    
    // An item as the Data Studio saves it (EquipmentData.ApplyRecord).
    public readonly struct EquipmentRecord
    {
        public EquipmentRecord(string id, string displayName, Sprite icon, EquipmentType type, bool twoHanded, StatBlock stats,
            int price, int armoryLevel, GuildRank rank)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Type = type;
            TwoHanded = twoHanded;
            Stats = stats;
            Price = price;
            ArmoryLevel = armoryLevel;
            Rank = rank;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public EquipmentType Type { get; }
        public bool TwoHanded { get; }
        public StatBlock Stats { get; }
        public int Price { get; }
        public int ArmoryLevel { get; }
        public GuildRank Rank { get; }
    }
    
    [Serializable]
    public struct SavedStockItem
    {
        [SerializeField] private string itemId;
        [SerializeField] private int units;

        public SavedStockItem(string itemId, int units)
        {
            this.itemId = itemId;
            this.units = units;
        }

        public string ItemId => itemId;
        public int Units => units;
    }
    
    // One potion tier: the party's share cut and the chance bonus at approval, and the guild's brew cost per potion.
    [Serializable]
    public struct PotionTier
    {
        [SerializeField] private string name;
        [Tooltip("Percentage points taken off the party's reward share (70% → 60% for 10).")]
        [SerializeField, Range(0, 100)] private int shareCutPercent;
        [Tooltip("Added to the quest's final success chance (still capped at the maximum).")]
        [SerializeField, Range(0f, 1f)] private float chanceBonus;
        [Tooltip("Guild gold to brew one potion of this tier (paid at the morning brew).")]
        [SerializeField, Min(0)] private int brewCost;

        public PotionTier(string name, int shareCutPercent, float chanceBonus, int brewCost)
        {
            this.name = name;
            this.shareCutPercent = shareCutPercent;
            this.chanceBonus = chanceBonus;
            this.brewCost = brewCost;
        }

        public string Name => name;
        public int ShareCutPercent => shareCutPercent;
        public float ChanceBonus => chanceBonus;
        public int BrewCost => brewCost;
    }
    
    // Which potion: a tier (1-based; 0 = none) for one quest category.
    public readonly struct PotionKey : IEquatable<PotionKey>
    {
        public PotionKey(int tier, QuestCategory category)
        {
            Tier = tier;
            Category = category;
        }

        public int Tier { get; }
        public QuestCategory Category { get; }
        public bool IsNone => Tier <= 0;

        public static PotionKey None => default;

        public bool Equals(PotionKey other) => Tier == other.Tier && Category == other.Category;
        public override bool Equals(object obj) => obj is PotionKey other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Tier, (int)Category);
    }

    // Potions of one kind in stock, as stored in game.json.
    [Serializable]
    public struct SavedPotionStock
    {
        [SerializeField] private int tier;
        [SerializeField] private QuestCategory category;
        [SerializeField] private int count;

        public SavedPotionStock(int tier, QuestCategory category, int count)
        {
            this.tier = tier;
            this.category = category;
            this.count = count;
        }

        public int Tier => tier;
        public QuestCategory Category => category;
        public int Count => count;
    }


    // What the Applications screen shows for the current potion choice.
    public readonly struct PotionPreview
    {
        public PotionPreview(bool visible, string label, string effect, string warning, bool canAfford, PotionKey potion = default)
        {
            Visible = visible;
            Label = label;
            Effect = effect;
            Warning = warning;
            CanAfford = canAfford;
            Potion = potion;
        }

        public bool Visible { get; }
        public string Label { get; }
        public string Effect { get; }
        public string Warning { get; }
        public bool CanAfford { get; }

        // The chosen potion (None = no icon).
        public PotionKey Potion { get; }

        public static PotionPreview Hidden => new(false, string.Empty, string.Empty, string.Empty, true);
    }
    
    // The icon for one quest category's potions (GameConfig › Alchemy).
    [Serializable]
    public struct PotionIconEntry
    {
        [SerializeField] private QuestCategory category;
        [SerializeField] private Sprite icon;

        public QuestCategory Category => category;
        public Sprite Icon => icon;
    }
    
    // The strip in front of the Guild Hall's front door that must stay clear: every cell past the hall's front edge whose
    // center lies within half the width of the door's center line (no length limit). default = no strip.
    public readonly struct EntranceLane
    {
        public bool IsValid { get; }
        public Vector2Int Outward { get; } // Away from the hall along one axis: (±1, 0) or (0, ±1).
        public int FrontLine { get; } // The first cell index outside the hall along that axis.
        public float Centre { get; } // The door's center across the axis (cell space — a cell's center is index + 0.5).
        public float HalfWidth { get; }

        public EntranceLane(Vector2Int outward, int frontLine, float centre, float halfWidth)
        {
            IsValid = true;
            Outward = outward;
            FrontLine = frontLine;
            Centre = centre;
            HalfWidth = halfWidth;
        }

        // NOTE: "Along" = the outward axis, "across" = the other one; strictly inside the width (a 2-wide strip = 2 cells).
        public bool Blocks(Vector2Int cell)
        {
            if (!IsValid)
                return false;

            var alongX = Outward.x != 0;
            var along = alongX ? cell.x : cell.y;
            var direction = alongX ? Outward.x : Outward.y;
            var across = (alongX ? cell.y : cell.x) + 0.5f;
            var beyond = direction > 0 ? along >= FrontLine : along <= FrontLine;
            return beyond && Mathf.Abs(across - Centre) < HalfWidth;
        }
    }
    #endregion
    
    #region Build
    // One module edge — a wall slot one wall model long: its start vertex (module coordinates) and the way it runs.
    public readonly struct ModuleEdge : IEquatable<ModuleEdge>
    {
        public ModuleEdge(Vector2Int vertex, EdgeAxis axis)
        {
            Vertex = vertex;
            Axis = axis;
        }

        public Vector2Int Vertex { get; }
        public EdgeAxis Axis { get; }

        // The vertex at the other end.
        public Vector2Int End => Vertex + (Axis == EdgeAxis.X ? Vector2Int.right : Vector2Int.up);

        public bool Equals(ModuleEdge other) => Vertex == other.Vertex && Axis == other.Axis;
        public override bool Equals(object obj) => obj is ModuleEdge other && Equals(other);
        public override int GetHashCode() => HashCode.Combine(Vertex.x, Vertex.y, (int)Axis);
        public static bool operator ==(ModuleEdge a, ModuleEdge b) => a.Equals(b);
        public static bool operator !=(ModuleEdge a, ModuleEdge b) => !a.Equals(b);
        public override string ToString() => $"{Axis}@{Vertex}";
    }

    // A part a layout change adds: what and where.
    public readonly struct RoomPartAddition
    {
        public RoomPartAddition(RoomPartData data, ModuleEdge edge)
        {
            Data = data;
            Edge = edge;
        }

        public RoomPartData Data { get; }
        public ModuleEdge Edge { get; }
    }

    // Whether a build action may happen, what it costs (negative = gold back) and, if not, why.
    public readonly struct BuildCheck
    {
        private BuildCheck(bool allowed, long netCost, string reason)
        {
            Allowed = allowed;
            NetCost = netCost;
            Reason = reason;
        }

        public bool Allowed { get; }

        // Gold the guild pays for it; negative when it gets gold back (removals).
        public long NetCost { get; }
        public string Reason { get; }

        public static BuildCheck Ok(long netCost) => new(true, netCost, string.Empty);
        public static BuildCheck No(string reason, long netCost = 0) => new(false, netCost, reason ?? string.Empty);
    }

    // What a room change validator sees: the rooms before and after a planned change, the change itself, and the layout
    // after it.
    public readonly struct RoomChange
    {
        public RoomChange(RoomMap before, RoomMap after, LayoutChange change, BuildingLayout layout)
        {
            Before = before;
            After = after;
            Change = change;
            Layout = layout;
        }

        public RoomMap Before { get; }
        public RoomMap After { get; }
        public LayoutChange Change { get; }

        // NOTE: The layout as it would be after the change — a preview copy, never change it.
        public BuildingLayout Layout { get; }
    }

    // The strip kept clear for the guild door: the module behind it (4 cells in) and every module from its outside straight
    // to the edge of the grounds. Walls and doors can't cross it; items (3d) can't stand in it.
    public readonly struct GuildDoorLane
    {
        public GuildDoorLane(ModuleEdge door, Vector2Int insideModule, Vector2Int outward, Vector2Int endModule,
            RectInt cells, Vector2Int insideCell, Vector2Int arrivalCell)
        {
            Door = door;
            InsideModule = insideModule;
            Outward = outward;
            EndModule = endModule;
            Cells = cells;
            InsideCell = insideCell;
            ArrivalCell = arrivalCell;
        }

        public ModuleEdge Door { get; }

        // The room's module right behind the guild door.
        public Vector2Int InsideModule { get; }

        // One module step from inside to outside (a unit vector).
        public Vector2Int Outward { get; }

        // The lane's last module, on the grounds' edge (InsideModule when the guild door stands on the edge itself).
        public Vector2Int EndModule { get; }

        // Every cell kept clear.
        public RectInt Cells { get; }

        // Just inside the guild door, midway along it.
        public Vector2Int InsideCell { get; }

        // On the grounds' edge in line with the guild door — where adventurers will appear (3f).
        public Vector2Int ArrivalCell { get; }

        public bool IsValid => Outward != Vector2Int.zero;

        public bool Contains(Vector2Int cell) => IsValid && Cells.Contains(cell);
    }

    // Everything a room part asset holds, written in one go (the Build Studio; the build self-test).
    public readonly struct RoomPartRecord
    {
        public RoomPartRecord(string id, string displayName, Sprite icon, long cost, GameObject prefab,
            int openingStart, int openingLength, bool isGuildEntrance)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Cost = cost;
            Prefab = prefab;
            OpeningStart = openingStart;
            OpeningLength = openingLength;
            IsGuildEntrance = isGuildEntrance;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public long Cost { get; }
        public GameObject Prefab { get; }
        public int OpeningStart { get; }
        public int OpeningLength { get; }
        public bool IsGuildEntrance { get; }
    }
    
    // A room part as stored in game.json (part by id)
    [Serializable]
    public struct SavedRoomPart
    {
        [SerializeField] private int id;
        [SerializeField] private string partId;
        [SerializeField] private Vector2Int vertex;
        [SerializeField] private EdgeAxis axis;
        [SerializeField] private long paid;

        public SavedRoomPart(int id, string partId, ModuleEdge edge, long paid)
        {
            this.id = id;
            this.partId = partId;
            vertex = edge.Vertex;
            axis = edge.Axis;
            this.paid = paid;
        }

        public int Id => id;
        public string PartId => partId;
        public ModuleEdge Edge => new(vertex, axis);
        public long Paid => paid;
    }
    
    // One module of a saved room, with the room's id — on load the room holding it gets that id back.
    [Serializable]
    public struct SavedRoomAnchor
    {
        [SerializeField] private int roomId;
        [SerializeField] private Vector2Int module;

        public SavedRoomAnchor(int roomId, Vector2Int module)
        {
            this.roomId = roomId;
            this.module = module;
        }

        public int RoomId => roomId;
        public Vector2Int Module => module;
    }

    // One room part of the starting layout (captured from the design scene).
    [Serializable]
    public struct LayoutPieceEntry
    {
        [SerializeField] private RoomPartData part;
        [SerializeField] private Vector2Int vertex;
        [SerializeField] private EdgeAxis axis;

        public LayoutPieceEntry(RoomPartData part, ModuleEdge edge)
        {
            this.part = part;
            vertex = edge.Vertex;
            axis = edge.Axis;
        }

        public RoomPartData Part => part;
        public ModuleEdge Edge => new(vertex, axis);
    }
    
    // One item of the starting layout (captured from the design scene). HostId (OnItem) = the host's 1-based place in the list.
    [Serializable]
    public struct LayoutItemEntry
    {
        [SerializeField] private PlaceableData item;
        [SerializeField] private ItemPlacement placement;

        public LayoutItemEntry(PlaceableData item, ItemPlacement placement)
        {
            this.item = item;
            this.placement = placement;
        }

        public PlaceableData Item => item;
        public ItemPlacement Placement => placement;
    }
    
    // One frame of pointer input for a build tool: where the pointer is (cell and UI-panel position) and the click edges.
    public readonly struct BuildToolInput
    {
        public BuildToolInput(bool hasPoint, Vector2 cell, Vector2 panelPosition, bool pressed, bool released)
        {
            HasPoint = hasPoint;
            Cell = cell;
            PanelPosition = panelPosition;
            Pressed = pressed;
            Released = released;
        }

        // False when the pointer is over the UI or off the floor — tools then hide their ghosts.
        public bool HasPoint { get; }

        // The pointer's floor point in (fractional) cell coordinates.
        public Vector2 Cell { get; }

        // The pointer in UI-panel pixels (for the cursor label).
        public Vector2 PanelPosition { get; }

        // World click went down / up this frame (only counted down when HasPoint; up always).
        public bool Pressed { get; }
        public bool Released { get; }
    }
    
        // Where a placed item stands: its surface, the min-corner cell of the cells it covers (after turning), how many quarter
    // turns clockwise it's turned, and — on another item — that item's id.
    [Serializable]
    public struct ItemPlacement
    {
        [SerializeField] private ItemSurface surface;
        [SerializeField] private Vector2Int origin;
        [SerializeField] private int rotation;
        [SerializeField] private int hostId;

        public ItemPlacement(ItemSurface surface, Vector2Int origin, int rotation, int hostId = 0)
        {
            this.surface = surface;
            this.origin = origin;
            this.rotation = ((rotation % 4) + 4) % 4;
            this.hostId = surface == ItemSurface.OnItem ? hostId : 0;
        }

        public ItemSurface Surface => surface;
        public Vector2Int Origin => origin;

        // 0–3 quarter turns clockwise (seen from above). The item's back (its wall side) faces −z at 0, −x at 1, +z at 2, +x at 3.
        public int Rotation => ((rotation % 4) + 4) % 4;

        // The item it stands on (OnItem only; 0 otherwise).
        public int HostId => hostId;

        public ItemPlacement MovedTo(Vector2Int newOrigin) => new(surface, newOrigin, rotation, hostId);
    }

    // One item change asked for: place a new item, or move / remove a placed one (by id).
    public readonly struct ItemRequest
    {
        private ItemRequest(ItemChangeKind kind, PlaceableData data, int itemId, ItemPlacement placement)
        {
            Kind = kind;
            Data = data;
            ItemId = itemId;
            Placement = placement;
        }

        public ItemChangeKind Kind { get; }

        // The item type (Place only).
        public PlaceableData Data { get; }

        // The placed item (Move / Remove only).
        public int ItemId { get; }

        // Where it goes (Place / Move only / RankUp only).
        public ItemPlacement Placement { get; }

        public static ItemRequest Place(PlaceableData data, ItemPlacement placement) => new(ItemChangeKind.Place, data, 0, placement);
        public static ItemRequest Move(int itemId, ItemPlacement placement) => new(ItemChangeKind.Move, null, itemId, placement);
        public static ItemRequest RankUp(int itemId) => new(ItemChangeKind.RankUp, null, itemId, default);
        public static ItemRequest Remove(int itemId) => new(ItemChangeKind.Remove, null, itemId, default);
    }

    // An item as stored in game.json (type by id).
    [Serializable]
    public struct SavedItem
    {
        [SerializeField] private int id;
        [SerializeField] private string itemId;
        [SerializeField] private ItemPlacement placement;
        [SerializeField] private long paid;
        [SerializeField] private GuildRank rank;

        public SavedItem(int id, string itemId, ItemPlacement placement, long paid, GuildRank rank)
        {
            this.id = id;
            this.itemId = itemId;
            this.placement = placement;
            this.paid = paid;
            this.rank = rank;
        }

        public int Id => id;
        public string ItemId => itemId;
        public ItemPlacement Placement => placement;
        public long Paid => paid;
        public GuildRank Rank => rank;
    }

    // Everything an item asset's shared fields hold, written in one go (the Build Studio; the item self-test).
    public readonly struct PlaceableRecord
    {
        public PlaceableRecord(string id, string displayName, Sprite icon, long cost, GuildRank unlockRank, GameObject prefab,
            PlaceableMount mount, Vector2Int footprint, bool walkable, float surfaceHeight)
        {
            Id = id;
            DisplayName = displayName;
            Icon = icon;
            Cost = cost;
            UnlockRank = unlockRank;
            Prefab = prefab;
            Mount = mount;
            Footprint = footprint;
            Walkable = walkable;
            SurfaceHeight = surfaceHeight;
        }

        public string Id { get; }
        public string DisplayName { get; }
        public Sprite Icon { get; }
        public long Cost { get; }
        public GuildRank UnlockRank { get; }
        public GameObject Prefab { get; }
        public PlaceableMount Mount { get; }
        public Vector2Int Footprint { get; }
        public bool Walkable { get; }
        public float SurfaceHeight { get; }
    }
    #endregion
    
    #region Avatars
    // One catalog entry: which sheet a species + class combination uses. Empty species or class = any.
    [Serializable]
    public struct AvatarSheetEntry
    {
        [Tooltip("Empty = any species.")]
        [SerializeField] private SpeciesData species;
        [Tooltip("Empty = any class.")]
        [SerializeField] private ClassData classData;
        [SerializeField] private AdventurerSpriteSheet sheet;

        public SpeciesData Species => species;
        public ClassData Class => classData;
        public AdventurerSpriteSheet Sheet => sheet;

        // −1 if it doesn't apply to this combination; otherwise 2 = exact, 1 = one side matched, 0 = matches anyone.
        public int Specificity(SpeciesData forSpecies, ClassData forClass)
        {
            if (sheet == null)
                return -1;
            if (species != null && species != forSpecies)
                return -1;
            if (classData != null && classData != forClass)
                return -1;
            return (species ? 1 : 0) + (classData ? 1 : 0);
        }
    }
    
    // One frame of the walk bob: lift and sway sideways (sheet pixels), lean (degrees, + = toward the sway side).
    // NOTE: default = standing still.
    public readonly struct AvatarBobPose
    {
        public int LiftPixels { get; }
        public int SwayPixels { get; }
        public float LeanDegrees { get; }

        public AvatarBobPose(int liftPixels, int swayPixels, float leanDegrees)
        {
            LiftPixels = liftPixels;
            SwayPixels = swayPixels;
            LeanDegrees = leanDegrees;
        }
    }
    
    // One avatar as the sidestep solver sees it this frame: its path position, where it's heading, and whether it's walking.
    public readonly struct SidestepAgent
    {
        public AdventurerAvatar Avatar { get; }
        public Vector3 Position { get; }   // NOTE: The PATH position (not the drawn one).
        public Vector3 Direction { get; }  // NOTE: Normalized, flat (XZ); zero = standing still.

        public SidestepAgent(AdventurerAvatar avatar, Vector3 position, Vector3 direction)
        {
            Avatar = avatar;
            Position = position;
            Direction = direction;
        }

        public bool IsWalking => Direction.sqrMagnitude > 0.0001f;

        // The walker's right, flat (Unity is left-handed: forward +Z → right +X).
        public Vector3 Right => new(Direction.z, 0f, -Direction.x);
    }
    #endregion
    
    #region Risks
    // What a quest did to one member: died, or an injury with its recovery days (None = unharmed).
    public readonly struct RiskResult
    {
        public RiskResult(Adventurer adventurer, bool died, InjurySeverity injury, int recoveryDays)
        {
            Adventurer = adventurer;
            Died = died;
            Injury = injury;
            RecoveryDays = recoveryDays;
        }

        public Adventurer Adventurer { get; }
        public bool Died { get; }
        public InjurySeverity Injury { get; }
        public int RecoveryDays { get; }
    }
    #endregion
    
    #region Parties
    // A party as stored in game.json.
    [Serializable]
    public struct SavedParty
    {
        [SerializeField] private int id;
        [SerializeField] private string name;
        [SerializeField] private int[] memberIds;
        [SerializeField] private int sharedSuccesses;
        [SerializeField] private int failStreak;
        
        public SavedParty(int id, string name, int[] memberIds, int sharedSuccesses, int failStreak)
        {
            this.id = id;
            this.name = name;
            this.memberIds = memberIds;
            this.sharedSuccesses = sharedSuccesses;
            this.failStreak = failStreak;
        }

        public int Id => id;
        public string Name => name;
        public int[] MemberIds => memberIds ?? Array.Empty<int>();
        public int SharedSuccesses => sharedSuccesses;
        public int FailStreak => failStreak;
    }
    
    // A group's successes together while not in a "party" (forms one at the threshold).
    [Serializable]
    public struct SavedLineup
    {
        [SerializeField] private string key;
        [SerializeField] private int successes;

        public SavedLineup(string key, int successes)
        {
            this.key = key;
            this.successes = successes;
        }

        // Sorted member ids, comma-separated ("3,7,12").
        public string Key => key;
        public int Successes => successes;
    }
    #endregion
    
    #region Lodging
    // Where an adventurer sleeps, as stored in game.json (room id; 0 = outside the guild).
    [Serializable]
    public struct SavedLodging
    {
        [SerializeField] private int adventurerId;
        [SerializeField] private int roomId;

        public SavedLodging(int adventurerId, int roomId)
        {
            this.adventurerId = adventurerId;
            this.roomId = roomId;
        }

        public int AdventurerId => adventurerId;
        public int RoomId => roomId;
    }
    
    // Which bed an adventurer sleeps in, as stored in game.json (the bed's item id).
    [Serializable]
    public struct SavedBed
    {
        [SerializeField] private int adventurerId;
        [SerializeField] private int bedId;

        public SavedBed(int adventurerId, int bedId)
        {
            this.adventurerId = adventurerId;
            this.bedId = bedId;
        }
        
        public int AdventurerId => adventurerId;
        public int BedId => bedId;
    }
    #endregion
    
    #region Advancement
    // Whether an adventurer can start a class trial now: the classes they can choose, the fee, or why not.
    public readonly struct AdvancementCheck
    {
        private AdvancementCheck(bool canAdvance, bool atCap, IReadOnlyList<ClassData> options, long fee, string reason)
        {
            CanAdvance = canAdvance;
            IsAtClassCap = atCap;
            Options = options;
            Fee = fee;
            Reason = reason;
        }

        public bool CanAdvance { get; }

        // True when they've reached their class's level and rank caps (advancement is the way forward).
        public bool IsAtClassCap { get; }

        // The upgrades the guild's rank allows (empty when blocked).
        public IReadOnlyList<ClassData> Options { get; }
        public long Fee { get; }
        public string Reason { get; }

        public static AdvancementCheck NotAtCap() => new(false, false, Array.Empty<ClassData>(), 0, string.Empty);
        public static AdvancementCheck Blocked(long fee, string reason) => new(false, true, Array.Empty<ClassData>(), fee, reason);
        public static AdvancementCheck Eligible(IReadOnlyList<ClassData> options, long fee) => new(true, true, options, fee, string.Empty);
    }
    #endregion
    
    #region Speech
    // One topic's lines in the speech library.
    [Serializable]
    public struct SpeechLineSet
    {
        [SerializeField] private SpeechTopic topic;
        [SerializeField] private string[] lines;

        public SpeechLineSet(SpeechTopic topic, params string[] lines)
        {
            this.topic = topic;
            this.lines = lines;
        }

        public SpeechTopic Topic => topic;
        public IReadOnlyList<string> Lines => lines ?? Array.Empty<string>();
    }

    // A line an adventurer wants to say (times in in-game minutes).
    // NOTE: WaitsForArrival = kept while the speaker is away (quest results, level-ups, injuries); otherwise the request is
    // dropped as soon as their avatar is gone.
    public readonly struct SpeechRequest
    {
        public int AdventurerId { get; }
        public SpeechTopic Topic { get; }
        public int Priority { get; }
        public long ShowAtMinute { get; }
        public long ExpiresAtMinute { get; }
        public bool WaitsForArrival { get; }

        public SpeechRequest(int adventurerId, SpeechTopic topic, int priority, long showAtMinute, long expiresAtMinute,
            bool waitsForArrival)
        {
            AdventurerId = adventurerId;
            Topic = topic;
            Priority = priority;
            ShowAtMinute = showAtMinute;
            ExpiresAtMinute = expiresAtMinute;
            WaitsForArrival = waitsForArrival;
        }
    }
    #endregion
    
    #region Tutorial
    // One room the start tutorial builds: which facility, where (grid origin) and how it's turned (0–3 = 0°–270°).
    [Serializable]
    public struct TutorialPlacement
    {
        [SerializeField] private FacilityData facility;
        [SerializeField] private Vector2Int origin;
        [SerializeField, Range(0, 3)] private int rotation;

        public FacilityData Facility => facility;
        public Vector2Int Origin => origin;
        public int Rotation => rotation & 3;
    }
    
    // What the tutorial overlay shows this frame: the instruction (null = no box), the Next label (null = no button) and the
    // spotlight (panel space).
    public readonly struct TutorialFrame
    {
        public string Text { get; }
        public string NextLabel { get; }
        public bool HasHighlight { get; }
        public Rect Highlight { get; }

        // NOTE: The controls card under the text (null = none). A new list per step — the box rebuilds its rows only when
        // the list changes.
        public IReadOnlyList<ControlEntry> Controls { get; }

        public TutorialFrame(string text, string nextLabel, bool hasHighlight, Rect highlight,
            IReadOnlyList<ControlEntry> controls = null)
        {
            Text = text;
            NextLabel = nextLabel;
            HasHighlight = hasHighlight;
            Highlight = highlight;
            Controls = controls;
        }

        // Blocks the UI and shows nothing (between steps).
        public static TutorialFrame BlockOnly => new(null, null, false, default);
    }
    
    // A room guide (after the start tutorial): which room, when it's announced (guild rank, and whether it waits until the
    // guild can afford it), the goal line, and its two messages.
    [Serializable]
    public struct RoomGuide
    {
        [SerializeField] private FacilityData facility;

        [Tooltip("Announced from this guild rank (the room must also be unlocked and under its limit).")]
        [SerializeField] private GuildRank minRank;

        [Tooltip("Also wait until the guild can afford the room.")]
        [SerializeField] private bool needsGold;

        [Tooltip("The goal line under the HUD bar. Empty = \"Build a <room>\".")]
        [SerializeField] private string goal;

        [Tooltip("Shown once, when the room can be built.")]
        [SerializeField, TextArea(2, 4)] private string intro;

        [Tooltip("Shown once, when the first one is finished.")]
        [SerializeField, TextArea(2, 4)] private string built;

        public FacilityData Facility => facility;
        public GuildRank MinRank => minRank;
        public bool NeedsGold => needsGold;
        public string Intro => intro;
        public string Built => built;

        public string Goal => string.IsNullOrWhiteSpace(goal) && facility != null ? $"Build a {facility.DisplayName}" : goal;

        // Saved in the slot's completed guides once done.
        public string Id => facility != null ? facility.Id : string.Empty;
    }

    // One room-guide popup: a title and its message.
    public readonly struct RoomGuideMessage
    {
        public string Title { get; }
        public string Body { get; }

        public RoomGuideMessage(string title, string body)
        {
            Title = title;
            Body = body;
        }
    }
    #endregion
    
    #region Satisfaction
    // One fading memory: full amount at the start, linearly down to 0 at the end (in-game minutes). Saved as is.
    [Serializable]
    public struct MoodMemory
    {
        [SerializeField] private MoodReason reason;
        [SerializeField] private float amount;
        [SerializeField] private long startedAt;
        [SerializeField] private long endsAt;

        public MoodMemory(MoodReason reason, float amount, long startedAt, long endsAt)
        {
            this.reason = reason;
            this.amount = amount;
            this.startedAt = startedAt;
            this.endsAt = endsAt;
        }

        public MoodReason Reason => reason;
        public float Amount => amount;
        public long StartedAt => startedAt;
        public long EndsAt => endsAt;

        // Its value now (0 once it has faded).
        public float ValueAt(long nowMinutes)
        {
            if (nowMinutes >= endsAt || endsAt <= startedAt)
                return 0f;
            if (nowMinutes <= startedAt)
                return amount;
            return amount * (endsAt - nowMinutes) / (endsAt - startedAt);
        }
    }

    // One reason behind a mood right now and its points (for the details pane and debug).
    public readonly struct MoodEntry
    {
        public MoodReason Reason { get; }
        public float Value { get; }

        public MoodEntry(MoodReason reason, float value)
        {
            Reason = reason;
            Value = value;
        }
    }

    // A memory's tuning: its points at the start and how many in-game days it takes to fade.
    [Serializable]
    public struct MoodEventValue
    {
        [SerializeField] private MoodReason reason;
        [Tooltip("Satisfaction points at the start (negative = upsetting). Pay: points per 10% away from the fair share. " +
                 "Injured: points for a Serious injury (Light ×0.5, Grave ×1.5).")]
        [SerializeField] private float amount;
        [Tooltip("In-game days it takes to fade to nothing.")]
        [SerializeField, Min(0f)] private float days;

        public MoodEventValue(MoodReason reason, float amount, float days)
        {
            this.reason = reason;
            this.amount = amount;
            this.days = days;
        }

        public MoodReason Reason => reason;
        public float Amount => amount;
        public long DurationMinutes => (long)(Math.Max(0f, days) * GameCalendar.MinutesPerDay);
    }

    // One member's saved mood: memories and the dawn counters.
    [Serializable]
    public struct SavedMood
    {
        [SerializeField] private int adventurerId;
        [SerializeField] private MoodMemory[] memories;
        [SerializeField] private int idleDays;
        [SerializeField] private int miserableDays;

        public SavedMood(int adventurerId, MoodMemory[] memories, int idleDays, int miserableDays)
        {
            this.adventurerId = adventurerId;
            this.memories = memories;
            this.idleDays = idleDays;
            this.miserableDays = miserableDays;
        }

        public int AdventurerId => adventurerId;
        public MoodMemory[] Memories => memories ?? Array.Empty<MoodMemory>();
        public int IdleDays => idleDays;
        public int MiserableDays => miserableDays;
    }
    
    // A mood at a glance: the score now and its level.
    public readonly struct MoodSnapshot
    {
        public float Score { get; }
        public SatisfactionLevel Level { get; }

        public MoodSnapshot(float score, SatisfactionLevel level)
        {
            Score = score;
            Level = level;
        }
    }
    #endregion
    
    #region Text Limits
    // A text box measured in characters of the monospace pixel font: the text element's width, how many lines it shows, and
    // the font size it's drawn at (12px unless set).
    public readonly struct TextBox
    {
        public TextBox(string label, float width, int maxLines, float fontSize = TextLimits.BaseFontSize)
        {
            Label = label;
            Width = width;
            MaxLines = Mathf.Max(1, maxLines);
            FontSize = fontSize > 0f ? fontSize : TextLimits.BaseFontSize;
        }

        public string Label { get; }

        // NOTE: The OutlinedText element's width in UI px, its gutter included (what the USS sizes).
        public float Width { get; }
        public int MaxLines { get; }
        public float FontSize { get; }
        public int CharsPerLine => TextFit.CharsPerLine(Width, FontSize);

        // NOTE: The USS max-height that shows MaxLines lines at this font size.
        public float Height => MaxLines * TextFit.LineHeightAt(FontSize);

        // NOTE: One-line boxes never wrap (they clip), so they compare the longest line in characters; the others count
        // wrapped lines. used is in those same units.
        public bool Fits(string text, out int used)
        {
            if (MaxLines == 1)
            {
                used = TextFit.LongestLine(text);
                return used <= CharsPerLine;
            }

            used = TextFit.CountLines(text, CharsPerLine);
            return used <= MaxLines;
        }

        public string Usage(int used) =>
            MaxLines == 1 ? $"{used}/{CharsPerLine} characters" : $"{used}/{MaxLines} lines of {CharsPerLine} characters";
    }
    #endregion
    
    #region Log Book
    // One office log book entry: when (total game minutes), what it's about, how it reads, and the text. Saved as is.
    [Serializable]
    public struct LogEntry
    {
        [SerializeField] private long minutes;
        [SerializeField] private LogCategory category;
        [SerializeField] private LogTone tone;
        [SerializeField] private string text;

        public LogEntry(long minutes, LogCategory category, LogTone tone, string text)
        {
            this.minutes = minutes;
            this.category = category;
            this.tone = tone;
            this.text = text;
        }

        public long Minutes => minutes;
        public LogCategory Category => category;
        public LogTone Tone => tone;
        public string Text => text ?? string.Empty;
    }

    // One row of the log book's list: a day header ("Spring 4, Year 1") or an entry ("14:00" + its text).
    public readonly struct LogLine
    {
        public LogLine(bool isHeader, string time, string text, LogTone tone)
        {
            IsHeader = isHeader;
            Time = time;
            Text = text;
            Tone = tone;
        }

        public bool IsHeader { get; }
        public string Time { get; }
        public string Text { get; }
        public LogTone Tone { get; }
    }
    #endregion
}