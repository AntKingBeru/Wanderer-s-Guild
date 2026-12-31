using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    [DefaultExecutionOrder(-101)]
    public class GameConfig : Singleton<GameConfig>
    {
        [SerializeField] private SceneSettings scenes = new();
        [SerializeField] private TransitionSettings transitions = new();
        [SerializeField] private TweeningSettings tweening = new();
        [SerializeField] private InputBindingSettings inputBindings = new();
        [SerializeField] private ControlsSettings controls = new();
        [SerializeField] private PlatformSettings platform = new();
        [SerializeField] private PlayerSettingsConfig playerSettings = new();
        [SerializeField] private DisplaySettingsConfig displaySettings = new();
        [SerializeField] private SaveSlotSettings saveSlots = new();
        [SerializeField] private UIScaleSettings uiScale = new();
        [SerializeField] private AudioMixerSettings audioMixer = new();
        [SerializeField] private MusicSettings music = new();
        [SerializeField] private UISoundSettings uiSounds = new();
        [SerializeField] private SplashSettings splash = new();
        [SerializeField] private TitleScreenSettings titleScreen = new();
        [SerializeField] private CameraPanSettings cameraPan = new();
        [SerializeField] private ParallaxSettings parallax = new();
        [SerializeField] private PupilFollowSettings pupilFollow = new();
        [SerializeField] private TitleCharacterReactionSettings titleCharacterReactions = new();
        [SerializeField] private MenuButtonSettings menuButtons = new();
        [SerializeField] private MenuEntranceSettings menuEntrance = new();
        [SerializeField] private PanelTransitionSettings panelTransitions = new();
        [SerializeField] private CreditsSettings credits = new();
        [SerializeField] private IntroSettings intro = new();
        [SerializeField] private NewGuildSettings newGuild = new();
        [SerializeField] private TimeSettings time = new();
        [SerializeField] private LightingSettings lighting = new();
        [SerializeField] private SaveGameSettings saveGame = new();
        [SerializeField] private GuildRankSettings guildRanks = new();
        [SerializeField] private ReputationSettings reputation = new();
        [SerializeField] private GuildHudSettings guildHud = new();
        [SerializeField] private RequestSettings requests = new();
        [SerializeField] private ApplicationSettings applications = new();
        [SerializeField] private QuestSettings quests = new();
        [SerializeField] private QuestClipboardSettings questClipboard = new();
        [SerializeField] private QuestPanelSettings questPanel = new();
        [SerializeField] private AdventurerSettings adventurers = new();
        [SerializeField] private PromotionSettings promotion = new();
        [SerializeField] private RecruitmentSettings recruitment = new();
        [SerializeField] private WorldViewSettings worldView = new();
        [SerializeField] private GuildCameraSettings guildCamera = new();
        [SerializeField] private InteractionSettings interaction = new();
        [SerializeField] private FacilitySettings facilities = new();
        //
        [SerializeField] private BuildModeSettings buildMode = new();
        [SerializeField] private BuildSettings build = new();
        [SerializeField] private BuildViewSettings buildViews = new();
        [SerializeField] private BuildToolSettings buildTools = new();
        //
        [SerializeField] private EquipmentSettings equipment = new();
        [SerializeField] private TavernSettings tavern = new();
        [SerializeField] private AlchemySettings alchemy = new();
        [SerializeField] private AvatarSettings avatars = new();
        [SerializeField] private InjurySettings injuries = new();
        [SerializeField] private PartySettings parties = new();
        [SerializeField] private LodgingSettings lodging = new();
        [SerializeField] private QuestRecallSettings questRecall = new();
        [SerializeField] private AdvancementSettings advancement = new();
        [SerializeField] private DoorSettings doors = new();
        [SerializeField] private InteriorLightSettings interiorLightSettings = new();
        [SerializeField] private SpeechSettings speech = new();
        [SerializeField] private AttentionMarkerSettings attentionMarkers = new();
        [SerializeField] private ProcessionSettings processions = new();
        [SerializeField] private NavigationSettings navigation = new();
        [SerializeField] private AvatarBobSettings avatarBob = new();
        [SerializeField] private AvatarSidestepSettings avatarSidestep = new();
        [SerializeField] private TutorialSettings tutorial = new();
        [SerializeField] private SatisfactionSettings satisfaction = new();
        [SerializeField] private LogBookSettings logBook = new();

        public SceneSettings Scenes => scenes;
        public TransitionSettings Transitions => transitions;
        public TweeningSettings Tweening => tweening;
        public InputBindingSettings InputBindings => inputBindings;
        public ControlsSettings Controls => controls;
        public PlatformSettings Platform => platform;
        public PlayerSettingsConfig PlayerSettings => playerSettings;
        public DisplaySettingsConfig DisplaySettings => displaySettings;
        public SaveSlotSettings SaveSlots => saveSlots;
        public UIScaleSettings UIScale => uiScale;
        public AudioMixerSettings AudioMixer => audioMixer;
        public MusicSettings Music => music;
        public UISoundSettings UISounds => uiSounds;
        public SplashSettings Splash => splash;
        public TitleScreenSettings TitleScreen => titleScreen;
        public CameraPanSettings CameraPan => cameraPan;
        public ParallaxSettings Parallax => parallax;
        public PupilFollowSettings PupilFollow => pupilFollow;
        public TitleCharacterReactionSettings TitleCharacterReactions => titleCharacterReactions;
        public MenuButtonSettings MenuButtons => menuButtons;
        public MenuEntranceSettings MenuEntrance => menuEntrance;
        public PanelTransitionSettings PanelTransitions => panelTransitions;
        public CreditsSettings Credits => credits;
        public IntroSettings Intro => intro;
        public NewGuildSettings NewGuild => newGuild;
        public TimeSettings Time => time;
        public LightingSettings Lighting => lighting;
        public SaveGameSettings SaveGame => saveGame;
        public GuildRankSettings GuildRanks => guildRanks;
        public ReputationSettings Reputation => reputation;
        public GuildHudSettings GuildHud => guildHud;
        public RequestSettings Requests => requests;
        public ApplicationSettings Applications => applications;
        public QuestSettings Quests => quests;
        public QuestClipboardSettings QuestClipboard => questClipboard;
        public QuestPanelSettings QuestPanel => questPanel;
        public AdventurerSettings Adventurers => adventurers;
        public PromotionSettings Promotion => promotion;
        public RecruitmentSettings Recruitment => recruitment;
        public WorldViewSettings WorldView => worldView;
        public GuildCameraSettings GuildCamera => guildCamera;
        public InteractionSettings Interaction => interaction;
        public FacilitySettings Facilities => facilities;
        //
        public BuildModeSettings BuildMode => buildMode;
        public BuildSettings Build => build;
        public BuildViewSettings BuildViews => buildViews;
        public BuildToolSettings BuildTools => buildTools;
        //
        public EquipmentSettings Equipment => equipment;
        public TavernSettings Tavern => tavern;
        public AlchemySettings Alchemy => alchemy;
        public AvatarSettings Avatars => avatars;
        public InjurySettings Injuries => injuries;
        public PartySettings Parties => parties;
        public LodgingSettings Lodging => lodging;
        public QuestRecallSettings QuestRecall => questRecall;
        public AdvancementSettings Advancement => advancement;
        public DoorSettings Doors => doors;
        public InteriorLightSettings InteriorLights => interiorLightSettings;
        public SpeechSettings Speech => speech;
        public AttentionMarkerSettings AttentionMarkers => attentionMarkers;
        public ProcessionSettings Processions => processions;
        public NavigationSettings Navigation => navigation;
        public AvatarBobSettings AvatarBob => avatarBob;
        public AvatarSidestepSettings AvatarSidestep => avatarSidestep;
        public TutorialSettings Tutorial => tutorial;
        public SatisfactionSettings Satisfaction => satisfaction;
        public LogBookSettings LogBook => logBook;
    }
    
    #region Scene Management
    [Serializable]
    public class SceneSettings
    {
        [Tooltip("Scene the bootstrapper hands off to once booting finishes.")]
        [SerializeField] private SceneId firstSceneAfterBoot = SceneId.MainMenu;

        [SerializeField] private SceneEntry[] entries =
        {
            new(SceneId.Bootstrap, "Bootstrap"),
            new(SceneId.MainMenu, "MainMenu"),
            new(SceneId.Intro, "Intro"),
            new(SceneId.Game, "Game")
        };

        public SceneId FirstSceneAfterBoot => firstSceneAfterBoot;

        //Returns the Build Profile scene name for an id, or null when it isn't mapped.
        public string GetSceneName(SceneId id)
        {
            return (from entry in entries where entry.Id == id select entry.SceneName).FirstOrDefault();
        }
    }
    #endregion
    
    #region Transitions
    [Serializable]
    public class TransitionSettings
    {
        [SerializeField, Min(0f)] private float fadeOutDuration = 0.5f;
        [SerializeField, Min(0f)] private float fadeInDuration = 0.75f;
        [SerializeField] private Ease fadeEase = Ease.InOutSine;

        public float FadeOutDuration => fadeOutDuration;
        public float FadeInDuration => fadeInDuration;
        public Ease FadeEase => fadeEase;
    }
    #endregion
    
    #region Tweening
    [Serializable]
    public class TweeningSettings
    {
        [SerializeField] private bool useSafeMode = true;
        [SerializeField] private LogBehaviour logBehaviour = LogBehaviour.ErrorsOnly;
        [SerializeField, Min(1)] private int tweenersCapacity = 200;
        [SerializeField, Min(1)] private int sequencesCapacity = 50;

        public bool UseSafeMode => useSafeMode;
        public LogBehaviour LogBehaviour => logBehaviour;
        public int TweenersCapacity => tweenersCapacity;
        public int SequencesCapacity => sequencesCapacity;
    }
    #endregion
    
    #region Input
    // NOTE: Named InputBindingSettings to avoid clashing with UnityEngine.InputSystem.InputSettings.
    [Serializable]
    public class InputBindingSettings
    {
        [Tooltip("Button — <Keyboard>/escape. Pressed: skips the studio splash. Held: skips cutscenes.")]
        [SerializeField] private InputActionReference skip;

        [Tooltip("Button — <Keyboard>/anyKey + <Mouse>/left, right, middle buttons. Dismisses the title screen, advances cutscenes.")]
        [SerializeField] private InputActionReference anyKey;

        [Tooltip("Value (Vector2) — <Pointer>/position. Feeds PointerTracker.")]
        [SerializeField] private InputActionReference point;
        
        [Tooltip("Button — <Keyboard>/space. Pauses, or resumes at the last speed.")]
        [SerializeField] private InputActionReference togglePause;

        [Tooltip("Button — <Keyboard>/1. Normal speed.")]
        [SerializeField] private InputActionReference speedNormal;

        [Tooltip("Button — <Keyboard>/2. Fast speed.")]
        [SerializeField] private InputActionReference speedFast;

        [Tooltip("Button — <Keyboard>/3. Very fast speed.")]
        [SerializeField] private InputActionReference speedVeryFast;
        
        [Tooltip("Button — <Keyboard>/escape (Game map). Opens the in-game pause menu.")]
        [SerializeField] private InputActionReference pauseMenu;
        
        [Tooltip("Value (Vector2) — WASD + arrow-key composites (Game map). Pans the guild camera.")]
        [SerializeField] private InputActionReference cameraMove;

        [Tooltip("Button — <Mouse>/middleButton (Game map). Held: drag-pans the guild camera (with Point).")]
        [SerializeField] private InputActionReference cameraDrag;

        [Tooltip("Value (Axis) — 1D composite: negative <Keyboard>/q, positive <Keyboard>/e (Game map). Rotates 90°.")]
        [SerializeField] private InputActionReference cameraRotate;

        [Tooltip("Value (Axis) — <Mouse>/scroll/y (Game map). Zooms the guild camera (sign only).")]
        [SerializeField] private InputActionReference cameraZoom;
        
        [Tooltip("Button — <Mouse>/leftButton (Game map). Clicks the hovered guild object (opens its screen).")]
        [SerializeField] private InputActionReference worldClick;
        
        [Tooltip("Button — <Keyboard>/b (Game map). Opens / closes build mode.")]
        [SerializeField] private InputActionReference buildMode;

        [Tooltip("Button — <Keyboard>/r (Game map). Rotates the build ghost 90°.")]
        [SerializeField] private InputActionReference buildRotate;

        [Tooltip("Button — <Mouse>/rightButton (Game map). Deselects the facility being placed.")]
        [SerializeField] private InputActionReference buildCancel;
        
        [Tooltip("Button — <Keyboard>/i (Game map). Build mode: opens / closes the item menu.")]
        [SerializeField] private InputActionReference buildItems;
        
        [Tooltip("Button — <Keyboard>/z (Game map). Build mode: picks the Wall tool (again: puts it down).")]
        [SerializeField] private InputActionReference buildToolWall;

        [Tooltip("Button — <Keyboard>/x (Game map). Build mode: picks the Door tool.")]
        [SerializeField] private InputActionReference buildToolDoor;

        [Tooltip("Button — <Keyboard>/g (Game map). Build mode: picks the Guild Door tool.")]
        [SerializeField] private InputActionReference buildToolGuildDoor;

        [Tooltip("Button — <Keyboard>/delete + <Keyboard>/backspace (Game map). Build mode: Remove mode.")]
        [SerializeField] private InputActionReference buildToolRemove;

        public InputActionReference Skip => skip;
        public InputActionReference AnyKey => anyKey;
        public InputActionReference Point => point;
        public InputActionReference TogglePause => togglePause;
        public InputActionReference SpeedNormal => speedNormal;
        public InputActionReference SpeedFast => speedFast;
        public InputActionReference SpeedVeryFast => speedVeryFast;
        public InputActionReference PauseMenu => pauseMenu;
        public InputActionReference CameraMove => cameraMove;
        public InputActionReference CameraDrag => cameraDrag;
        public InputActionReference CameraRotate => cameraRotate;
        public InputActionReference CameraZoom => cameraZoom;
        public InputActionReference WorldClick => worldClick;
        public InputActionReference BuildMode => buildMode;
        public InputActionReference BuildRotate => buildRotate;
        public InputActionReference BuildCancel => buildCancel;
        public InputActionReference BuildItems => buildItems;
        public InputActionReference BuildToolWall => buildToolWall;
        public InputActionReference BuildToolDoor => buildToolDoor;
        public InputActionReference BuildToolGuildDoor => buildToolGuildDoor;
        public InputActionReference BuildToolRemove => buildToolRemove;
    }
    
    [Serializable]
    public class ControlsSettings
    {
        [Tooltip("The Options › Controls list, top to bottom.")]
        [SerializeField] private ControlEntry[] entries = Array.Empty<ControlEntry>();

        public IReadOnlyList<ControlEntry> Entries => entries ?? Array.Empty<ControlEntry>();
        
        // The entries on one tutorial controls card, in list order (blank labels skipped).
        public void EntriesIn(ControlGroup group, List<ControlEntry> into)
        {
            into.Clear();
            into.AddRange(Entries.Where(entry => entry.Group == group && !string.IsNullOrWhiteSpace(entry.Label)));
        }
    }
    #endregion
    
    #region Settings
    // NOTE: "Player settings" = the player's own Options choices (not Unity's PlayerSettings).
    [Serializable]
    public class PlayerSettingsConfig
    {
        [Tooltip("Settings file name inside Application.persistentDataPath.")]
        [SerializeField] private string fileName = "settings.json";

        [Tooltip("Volume sliders move in steps of this many percent.")]
        [SerializeField, Range(1, 25)] private int volumeStep = 5;

        [SerializeField, Range(0, 100)] private int defaultMasterVolume = 100;
        [SerializeField, Range(0, 100)] private int defaultMusicVolume = 80;
        [SerializeField, Range(0, 100)] private int defaultSfxVolume = 80;
        [SerializeField, Range(0, 100)] private int defaultCharacterVolume = 80;
        
        [Tooltip("Keep the audio playing while the game isn't focused (only matters while it keeps running — Run Unfocused).")]
        [SerializeField] private bool defaultPlayInBackground = true;

        public string FileName => fileName;
        public int VolumeStep => volumeStep;
        public bool DefaultPlayInBackground => defaultPlayInBackground;

        public int DefaultVolume(AudioChannel channel) => channel switch
        {
            AudioChannel.Master => defaultMasterVolume,
            AudioChannel.Music => defaultMusicVolume,
            AudioChannel.Sfx => defaultSfxVolume,
            AudioChannel.Character => defaultCharacterVolume,
            _ => 100
        };
    }
    
    [Serializable]
    public class DisplaySettingsConfig
    {
        [SerializeField] private WindowModeSetting defaultWindowMode = WindowModeSetting.Borderless;
        [SerializeField] private bool defaultVSync = true;

        [Tooltip("FPS limit choices in slider order. 0 = Unlimited.")]
        [SerializeField] private int[] fpsLimits = { 30, 60, 90, 120, 144, 165, 240, 0 };
        [SerializeField, Min(0)] private int defaultFpsLimitIndex = 7;

        [SerializeField, Range(0, 100)] private int defaultBrightness = 50;
        [Tooltip("Brightness slider moves in steps of this much.")]
        [SerializeField, Range(1, 25)] private int brightnessStep = 5;
        [Tooltip("Exposure (EV) at brightness 0 / 100 is minus / plus this. 50 = no change.")]
        [SerializeField, Min(0.1f)] private float maxExposure = 1f;
        [Tooltip("Priority of the global brightness Volume; keep above every scene Volume.")]
        [SerializeField] private float brightnessVolumePriority = 100f;

        [Tooltip("Seconds before a resolution/window/monitor change reverts unless the player keeps it.")]
        [SerializeField, Min(1)] private int keepPromptSeconds = 10;

        [Tooltip("Seconds between FPS counter updates (averaged over that window).")]
        [SerializeField, Min(0.1f)] private float fpsCounterInterval = 0.5f;
        
        [Tooltip("Keep the game running while its window (or the browser) isn't focused.")]
        [SerializeField] private bool defaultRunInBackground;

        public WindowModeSetting DefaultWindowMode => defaultWindowMode;
        public bool DefaultVSync => defaultVSync;
        public int FpsLimitCount => fpsLimits?.Length ?? 0;
        public int DefaultFpsLimitIndex => Mathf.Clamp(defaultFpsLimitIndex, 0, Mathf.Max(0, FpsLimitCount - 1));
        public int DefaultBrightness => defaultBrightness;
        public int BrightnessStep => brightnessStep;
        public float MaxExposure => maxExposure;
        public float BrightnessVolumePriority => brightnessVolumePriority;
        public int KeepPromptSeconds => keepPromptSeconds;
        public float FpsCounterInterval => fpsCounterInterval;
        public bool DefaultRunInBackground => defaultRunInBackground;

        // The FPS limit at a slider index; 0 means Unlimited.
        public int FpsLimitAt(int index) =>
            FpsLimitCount == 0 ? 0 : fpsLimits[Mathf.Clamp(index, 0, FpsLimitCount - 1)];
    }
    
    // One line of the Options › Controls list: what it does, the action its keys come from, and optional key text.
    [Serializable]
    public struct ControlEntry
    {
        [SerializeField] private string label;
        [SerializeField] private InputActionReference action;
        [Tooltip("Shown instead of the action's own key text (e.g. \"WASD / Arrows\"). Empty = read from the action.")]
        [SerializeField] private string keysOverride;
        [Tooltip("Which tutorial controls card lists it (Camera, Time, Menus, Building).")]
        [SerializeField] private ControlGroup group;

        public string Label => label;
        public ControlGroup Group => group;

        // NOTE: From the action itself (so future rebinding updates it), unless an override is given.
        public string KeysText()
        {
            if (!string.IsNullOrWhiteSpace(keysOverride))
                return keysOverride;

            var inputAction = action != null ? action.action : null;
            return inputAction != null ? inputAction.GetBindingDisplayString() : "-";
        }
    }
    #endregion
    
    #region Save Slots
    [Serializable]
    public class SaveSlotSettings
    {
        [Tooltip("Number of save slots (one guild per slot).")]
        [SerializeField, Range(1, 10)] private int slotCount = 5;

        [Tooltip("Folder inside Application.persistentDataPath holding one sub-folder per slot.")]
        [SerializeField] private string rootFolder = "saves";
        [SerializeField] private string headerFileName = "header.json";
        [SerializeField] private string thumbnailFileName = "thumbnail.png";

        [Tooltip("The full game state of a slot (time, play time, and later every system's data).")]
        [SerializeField] private string gameFileName = "game.json";

        [Tooltip("Pixel size of slot thumbnails (shown at 32×18 UI pixels).")]
        [SerializeField] private Vector2Int thumbnailSize = new(64, 36);

        [Tooltip("Scene a new guild starts in.")]
        [SerializeField] private SceneId newGameScene = SceneId.Intro;

        [Tooltip("Scene a loaded guild opens in.")]
        [SerializeField] private SceneId loadedGameScene = SceneId.Game;

        [Tooltip("How the real-world save time is shown (.NET date/time format).")]
        [SerializeField] private string savedAtFormat = "yyyy-MM-dd HH:mm";

        public int SlotCount => slotCount;
        public string RootFolder => string.IsNullOrWhiteSpace(rootFolder) ? "saves" : rootFolder;
        public string HeaderFileName => headerFileName;
        public string ThumbnailFileName => thumbnailFileName;
        public string GameFileName => string.IsNullOrWhiteSpace(gameFileName) ? "game.json" : gameFileName;
        public Vector2Int ThumbnailSize => thumbnailSize;
        public SceneId NewGameScene => newGameScene;
        public SceneId LoadedGameScene => loadedGameScene;
        public string SavedAtFormat => savedAtFormat;
    }
    #endregion
    
    #region Saving
    [Serializable]
    public class SaveGameSettings
    {
        [Tooltip("Save automatically at the start of every in-game day.")]
        [SerializeField] private bool autosaveAtDayStart = true;

        [Tooltip("Save when the game closes (also when Play Mode stops in the Editor).")]
        [SerializeField] private bool saveOnQuit = true;

        [Tooltip("The game camera is rendered at this size, then box-averaged down to the slot thumbnail size.")]
        [SerializeField] private Vector2Int thumbnailRenderSize = new(320, 180);

        [Tooltip("Fade in/out time of the save toast.")]
        [SerializeField, Min(0f)] private float toastFadeDuration = 0.25f;

        [Tooltip("How long \"Saved\" stays up before fading.")]
        [SerializeField, Min(0f)] private float savedToastDuration = 1.5f;

        [Tooltip("How long \"Save failed\" stays up before fading.")]
        [SerializeField, Min(0f)] private float failedToastDuration = 3f;

        public bool AutosaveAtDayStart => autosaveAtDayStart;
        public bool SaveOnQuit => saveOnQuit;
        public Vector2Int ThumbnailRenderSize => thumbnailRenderSize;
        public float ToastFadeDuration => toastFadeDuration;
        public float SavedToastDuration => savedToastDuration;
        public float FailedToastDuration => failedToastDuration;
    }
    #endregion
    
    #region UI
    [Serializable]
    public class UIScaleSettings
    {
        [Tooltip("Base pixel resolution of all UI art. Panels scale by the largest whole number that fits the screen.")]
        [SerializeField] private Vector2Int referenceResolution = new(320, 180);

        [Tooltip("Panel Settings that render pixel-art UI. Each must use Scale Mode: Constant Pixel Size.")]
        [SerializeField] private PanelSettings[] pixelPanels = Array.Empty<PanelSettings>();

        public Vector2Int ReferenceResolution => referenceResolution;
        public PanelSettings[] PixelPanels => pixelPanels;
    }
    #endregion
    
    #region Audio
    [Serializable]
    public class AudioMixerSettings
    {
        [Tooltip("MainMixer with Master › Music, SFX, Character groups.")]
        [SerializeField] private AudioMixer mixer;

        [Tooltip("Exposed volume parameter names (must match the mixer exactly).")]
        [SerializeField] private string masterParameter = "MasterVolume";
        [SerializeField] private string musicParameter = "MusicVolume";
        [SerializeField] private string sfxParameter = "SfxVolume";
        [SerializeField] private string characterParameter = "CharacterVolume";

        public AudioMixer Mixer => mixer;

        public string ParameterFor(AudioChannel channel) => channel switch
        {
            AudioChannel.Master => masterParameter,
            AudioChannel.Music => musicParameter,
            AudioChannel.Sfx => sfxParameter,
            AudioChannel.Character => characterParameter,
            _ => masterParameter
        };
    }
    
        // NOTE: Named MusicSettings to avoid clashing with UnityEngine.AudioSettings.
    [Serializable]
    public class MusicSettings
    {
        [Tooltip("Mixer group music plays through (MainMixer › Music).")]
        [SerializeField] private AudioMixerGroup outputGroup;

        [SerializeField, Min(0f)] private float defaultFadeIn = 1.5f;
        [SerializeField, Min(0f)] private float defaultFadeOut = 1f;
        [Tooltip("Fade-in for the splash track — short, so its first note isn't lost.")]
        [SerializeField, Min(0f)] private float splashFadeIn = 0.2f;

        [Header("Game scene")]
        [Tooltip("The phase the night track starts at; it plays until Dawn. Dusk = from dusk, Night = from night only " +
                 "(Dawn / Day count as Dusk).")]
        [SerializeField] private DayPhase nightMusicFrom = DayPhase.Night;
        [Tooltip("Seconds the day and night tracks crossfade when the phase turns (real time, not game speed).")]
        [SerializeField, Min(0f)] private float dayNightCrossfade = 4f;

        [SerializeField] private MusicTrackEntry[] tracks =
        {
            new(MusicTrackId.Splash, 1f, playOnce: true),
            new(MusicTrackId.MainMenu, 1f),
            new(MusicTrackId.Day, 1f),
            new(MusicTrackId.Night, 1f)
        };

        public AudioMixerGroup OutputGroup => outputGroup;
        public float DefaultFadeIn => defaultFadeIn;
        public float DefaultFadeOut => defaultFadeOut;
        public float SplashFadeIn => splashFadeIn;
        public float DayNightCrossfade => dayNightCrossfade;

        // The game scene's track for this phase. NOTE: Night wraps past midnight, so "from Dusk" = Dusk + Night.
        public MusicTrackId GameTrackFor(DayPhase phase)
        {
            var from = nightMusicFrom < DayPhase.Dusk ? DayPhase.Dusk : nightMusicFrom;
            return phase >= from ? MusicTrackId.Night : MusicTrackId.Day;
        }

        //Finds the entry for a track id. False when the id isn't listed.
        public bool TryGetTrack(MusicTrackId id, out MusicTrackEntry entry)
        {
            foreach (var candidate in tracks)
            {
                if (candidate.Id == id)
                {
                    entry = candidate;
                    return true;
                }
            }

            entry = default;
            return false;
        }
    }
    
    [Serializable]
    public class UISoundSettings
    {
        [Tooltip("Mixer group UI sounds play through (MainMixer › SFX).")]
        [SerializeField] private AudioMixerGroup outputGroup;

        [SerializeField] private UISoundClip hover = new(1f);
        [SerializeField] private UISoundClip click = new(1f);
        [SerializeField] private UISoundClip panelOpen = new(1f);
        [SerializeField] private UISoundClip panelClose = new(1f);

        [Tooltip("Minimum seconds between hover sounds, so sweeping the mouse doesn't machine-gun them.")]
        [SerializeField, Min(0f)] private float hoverCooldown = 0.04f;

        public AudioMixerGroup OutputGroup => outputGroup;
        public UISoundClip Hover => hover;
        public UISoundClip Click => click;
        public UISoundClip PanelOpen => panelOpen;
        public UISoundClip PanelClose => panelClose;
        public float HoverCooldown => hoverCooldown;
    }
    #endregion
    
    #region Bootstrap
    [Serializable]
    public class SplashSettings
    {
        [Tooltip("Match this to Player Settings > Splash Image background for a seamless hand-off.")]
        [SerializeField] private Color backgroundColor = Color.black;

        [SerializeField] private SplashSlide[] slides =
        {
            new("Kobold Brigade", 0.5f, 1f, 1.5f, 1f)
        };

        public Color BackgroundColor => backgroundColor;
        public SplashSlide[] Slides => slides;
    }
    #endregion
    
    #region Main Menu
    [Serializable]
    public class TitleScreenSettings
    {
        [SerializeField, Min(0f)] private float promptFadeOutDuration = 0.4f;
        
        public float PromptFadeOutDuration => promptFadeOutDuration;
    }
    
    [Serializable]
    public class CameraPanSettings
    {
        [SerializeField, Min(0f)] private float duration = 2.5f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        public float Duration => duration;
        public Ease Ease => ease;
    }
    
    [Serializable]
    public class ParallaxSettings
    {
        [Tooltip("World-unit shift of a depth-1 (back-most) layer at the screen edge. Layers get this much overhang.")]
        [SerializeField] private Vector2 maxShift = new(0.4f, 0.25f);

        [Tooltip("Higher = snappier follow. Frame-rate independent.")]
        [SerializeField, Min(0.01f)] private float smoothing = 6f;

        [Tooltip("On: layers move opposite the pointer (looking-around feel). Off: layers follow the pointer.")]
        [SerializeField] private bool moveAgainstPointer = true;

        [Tooltip("On: every layer in a group shares the largest required scale (uniform pixel size, more crop on ultrawide).\n" +
                 "Off: only layers that need it scale up further (less crop, slightly larger pixels on those layers).")]
        [SerializeField] private bool uniformLayerScale = true;

        [Tooltip("How much layers follow the camera during pans (× depth). 0 = flat pan; higher = stronger depth.")]
        [SerializeField, Range(0f, 0.9f)] private float panStrength = 0.3f;

        [Tooltip("Character groups: pointer shift relative to the background (0.5 = half as far).")]
        [SerializeField, Range(0f, 1f)] private float characterPointerStrength = 0.5f;

        [Tooltip("Character groups: follow speed (lower than Smoothing = lazier).")]
        [SerializeField, Min(0.01f)] private float characterSmoothing = 3f;
        
        [Tooltip("Pan joints: how many sprite pixels the upper layer's edge sinks into the lower one (hides hairline seams).")]
        [SerializeField, Range(0f, 4f)] private float panJointOverlapPixels = 1f;

        public Vector2 MaxShift => maxShift;
        public float Smoothing => smoothing;
        public bool MoveAgainstPointer => moveAgainstPointer;
        public bool UniformLayerScale => uniformLayerScale;
        public float PanStrength => panStrength;
        public float PanJointOverlapPixels => panJointOverlapPixels;

        public float PointerStrength(ParallaxMotion motion) => motion == ParallaxMotion.Character ? characterPointerStrength : 1f;
        public float SmoothingFor(ParallaxMotion motion) => motion == ParallaxMotion.Character ? characterSmoothing : smoothing;
    }

    [Serializable]
    public class PupilFollowSettings
    {
        [Tooltip("Furthest a pupil moves from its rest centre, in sprite pixels (x = sideways, y = up/down).")]
        [SerializeField] private Vector2 maxOffsetPixels = new(2f, 1f);

        [Tooltip("Cursor distance (sprite pixels) from an eye's centre at which its pupil reaches the max offset. " +
                 "Keep at or below half the distance between the pupils, so a cursor between the eyes crosses them inward.")]
        [SerializeField, Min(1f)] private float reachPixels = 8f;

        [Tooltip("Higher = snappier eye movement. Frame-rate independent.")]
        [SerializeField, Min(0.01f)] private float smoothing = 12f;

        public Vector2 MaxOffsetPixels => maxOffsetPixels;
        public float ReachPixels => reachPixels;
        public float Smoothing => smoothing;
    }
    
    [Serializable]
    public class TitleCharacterReactionSettings
    {
        [Tooltip("Physics layers the character's click shapes are on.")]
        [SerializeField] private LayerMask clickLayers = ~0;

        [Tooltip("How far a clicked eyebrow rises, in sprite pixels (one pixel per step).")]
        [SerializeField, Range(1, 8)] private int eyebrowRaisePixels = 2;
        [SerializeField, Min(0.01f)] private float eyebrowStepDuration = 0.04f;
        [Tooltip("Time the eyebrow stays fully raised.")]
        [SerializeField, Min(0f)] private float eyebrowHoldDuration = 0.35f;

        [Tooltip("Moustache twitch: whole-pixel offsets shown in order, each for its duration; it returns to rest afterwards.")]
        [SerializeField] private PixelStep[] moustacheTwitch =
        {
            new(new Vector2Int(0, 1), 0.05f),
            new(new Vector2Int(0, 0), 0.05f),
            new(new Vector2Int(1, 0), 0.05f),
            new(new Vector2Int(-1, 0), 0.05f),
            new(new Vector2Int(0, 1), 0.05f)
        };

        public LayerMask ClickLayers => clickLayers;
        public int EyebrowRaisePixels => eyebrowRaisePixels;
        public float EyebrowStepDuration => eyebrowStepDuration;
        public float EyebrowHoldDuration => eyebrowHoldDuration;
        public IReadOnlyList<PixelStep> MoustacheTwitch =>
            moustacheTwitch ?? Array.Empty<PixelStep>();
    }
    
    [Serializable]
    public class MenuButtonSettings
    {
        [Tooltip("Scale while selected (hover or keyboard focus). 1.08 = 8% larger.")]
        [SerializeField, Min(1f)] private float popScale = 1.08f;
        [SerializeField, Min(0f)] private float popDuration = 0.12f;
        [SerializeField] private Ease popEase = Ease.OutBack;

        [Tooltip("Return-to-normal timing when the button loses selection.")]
        [SerializeField, Min(0f)] private float settleDuration = 0.1f;
        [SerializeField] private Ease settleEase = Ease.OutQuad;

        public float PopScale => popScale;
        public float PopDuration => popDuration;
        public Ease PopEase => popEase;
        public float SettleDuration => settleDuration;
        public Ease SettleEase => settleEase;
    }
    
    [Serializable]
    public class MenuEntranceSettings
    {
        [SerializeField, Min(0f)] private float logoDuration = 0.6f;

        [Tooltip("UI pixels the logo settles down from.")]
        [SerializeField, Min(0f)] private float logoDrop = 6f;
        [SerializeField] private Ease logoEase = Ease.OutCubic;

        [Tooltip("Pause after the logo before the first column item starts.")]
        [SerializeField, Min(0f)] private float delayBeforeItems = 0.1f;

        [Tooltip("UI pixels each column item slides in from (from the left).")]
        [SerializeField, Min(0f)] private float itemSlide = 24f;
        [SerializeField, Min(0f)] private float itemDuration = 0.35f;
        [SerializeField, Min(0f)] private float itemStagger = 0.06f;
        [SerializeField] private Ease itemEase = Ease.OutCubic;

        public float LogoDuration => logoDuration;
        public float LogoDrop => logoDrop;
        public Ease LogoEase => logoEase;
        public float DelayBeforeItems => delayBeforeItems;
        public float ItemSlide => itemSlide;
        public float ItemDuration => itemDuration;
        public float ItemStagger => itemStagger;
        public Ease ItemEase => itemEase;
    }
    
    [Serializable]
    public class PanelTransitionSettings
    {
        [SerializeField, Min(0f)] private float openDuration = 0.25f;
        [SerializeField, Min(0f)] private float closeDuration = 0.18f;

        [Tooltip("UI pixels the panel window rises from while opening (and sinks by while closing).")]
        [SerializeField, Min(0f)] private float windowSlide = 8f;
        [SerializeField] private Ease openEase = Ease.OutCubic;
        [SerializeField] private Ease closeEase = Ease.InCubic;

        [Tooltip("How long the menu column and logo take to fade away when a menu-hiding panel opens.")]
        [SerializeField, Min(0f)] private float menuHideDuration = 0.2f;
        [SerializeField] private Ease menuHideEase = Ease.InCubic;

        [Tooltip("Speed of the menu's return animation after a panel closes (1 = the original entrance speed).")]
        [SerializeField, Min(0.1f)] private float menuReturnSpeed = 2f;

        public float OpenDuration => openDuration;
        public float CloseDuration => closeDuration;
        public float WindowSlide => windowSlide;
        public Ease OpenEase => openEase;
        public Ease CloseEase => closeEase;
        public float MenuHideDuration => menuHideDuration;
        public Ease MenuHideEase => menuHideEase;
        public float MenuReturnSpeed => menuReturnSpeed;
    }

    [Serializable]
    public class CreditsSettings
    {
        [Tooltip("UI pixels scrolled per Up/Down press.")]
        [SerializeField, Min(1f)] private float keyScrollStep = 12f;

        [Tooltip("UI pixels scrolled per mouse-wheel notch.")]
        [SerializeField, Min(1f)] private float wheelScrollStep = 12f;

        public float KeyScrollStep => keyScrollStep;
        public float WheelScrollStep => wheelScrollStep;
    }
    #endregion
    
    #region Intro
    [Serializable]
    public class IntroSettings
    {
        [Tooltip("Narration typing speed.")]
        [SerializeField, Min(1f)] private float charactersPerSecond = 40f;

        [SerializeField, Min(0f)] private float slideCrossfadeDuration = 0.6f;

        [Tooltip("Fade of the whole cutscene to black once it ends or is skipped.")]
        [SerializeField, Min(0f)] private float endFadeDuration = 0.6f;

        [Tooltip("Seconds the skip key must be held to skip.")]
        [SerializeField, Min(0.1f)] private float skipHoldDuration = 1f;

        [Tooltip("How much faster the skip bar drains than it fills after releasing.")]
        [SerializeField, Min(1f)] private float skipDrainMultiplier = 2f;

        [Tooltip("On/off time of the blinking continue arrow.")]
        [SerializeField, Min(0.05f)] private float promptBlinkInterval = 0.5f;

        [Tooltip("UI pixels the narration box scrolls per mouse-wheel notch.")]
        [SerializeField, Min(1f)] private float textScrollStep = 10f;
        
        [Tooltip("Fade-in of the guild-naming panel after the cutscene.")]
        [SerializeField, Min(0f)] private float namingFadeDuration = 0.4f;

        public float CharactersPerSecond => charactersPerSecond;
        public float SlideCrossfadeDuration => slideCrossfadeDuration;
        public float EndFadeDuration => endFadeDuration;
        public float SkipHoldDuration => skipHoldDuration;
        public float SkipDrainMultiplier => skipDrainMultiplier;
        public float PromptBlinkInterval => promptBlinkInterval;
        public float TextScrollStep => textScrollStep;
        public float NamingFadeDuration => namingFadeDuration;
    }
    #endregion
    
    #region Guild
    [Serializable]
    public class NewGuildSettings
    {
        [SerializeField, Range(1, 40)] private int nameMinLength = 1;
        [SerializeField, Range(1, 40)] private int nameMaxLength = 20;

        [Tooltip("Rank, in-game date and gold a new guild starts with.")]
        [SerializeField] private GuildRank startingRank = GuildRank.F;
        [SerializeField] private GameDateStamp startingDate = new(1, 1, 1);
        [SerializeField, Min(0)] private long startingGold = 1100;

        public int NameMinLength => Mathf.Clamp(nameMinLength, 1, NameMaxLength);
        public int NameMaxLength => Mathf.Max(1, nameMaxLength);
        public GuildRank StartingRank => startingRank;
        public GameDateStamp StartingDate => startingDate;
        public long StartingGold => startingGold;
    }

    [Serializable]
    public class GuildRankSettings
    {
        // NOTE: Built-in fallback, used if the configured list is invalid.
        private static readonly RankDefinition[] Defaults =
        {
            new(GuildRank.F, 0, new Color32(150, 150, 150, 255)),
            new(GuildRank.E, 60, new Color32(96, 184, 88, 255)),
            new(GuildRank.D, 200, new Color32(64, 176, 168, 255)),
            new(GuildRank.C, 600, new Color32(72, 120, 216, 255)),
            new(GuildRank.B, 1800, new Color32(152, 88, 200, 255)),
            new(GuildRank.A, 5320, new Color32(232, 136, 56, 255)),
            new(GuildRank.S, 15240, new Color32(232, 200, 72, 255)),
            new(GuildRank.National, 42120, new Color32(200, 40, 56, 255))
        };

        [Tooltip("One entry per rank, F → National, with cumulative points required (F must be 0, strictly ascending) and its colour.")]
        [SerializeField] private RankDefinition[] ranks = (RankDefinition[])Defaults.Clone();

        private RankDefinition[] _validated;

        // The validated rank table (falls back to the defaults, with a warning, if the configured one is invalid).
        public IReadOnlyList<RankDefinition> Ranks => _validated ??= Validate();

        public GuildRank Highest => Ranks[^1].Rank;

        public long PointsFor(GuildRank rank) => Ranks[(int)rank].PointsRequired;
        public Color ColorOf(GuildRank rank) => Ranks[(int)rank].Color;

        public bool TryGetNext(GuildRank rank, out GuildRank next)
        {
            var index = (int)rank + 1;
            next = index < Ranks.Count ? Ranks[index].Rank : rank;
            return index < Ranks.Count;
        }

        // NOTE: Entry "i" must be rank "i", F must need 0 points and requirements must strictly rise — the lookup relies on it.
        private RankDefinition[] Validate()
        {
            var count = Enum.GetValues(typeof(GuildRank)).Length;
            var valid = ranks != null && ranks.Length == count && ranks[0].PointsRequired == 0;

            for (var i = 0; valid && i < count; i++)
            {
                valid = (int)ranks[i].Rank == i && (i == 0 || ranks[i].PointsRequired > ranks[i - 1].PointsRequired);
            }

            if (valid)
                return ranks;

            Debug.LogWarning("[GuildRankSettings] The rank table must list every rank F → National in order, F at 0 points, " +
                             "strictly ascending; using the defaults.");
            return Defaults;
        }
    }

    [Serializable]
    public class ReputationSettings
    {
        [SerializeField] private int minimum = -100;
        [SerializeField] private int maximum = 100;
        [SerializeField] private int starting;

        [Tooltip("Each level's lowest value (inclusive), worst → best. The worst level should start at Minimum.")]
        [SerializeField] private ReputationLevelDefinition[] levels =
        {
            new(ReputationLevel.Despised, -100, new Color32(176, 40, 40, 255)),
            new(ReputationLevel.Distrusted, -59, new Color32(224, 128, 56, 255)),
            new(ReputationLevel.Neutral, -19, new Color32(200, 196, 184, 255)),
            new(ReputationLevel.Respected, 20, new Color32(96, 184, 88, 255)),
            new(ReputationLevel.Renowned, 60, new Color32(232, 200, 72, 255))
        };

        public int Minimum => Mathf.Min(minimum, maximum);
        public int Maximum => Mathf.Max(minimum, maximum);
        public int Starting => Mathf.Clamp(starting, Minimum, Maximum);

        // The best level whose minimum the value reaches (the worst level if none).
        public ReputationLevel LevelOf(int value)
        {
            if (levels == null || levels.Length == 0)
                return ReputationLevel.Neutral;

            var best = levels[0];
            foreach (var definition in levels)
            {
                if (value >= definition.MinimumValue && definition.MinimumValue >= best.MinimumValue)
                    best = definition;
            }
            return best.Level;
        }

        public Color ColorOf(ReputationLevel level)
        {
            if (levels != null)
            {
                foreach (var definition in levels)
                {
                    if (definition.Level == level)
                        return definition.Color;
                }
            }
            return Color.white;
        }
    }
    
    [Serializable]
    public class GuildHudSettings
    {
        [Tooltip("Gold number colour for a moment after a gain / a loss.")]
        [SerializeField] private Color goldGainColor = new Color32(96, 184, 88, 255);
        [SerializeField] private Color goldLossColor = new Color32(224, 112, 96, 255);
        [SerializeField, Min(0f)] private float goldFlashDuration = 0.4f;

        [Tooltip("Counter shake on every change (gold and adventurers): whole UI pixels, alternating left/right, one step per interval.")]
        [SerializeField, Range(1, 4)] private int goldShakePixels = 1;
        [SerializeField, Range(1, 12)] private int goldShakeSteps = 6;
        [SerializeField, Min(0.01f)] private float goldShakeStepDuration = 0.04f;

        [Tooltip("Adventurer count colour while the guild is full.")]
        [SerializeField] private Color adventurersFullColor = new Color32(232, 176, 64, 255);

        [Header("Floating numbers")]
        [Tooltip("Colour of a gain / a loss.")]
        [SerializeField] private Color floatGainColor = new Color32(96, 184, 88, 255);
        [SerializeField] private Color floatLossColor = new Color32(224, 112, 96, 255);
        [Tooltip("Life time, and how far it drifts (x = left, y = down) in UI pixels.")]
        [SerializeField, Min(0.1f)] private float floatDuration = 0.9f;
        [SerializeField] private Vector2 floatDrift = new(10f, 8f);
        [Tooltip("Gap between a float and its counter's left edge; rows for changes that arrive together.")]
        [SerializeField, Min(0f)] private float floatGapPixels = 2f;
        [SerializeField, Min(0f)] private float floatStackPixels = 8f;
        [SerializeField, Min(0f)] private float floatStackWindow = 0.35f;
        [SerializeField, Range(1, 5)] private int floatStackRows = 3;
        [SerializeField, Range(2, 16)] private int floatPoolSize = 6;

        [Tooltip("Time for the rank bar to fill to a new value.")]
        [SerializeField, Min(0f)] private float rankFillDuration = 0.4f;

        [Tooltip("Reputation bar: fade in/out time, fill animation time, and how long it stays after a change.")]
        [SerializeField, Min(0f)] private float reputationFadeDuration = 0.2f;
        [SerializeField, Min(0f)] private float reputationFillDuration = 0.3f;
        [SerializeField, Min(0f)] private float reputationShowDuration = 2f;

        [Tooltip("Rank-up banner: on-screen time, fade time, and UI pixels it slides down from.")]
        [SerializeField, Min(0f)] private float bannerDuration = 3f;
        [SerializeField, Min(0f)] private float bannerFadeDuration = 0.3f;
        [SerializeField, Min(0f)] private float bannerSlidePixels = 6f;

        public Color GoldGainColor => goldGainColor;
        public Color GoldLossColor => goldLossColor;
        public float GoldFlashDuration => goldFlashDuration;
        public int GoldShakePixels => goldShakePixels;
        public int GoldShakeSteps => goldShakeSteps;
        public float GoldShakeStepDuration => goldShakeStepDuration;
        public Color AdventurersFullColor => adventurersFullColor;
        public Color FloatGainColor => floatGainColor;
        public Color FloatLossColor => floatLossColor;
        public float FloatDuration => floatDuration;
        public Vector2 FloatDrift => floatDrift;
        public float FloatGapPixels => floatGapPixels;
        public float FloatStackPixels => floatStackPixels;
        public float FloatStackWindow => floatStackWindow;
        public int FloatStackRows => floatStackRows;
        public int FloatPoolSize => floatPoolSize;
        public float RankFillDuration => rankFillDuration;
        public float ReputationFadeDuration => reputationFadeDuration;
        public float ReputationFillDuration => reputationFillDuration;
        public float ReputationShowDuration => reputationShowDuration;
        public float BannerDuration => bannerDuration;
        public float BannerFadeDuration => bannerFadeDuration;
        public float BannerSlidePixels => bannerSlidePixels;
    }
    #endregion
    
    #region Time
    [Serializable]
    public class TimeSettings
    {
        [Tooltip("Months in calendar order; a year has this many months. Each month belongs to one season.")]
        [SerializeField] private MonthDefinition[] months =
        {
            new("Spring", Season.Spring),
            new("Summer", Season.Summer),
            new("Autumn", Season.Autumn),
            new("Winter", Season.Winter)
        };

        [SerializeField, Min(1)] private int daysPerMonth = 28;

        [Tooltip("Real seconds one in-game day takes at Normal speed (1440 = 24 minutes = 1 real second per in-game minute).")]
        [SerializeField, Min(1f)] private float realSecondsPerDay = 1440f;

        [Tooltip("In-game minutes per simulation tick. Speed changes how often ticks happen, never their size.")]
        [SerializeField, Range(1, 60)] private int minutesPerTick = 1;

        [SerializeField, Min(1f)] private float fastMultiplier = 2f;
        [SerializeField, Min(1f)] private float veryFastMultiplier = 4f;

        [Tooltip("At most this many ticks run in one frame; any larger backlog (after a hitch) is dropped.")]
        [SerializeField, Min(1)] private int maxTicksPerFrame = 8;

        [Tooltip("Start hours of each day phase. Must be ascending: Dawn < Day < Dusk < Night.")]
        [SerializeField, Range(0, 23)] private int dawnHour = 5;
        [SerializeField, Range(0, 23)] private int dayHour = 7;
        [SerializeField, Range(0, 23)] private int duskHour = 18;
        [SerializeField, Range(0, 23)] private int nightHour = 20;

        [Tooltip("Hour a new game (and, until the full game save exists, a loaded game) starts at.")]
        [SerializeField, Range(0, 23)] private int startHour = 8;

        public int MonthsPerYear => Mathf.Max(1, months?.Length ?? 0);
        public int DaysPerMonth => daysPerMonth;
        public int DaysPerYear => MonthsPerYear * daysPerMonth;
        public float RealSecondsPerDay => realSecondsPerDay;
        public int MinutesPerTick => minutesPerTick;
        public int MaxTicksPerFrame => maxTicksPerFrame;
        public int DawnHour => dawnHour;
        public int DayHour => dayHour;
        public int DuskHour => duskHour;
        public int NightHour => nightHour;
        public int StartHour => startHour;
        public bool HasValidPhaseHours => dawnHour < dayHour && dayHour < duskHour && duskHour < nightHour;

        // 1-based month → its name ("M5" when the calendar has no such month).
        public string MonthName(int month) =>
            months != null && month >= 1 && month <= months.Length && !string.IsNullOrEmpty(months[month - 1].Name)
                ? months[month - 1].Name
                : $"M{month}";

        // 1-based month → its season (clamped into the calendar).
        public Season SeasonOf(int month) =>
            months == null || months.Length == 0 ? Season.Spring : months[Mathf.Clamp(month, 1, months.Length) - 1].Season;

        public float Multiplier(GameSpeed speed) => speed switch
        {
            GameSpeed.Normal => 1f,
            GameSpeed.Fast => fastMultiplier,
            GameSpeed.VeryFast => veryFastMultiplier,
            _ => 0f
        };
    }
    #endregion
    
    #region Lighting
    [Serializable]
    public class LightingSettings
    {
        [Tooltip("Sun colour over the day (0 = midnight, 0.5 = noon). Night stays a readable moonlit blue.")]
        [SerializeField] private Gradient sunColor = DefaultSunColor();

        [Tooltip("Sun intensity over the day (0 = midnight, 0.5 = noon).")]
        [SerializeField] private AnimationCurve sunIntensity = new(
            new Keyframe(0f, 0.35f), new Keyframe(0.22f, 0.35f), new Keyframe(0.3f, 0.9f), new Keyframe(0.5f, 1.15f),
            new Keyframe(0.7f, 0.9f), new Keyframe(0.8f, 0.35f), new Keyframe(1f, 0.35f));

        [Tooltip("Sun elevation in degrees over the day: low at dawn/dusk, high at noon; the night 'moon' sits mid-high.")]
        [SerializeField] private AnimationCurve sunElevation = new(
            new Keyframe(0f, 40f), new Keyframe(0.22f, 35f), new Keyframe(0.26f, 10f), new Keyframe(0.5f, 60f),
            new Keyframe(0.74f, 10f), new Keyframe(0.78f, 35f), new Keyframe(1f, 40f));

        [Tooltip("Compass direction (yaw) of the sun at noon; it sweeps a full circle per day (east at dawn, west at dusk).")]
        [SerializeField] private float noonYaw = 180f;

        [Tooltip("Ambient light colour over the day (URP ambient mode Flat).")]
        [SerializeField] private Gradient ambientColor = DefaultAmbient();

        [Tooltip("Hard shadows keep edges on the pixel grid; Soft blurs them.")]
        [SerializeField] private LightShadows shadows = LightShadows.Hard;

        public Gradient SunColor => sunColor;
        public AnimationCurve SunIntensity => sunIntensity;
        public AnimationCurve SunElevation => sunElevation;
        public float NoonYaw => noonYaw;
        public Gradient AmbientColor => ambientColor;
        public LightShadows Shadows => shadows;

        // NOTE: Gradients take at most 8 color keys.
        private static Gradient DefaultSunColor()
        {
            Gradient gradient = new();
            gradient.SetKeys(new[]
            {
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0f),
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0.22f),
                new GradientColorKey(new Color(1.00f, 0.60f, 0.40f), 0.27f),
                new GradientColorKey(new Color(1.00f, 0.92f, 0.80f), 0.35f),
                new GradientColorKey(new Color(1.00f, 0.98f, 0.94f), 0.50f),
                new GradientColorKey(new Color(1.00f, 0.90f, 0.75f), 0.68f),
                new GradientColorKey(new Color(1.00f, 0.55f, 0.35f), 0.76f),
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0.83f)
            }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }

        private static Gradient DefaultAmbient()
        {
            Gradient gradient = new();
            gradient.SetKeys(new[]
            {
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0f),
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0.22f),
                new GradientColorKey(new Color(0.32f, 0.25f, 0.24f), 0.28f),
                new GradientColorKey(new Color(0.42f, 0.42f, 0.45f), 0.40f),
                new GradientColorKey(new Color(0.42f, 0.42f, 0.45f), 0.62f),
                new GradientColorKey(new Color(0.32f, 0.23f, 0.22f), 0.76f),
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0.83f)
            }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }
    }
    #endregion
    
    #region Quests
    [Serializable]
    public class RequestSettings
    {
        [Tooltip("The imported RequestDatabase (Database › Load builds it at Assets/_Project/Data/Databases).")]
        [SerializeField] private RequestDatabase database;

        [Tooltip("Most open requests on the board at once.")]
        [SerializeField, Range(1, 30)] private int boardCapacity = 10;

        [Tooltip("New requests each dawn, by reputation level: Despised, Distrusted, Neutral, Respected, Renowned.")]
        [SerializeField] private int[] dawnBatchByReputation = { 1, 2, 2, 3, 3 };

        [Tooltip("Requests up to this many ranks above the guild's rank can appear.")]
        [SerializeField, Range(0, 3)] private int rankAllowance;

        [Tooltip("Sources that only offer requests at or above the minimum reputation level below.")]
        [SerializeField] private RequestSource[] gatedSources = { RequestSource.Kingdom, RequestSource.Nobility };
        [SerializeField] private ReputationLevel gatedSourceMinimumLevel = ReputationLevel.Respected;

        [Tooltip("Reputation change when a request expires unclaimed / when the player dismisses one.")]
        [SerializeField] private int expiryReputation = -2;
        [SerializeField] private int dismissReputation = -1;

        public RequestDatabase Database => database;
        public int BoardCapacity => boardCapacity;
        public int RankAllowance => rankAllowance;
        public int ExpiryReputation => expiryReputation;
        public int DismissReputation => dismissReputation;

        public int BatchSize(ReputationLevel level)
        {
            if (dawnBatchByReputation == null || dawnBatchByReputation.Length == 0)
                return 1;
            return Mathf.Max(0, dawnBatchByReputation[Mathf.Clamp((int)level, 0, dawnBatchByReputation.Length - 1)]);
        }

        public bool IsSourceAllowed(RequestSource source, ReputationLevel level)
        {
            if (gatedSources == null || level >= gatedSourceMinimumLevel)
                return true;
            return Array.IndexOf(gatedSources, source) < 0;
        }
    }
    
    [Serializable]
    public class ApplicationSettings
    {
        [Tooltip("In-game hours a declined adventurer must wait before applying to the same quest again (other quests: next sign-up).")]
        [SerializeField, Range(0, 168)] private int reapplyCooldownHours = 24;

        public long ReapplyCooldownMinutes => (long)reapplyCooldownHours * GameCalendar.MinutesPerHour;
    }
    
    [Serializable]
    public class QuestSettings
    {
        [Tooltip("Per category: the stat that counts most and least in party power. The same stat twice = balanced." +
                 "Dungeon requests set their own stats; their entry is the fallback.")]
        private static readonly CategoryProfile[] DefaultProfiles =
        {
            new(QuestCategory.Combat, StatType.Strength, StatType.Charm),
            new(QuestCategory.Exploration, StatType.Agility, StatType.Faith),
            new(QuestCategory.Escort, StatType.Vitality, StatType.Intelligence),
            new(QuestCategory.Investigation, StatType.Intelligence, StatType.Vitality),
            new(QuestCategory.Gathering, StatType.Faith, StatType.Agility),
            new(QuestCategory.Diplomacy, StatType.Charm, StatType.Strength),
            new(QuestCategory.Dungeon, StatType.Strength, StatType.Charm)
        };

        [Header("Quest board")]
        [Tooltip("Slots on the quest board, how many are open at rank F, and how many each rank above F opens.")]
        [SerializeField, Range(1, 20)] private int boardSlots = 10;
        [SerializeField, Range(1, 20)] private int baseOpenSlots = 3;
        [SerializeField, Range(0, 5)] private int slotsPerRank = 1;

        [Header("Posting terms")]
        [Tooltip("Reward share offered to the party (% of the request's gold): min, max, step, default. The guild keeps the rest.")]
        [SerializeField, Range(0, 100)] private int minRewardShare = 50;
        [SerializeField, Range(0, 100)] private int maxRewardShare = 100;
        [SerializeField, Range(1, 50)] private int rewardShareStep = 10;
        [SerializeField, Range(0, 100)] private int defaultRewardShare = 70;

        [Tooltip("The quest's minimum adventurer rank can be set this many ranks below / above the request's rank.")]
        [SerializeField, Range(0, 7)] private int ranksBelowRequest = 1;
        [SerializeField, Range(0, 7)] private int ranksAboveRequest = 1;

        [Tooltip("Party size limits: lower-rank quests, and quests from this rank up. 1 allows solo quests.")]
        [SerializeField] private Vector2Int lowerRankPartySize = new(1, 5);
        [SerializeField] private Vector2Int higherRankPartySize = new(1, 7);
        [SerializeField] private GuildRank higherRankFrom = GuildRank.B;

        [Header("Sign-up")]
        [Tooltip("Gold per member an adventurer expects from a quest, by their rank F → National.")]
        [SerializeField] private int[] expectedGoldByRank = { 12, 20, 35, 59, 100, 170, 289, 491 };
        [Tooltip("Affinity for the quest's category makes an offer look bigger: class / species (they add up).")]
        [SerializeField, Range(0f, 1f)] private float classAffinityAppeal = 0.15f;
        [SerializeField, Range(0f, 1f)] private float speciesAffinityAppeal = 0.10f;

        [Header("Categories")]
        [Tooltip("Per category: the stat that counts most and least in party power, and its base days. The same stat twice = " +
                 "balanced. Dungeon requests set their own stats; their entry is the fallback.")]
        [SerializeField] private CategoryProfile[] categoryProfiles = (CategoryProfile[])DefaultProfiles.Clone();
        [Tooltip("How much the preferred / not-preferred stat counts in party power (every other stat counts 1).")]
        [SerializeField, Min(1f)] private float preferredWeight = 1.5f;
        [SerializeField, Range(0f, 1f)] private float notPreferredWeight = 0.5f;

        [Header("Trip length")]
        [Tooltip("A trip takes the request's Duration × (Base Share + Chance Share × the chance of the outcome that didn't " +
                 "happen) — the likelier the result, the sooner they're back — then ± Variation at random.")]
        [SerializeField, Range(0f, 1f)] private float tripBaseShare = 0.15f;
        [SerializeField, Range(0f, 1f)] private float tripChanceShare = 0.35f;
        [SerializeField, Range(0f, 0.5f)] private float tripVariation = 0.1f;
        [Tooltip("The shortest a trip can be (in-game hours).")]
        [SerializeField, Range(1, 72)] private int minTripHours = 12;

        [Header("Difficulty")]
        [Tooltip("Par level per quest rank F → National: an adventurer of this level wearing a typical set of the rank's gear has " +
                 "Chance At Even against one member's share. F is low so a new guild's first adventurers can succeed.")]
        [SerializeField] private int[] parLevelByRank = { 3, 32, 47, 62, 75, 85, 94, 99 };
        [Tooltip("Stat points an adventurer gains per level on average (species boost + class growth, 3 + 3).")]
        [SerializeField, Min(1f)] private float pointsPerLevel = 6f;
        [Tooltip("A typical set of gear, in items at the rank's stat budget (weapon and armor, plus an off-hand or the extra of a " +
                 "two-handed weapon).")]
        [SerializeField, Range(0f, 4f)] private float typicalGearItems = 2.75f;

        [Header("Affinity")]
        [Tooltip("Success chance per member with affinity for the quest's category — species / class. The party gets the average.")]
        [SerializeField, Range(0f, 0.5f)] private float speciesAffinityChance = 0.05f;
        [SerializeField, Range(0f, 0.5f)] private float classAffinityChance = 0.075f;
        [Tooltip("Success chance when party power equals difficulty, and how much it moves per 1.0 of power ÷ difficulty.")]
        [SerializeField, Range(0f, 1f)] private float chanceAtEven = 0.7f;
        [SerializeField, Min(0f)] private float chancePerRatio = 0.7f;
        [SerializeField, Range(0f, 1f)] private float minChance = 0.05f;
        [SerializeField, Range(0f, 1f)] private float maxChance = 0.95f;

        [Header("Outcome")]
        [Tooltip("XP per member and guild rank points on success, by quest rank F → National.")]
        [SerializeField] private long[] experienceByRank = { 200, 400, 800, 1600, 3200, 6400, 12800, 25600 };
        [SerializeField] private long[] rankPointsByRank = { 10, 20, 40, 80, 160, 320, 640, 1280 };
        [Tooltip("Reputation on success / failure. (Expiry and cancel use GameConfig › Requests: −2 / −1.)")]
        [SerializeField] private int successReputation = 2;
        [SerializeField] private int failureReputation = -3;

        [NonSerialized] private bool _warnedMissingProfile;

        public int BoardSlots => boardSlots;
        public int MinRewardShare => Mathf.Min(minRewardShare, maxRewardShare);
        public int MaxRewardShare => Mathf.Max(minRewardShare, maxRewardShare);
        public int RewardShareStep => rewardShareStep;
        public int DefaultRewardShare => SnapShare(defaultRewardShare);
        public float PreferredWeight => preferredWeight;
        public float NotPreferredWeight => notPreferredWeight;
        public float TripBaseShare => tripBaseShare;
        public float TripChanceShare => tripChanceShare;
        public float TripVariation => tripVariation;
        public long MinTripMinutes => (long)minTripHours * GameCalendar.MinutesPerHour;
        public float ChanceAtEven => chanceAtEven;
        public float ChancePerRatio => chancePerRatio;
        public float MinChance => Mathf.Min(minChance, maxChance);
        public float MaxChance => Mathf.Max(minChance, maxChance);
        public int SuccessReputation => successReputation;
        public int FailureReputation => failureReputation;
        public float ClassAffinityAppeal => classAffinityAppeal;
        public float SpeciesAffinityAppeal => speciesAffinityAppeal;
        public float PointsPerLevel => pointsPerLevel;
        public float TypicalGearItems => typicalGearItems;
        public float SpeciesAffinityChance => speciesAffinityChance;
        public float ClassAffinityChance => classAffinityChance;

        // Open board slots at this guild rank: base + per rank above F, at most BoardSlots.
        public int OpenSlots(GuildRank guildRank) =>
            Mathf.Clamp(baseOpenSlots + (int)guildRank * slotsPerRank, 1, Mathf.Max(1, boardSlots));
        
        // The rank's par level (at least 1) and expected gold per member (at least 1, so appeal never divides by 0).
        public int ParLevel(GuildRank rank) => Mathf.Max(1, ByIndex(parLevelByRank, (int)rank, 1));
        public float ExpectedGold(GuildRank rank) => Mathf.Max(1, ByIndex(expectedGoldByRank, (int)rank, 12));

        public bool TryGetUnlockRank(int slotIndex, out GuildRank rank)
        {
            for (rank = GuildRank.F; rank <= GuildRank.National; rank++)
            {
                if (OpenSlots(rank) > slotIndex)
                    return true;
            }
            rank = GuildRank.National;
            return false;
        }

        // The share clamped to the range and snapped to the step.
        public int SnapShare(int percent)
        {
            var step = Mathf.Max(1, rewardShareStep);
            var snapped = MinRewardShare + Mathf.RoundToInt((percent - MinRewardShare) / (float)step) * step;
            return Mathf.Clamp(snapped, MinRewardShare, MaxRewardShare);
        }

        // Allowed minimum ranks for a request's quest: from ranksBelowRequest below to ranksAboveRequest above
        // the request's rank, clamped to F…National.
        public (GuildRank lowest, GuildRank highest) MinRankLimits(GuildRank requestRank)
        {
            const int top = (int)GuildRank.National;
            var lowest = Mathf.Clamp((int)requestRank - ranksBelowRequest, 0, top);
            var highest = Mathf.Clamp((int)requestRank + ranksAboveRequest, lowest, top);
            return ((GuildRank)lowest, (GuildRank)highest);
        }

        // Allowed party sizes (x = min, y = max) for a quest of this rank.
        public Vector2Int PartySizeLimits(GuildRank questRank)
        {
            var limits = questRank >= higherRankFrom ? higherRankPartySize : lowerRankPartySize;
            return new Vector2Int(Mathf.Max(1, limits.x), Mathf.Max(Mathf.Max(1, limits.x), limits.y));
        }
        
        public long Experience(GuildRank rank) => ByIndex(experienceByRank, (int)rank, 150L);
        public long RankPoints(GuildRank rank) => ByIndex(rankPointsByRank, (int)rank, 10L);

        // The category's profile. NOTE: A category missing from the list uses the built-in profile (warned once); one with no
        // built-in profile either is balanced.
        public CategoryProfile Profile(QuestCategory category)
        {
            if (TryFind(categoryProfiles, category, out var profile))
                return profile;

            if (!_warnedMissingProfile)
            {
                _warnedMissingProfile = true;
                Debug.LogWarning($"[QuestSettings] {category} has no entry in GameConfig › Quests › Category Profiles; " +
                                 "using the built-in profile.");
            }
            return TryFind(DefaultProfiles, category, out profile) ? profile : CategoryProfile.Balanced(category);
        }

        private static bool TryFind(CategoryProfile[] profiles, QuestCategory category, out CategoryProfile profile)
        {
            if (profiles != null)
            {
                foreach (var entry in profiles)
                {
                    if (entry.Category != category)
                        continue;
                    profile = entry;
                    return true;
                }
            }
            profile = default;
            return false;
        }

        private static T ByIndex<T>(T[] values, int index, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp(index, 0, values.Length - 1)];
    }
    
    [Serializable]
    public class QuestClipboardSettings
    {
        [Tooltip("Slide up/down time and distance (UI pixels it starts below its resting place).")]
        [SerializeField, Min(0f)] private float slideDuration = 0.3f;
        [SerializeField, Min(0f)] private float slideDistance = 180f;

        [Tooltip("POSTED stamp: land time, starting scale, and how long it stays before the clipboard slides away.")]
        [SerializeField, Min(0f)] private float stampDuration = 0.15f;
        [SerializeField, Min(1f)] private float stampStartScale = 1.6f;
        [SerializeField, Min(0f)] private float stampHold = 0.45f;

        public float SlideDuration => slideDuration;
        public float SlideDistance => slideDistance;
        public float StampDuration => stampDuration;
        public float StampStartScale => stampStartScale;
        public float StampHold => stampHold;
    }
    
    [Serializable]
    public class QuestPanelSettings
    {
        [Tooltip("12×12 icon per quest category, shown on pinned notes (2× size). Missing icons show the category's first two letters.")]
        [SerializeField] private QuestCategoryIcons categoryIcons;

        [Tooltip("Lifting a note: time, and the scale it grows from.")]
        [SerializeField, Min(0f)] private float liftDuration = 0.15f;
        [SerializeField, Range(0.3f, 1f)] private float liftStartScale = 0.7f;

        [Tooltip("How long a quest-result toast stays fully visible (fades use GameConfig › Save Game › Toast Fade Duration).")]
        [SerializeField, Min(0.5f)] private float resultToastHold = 2.5f;

        public QuestCategoryIcons CategoryIcons => categoryIcons;
        public float LiftDuration => liftDuration;
        public float LiftStartScale => liftStartScale;
        public float ResultToastHold => resultToastHold;
    }
    #endregion
    
    #region Adventurers
    // Cumulative XP needed for each level (index 0 = level 1 = 0 XP). Default: the D&D 5e table, cap 20.
        [Serializable]
    public class ExperienceTable
    {
        [Tooltip("XP from level 1 to 2. Each later level costs Growth times the one before (rounded to 10).")]
        [SerializeField, Min(1)] private long firstLevelXp = 100;
        [SerializeField, Range(1f, 1.2f)] private float growth = 1.055f;
        [Tooltip("The highest level (each rank's cap is in Adventurers › Level Cap By Rank).")]
        [SerializeField, Range(2, 200)] private int maxLevel = 99;

        // NOTE: Built once from the values above — a Play Mode inspector edit shows after the next script reload.
        [NonSerialized] private long[] _table;

        private long[] Table => _table ??= Build();

        public int MaxLevel => Table.Length;

        // Total XP at which the level starts (clamped to 1…MaxLevel).
        public long ThresholdFor(int level) => Table[Mathf.Clamp(level, 1, MaxLevel) - 1];

        // The highest level whose threshold the XP reaches.
        public int LevelFor(long experience)
        {
            var table = Table;
            var level = 1;
            while (level < table.Length && experience >= table[level])
                level++;
            return level;
        }

        // Progress from this level's threshold to the next (0–1); 1 at the highest level.
        public float Progress(long experience)
        {
            var level = LevelFor(experience);
            if (level >= MaxLevel)
                return 1f;

            var from = ThresholdFor(level);
            var to = ThresholdFor(level + 1);
            return Mathf.Clamp01((float)(experience - from) / (to - from));
        }

        // Level 1 at 0 XP, then + round10(first × growth^(level − 1)) per level (at least 10).
        private long[] Build()
        {
            var count = Mathf.Max(2, maxLevel);
            var table = new long[count];
            for (var level = 1; level < count; level++)
            {
                var step = Math.Round(Math.Max(1L, firstLevelXp) * Math.Pow(growth, level - 1) / 10d) * 10d;
                table[level] = table[level - 1] + Math.Max(10L, (long)step);
            }
            return table;
        }
    }

    [Serializable]
    public class AdventurerSettings
    {
        [Tooltip("Imported databases (Database › Load builds them at Assets/_Project/Data/Databases).")]
        [SerializeField] private ClassDatabase classDatabase;
        [SerializeField] private SpeciesDatabase speciesDatabase;

        [Tooltip("Fallback names for species without their own list (SpeciesData › Name List).")]
        [SerializeField] private AdventurerNameList nameList;
        [Tooltip("Longest full name: a family name or epithet that would pass it is left off (the roster and cards clip long names).")]
        [SerializeField, Range(8, 32)] private int maxNameLength = 16;
        [Tooltip("Given names handed out recently are avoided for this many new names (declined applicants included).")]
        [SerializeField, Range(0, 60)] private int recentNameMemory = 20;

        [Tooltip("Fallback capacity, used only while no facility has a CapacityEffect (normally the Guild Hall and bedrooms set it).")]
        [SerializeField, Range(1, 50)] private int capacity = 6;

        [Tooltip("The adventurers a new guild starts with (species, class, level, optional name). They come with their class's " +
                 "starting gear, like every arrival.")]
        [SerializeField] private StartingAdventurerSpec[] startingParty = Array.Empty<StartingAdventurerSpec>();

        [Tooltip("Chance of one arrival each dawn, by reputation level: Despised, Distrusted, Neutral, Respected, Renowned.")]
        [SerializeField] private float[] arrivalChanceByReputation = { 0.15f, 0.30f, 0.50f, 0.70f, 0.90f };

        [Tooltip("Highest level an arrival can have, by reputation level (arrivals are level 1 to this; capped by the XP table).")]
        [SerializeField] private int[] maxArrivalLevelByReputation = { 1, 2, 3, 5, 8 };

        [Tooltip("Starting wealth = a random amount in this range × the adventurer's level.")]
        [SerializeField] private Vector2Int wealthPerLevel = new(20, 60);
        
        [Header("Levels")]
        [Tooltip("Every stat before species and class growth.")]
        [SerializeField, Min(0)] private int baseStat = 5;
        [Tooltip("Highest level for each adventurer rank, F → National. XP stops there until the next promotion.")]
        [SerializeField] private int[] levelCapByRank = { 25, 40, 55, 70, 80, 90, 99, 99 };

        [SerializeField] private ExperienceTable experience = new();

        public ClassDatabase ClassDatabase => classDatabase;
        public SpeciesDatabase SpeciesDatabase => speciesDatabase;
        public AdventurerNameList NameList => nameList;
        public int MaxNameLength => maxNameLength;
        public int RecentNameMemory => recentNameMemory;
        public int Capacity => capacity;
        public IReadOnlyList<StartingAdventurerSpec> StartingParty => startingParty ?? Array.Empty<StartingAdventurerSpec>();
        public Vector2Int WealthPerLevel => new(Mathf.Max(0, wealthPerLevel.x), Mathf.Max(wealthPerLevel.x, wealthPerLevel.y));
        public int BaseStat => baseStat;
        public ExperienceTable Experience => experience;

        // The rank's level cap (within 1…the table's highest level).
        public int LevelCap(GuildRank rank) =>
            Mathf.Clamp(levelCapByRank is { Length: > 0 } ? levelCapByRank[Mathf.Clamp((int)rank, 0, levelCapByRank.Length - 1)]
                : experience.MaxLevel, 1, experience.MaxLevel);

        public float ArrivalChance(ReputationLevel level) => ByLevel(arrivalChanceByReputation, level, 0.5f);

        public int MaxArrivalLevel(ReputationLevel level) =>
            Mathf.Clamp(ByLevel(maxArrivalLevelByReputation, level, 1), 1, LevelCap(GuildRank.F));

        private static T ByLevel<T>(T[] values, ReputationLevel level, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp((int)level, 0, values.Length - 1)];
    }
    
    [Serializable]
    public class PromotionSettings
    {
        [Header("Rank progress")]
        [Tooltip("Progress needed before an adventurer can take the exam for the next rank.")]
        [SerializeField, Min(0.5f)] private float progressRequired = 4f;
        [Tooltip("Progress per successful quest: quest one or more ranks above the adventurer's, same rank, one rank below. Two or more below gives 0.")]
        [SerializeField, Min(0f)] private float aboveRankProgress = 2f;
        [SerializeField, Min(0f)] private float sameRankProgress = 1f;
        [SerializeField, Min(0f)] private float oneBelowProgress = 0.5f;

        [Header("Eligibility")]
        [Tooltip("An exam needs the adventurer within this share of their rank's level cap (0.1: F cap 25 → level 22). " +
                 "National always needs the highest level.")]
        [SerializeField, Range(0f, 0.5f)] private float examLevelShare = 0.1f;

        [Header("Exam")]
        [Tooltip("Fee the guild pays for an exam, by target rank F → National.")]
        [SerializeField] private long[] feeByRank = { 0, 50, 100, 200, 400, 800, 1600, 3200 };
        [Tooltip("In-game days the adventurer is away for the exam, by target rank F → National (F is never a target).")]
        [SerializeField] private int[] examDaysByRank = { 1, 1, 2, 2, 3, 3, 4, 5 };
        [Tooltip("Exams are judged against this share of the target rank's per-member quest difficulty (1 = as hard as a " +
                 "quest slot of that rank; lower = easier). Class trials aren't affected.")]
        [SerializeField, Range(0.5f, 1f)] private float examDifficultyScale = 0.85f;
        [Tooltip("Share of rank progress kept after a failed exam (0.5 = half).")]
        [SerializeField, Range(0f, 1f)] private float failProgressKept = 0.5f;
        [Tooltip("Reputation when an adventurer passes (an adventurer achievement).")]
        [SerializeField] private int passReputation = 1;
        
        [Tooltip("Roster flag for someone ready for their promotion exam (gold aside). Empty = a framed \"P\".")]
        [SerializeField] private Sprite readyIcon;

        public float ExamLevelShare => examLevelShare;
        public float ProgressRequired => progressRequired;
        public float ExamDifficultyScale => examDifficultyScale;
        public float FailProgressKept => failProgressKept;
        public int PassReputation => passReputation;
        public Sprite ReadyIcon => readyIcon;

        // Progress a successful quest of this rank gives an adventurer of that rank.
        public float ProgressFor(GuildRank questRank, GuildRank adventurerRank)
        {
            var difference = (int)questRank - (int)adventurerRank;
            return difference switch
            {
                >= 1 => aboveRankProgress,
                0 => sameRankProgress,
                _ => difference == -1 ? oneBelowProgress : 0f
            };
        }
        
        public long Fee(GuildRank target) => Math.Max(0L, ByIndex(feeByRank, (int)target, 0L));

        // NOTE: At least 1 day; a short or empty list uses its last value (or 2 days).
        public int ExamDays(GuildRank target) => Mathf.Max(1, ByIndex(examDaysByRank, (int)target, 2));

        private static T ByIndex<T>(T[] values, int index, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp(index, 0, values.Length - 1)];
    }
    
    [Serializable]
    public class RecruitmentSettings
    {
        [Tooltip("How many applicants can wait at once (later from the Reception Desk's rank, with the effects).")]
        [SerializeField, Range(1, 10)] private int maxWaiting = 3;
        [Tooltip("In-game days an applicant waits in the Guild Hall before leaving.")]
        [SerializeField, Range(1, 30)] private int waitDays = 3;

        [Header("Dismissal")]
        [Tooltip("Reputation lost for dismissing anyone.")]
        [SerializeField, Min(0f)] private float baseReputationLoss = 1f;
        [Tooltip("Extra reputation lost per adventurer rank above F (F = 0, E = 1 …).")]
        [SerializeField, Min(0f)] private float reputationLossPerRank = 1f;
        [Tooltip("Extra reputation lost per level above 1 (their level in their current class).")]
        [SerializeField, Min(0f)] private float reputationLossPerLevel = 0.2f;

        public int MaxWaiting => maxWaiting;
        public long WaitMinutes => (long)waitDays * GameCalendar.MinutesPerDay;
        public float BaseReputationLoss => baseReputationLoss;
        public float ReputationLossPerRank => reputationLossPerRank;
        public float ReputationLossPerLevel => reputationLossPerLevel;
    }
    #endregion
    
    #region World
    [Serializable]
    public class WorldViewSettings
    {
        [Tooltip("REFERENCE size in UI pixels (320×180 at 16:9): the height sets the framing. The live texture follows the " +
                 "canvas, so any aspect shows the same pixel size — wider screens just see more.")]
        [SerializeField] private Vector2Int renderSize = new(320, 180);

        [Tooltip("World pixels per UI pixel. 1 = as chunky as the UI; 2 = half-size world pixels (finer adventurers and " +
                 "edges). The framing (FOV) stays the same at any value.")]
        [SerializeField, Range(1, 4)] private int renderScale = 2;

        // The reference texture size (UI reference × Render Scale).
        public Vector2Int RenderSize => new(Mathf.Max(16, renderSize.x) * RenderScale, Mathf.Max(16, renderSize.y) * RenderScale);

        // Texture height that gives the reference framing and pixel size (scaled with the texture).
        public int ReferenceHeight => RenderSize.y;

        public int RenderScale => Mathf.Clamp(renderScale, 1, 4);
    }

    [Serializable]
    public class GuildCameraSettings
    {
        [Tooltip("Vertical field of view (degrees).")]
        [SerializeField, Range(10f, 60f)] private float fieldOfView = 30f;

        [Tooltip("Distance from the focus point: zoomed out (far) and zoomed in (near). With 320×180 and 16 px/unit, ~21 units " +
                 "is 1 texel ≈ 1 pixel; farther than that, texels get smaller than a pixel (raise Render Size if it shimmers).")]
        [SerializeField, Min(1f)] private float farDistance = 30f;
        [SerializeField, Min(1f)] private float nearDistance = 21f;

        [Tooltip("Downward tilt (degrees): zoomed out and zoomed in (a few degrees flatter when close).")]
        [SerializeField, Range(10f, 89f)] private float farPitch = 55f;
        [SerializeField, Range(10f, 89f)] private float nearPitch = 45f;

        [Tooltip("Starting zoom (0 = far, 1 = near) and yaw (degrees). 45° = isometric; rotation steps keep the 45° offset.")]
        [SerializeField, Range(0f, 1f)] private float startZoom;
        [SerializeField] private float startYaw = 45f;

        [Tooltip("Zoom per wheel notch (0–1 range) and smoothing time.")]
        [SerializeField, Range(0.05f, 1f)] private float zoomStep = 0.2f;
        [SerializeField, Min(0f)] private float zoomSmoothTime = 0.12f;

        [Tooltip("Degrees per Q/E press and smoothing time.")]
        [SerializeField] private float rotationStep = 90f;
        [SerializeField, Min(0f)] private float rotationSmoothTime = 0.15f;

        [Tooltip("Keyboard pan speed (units/second at the far zoom; slower when zoomed in) and smoothing time.")]
        [SerializeField, Min(0f)] private float panSpeed = 12f;
        [SerializeField, Min(0f)] private float panSmoothTime = 0.08f;

        [Tooltip("How far inside the bounds box the focus point must stay.")]
        [SerializeField, Min(0f)] private float boundsPadding = 1f;
        
        [Tooltip("The zoomed-out distance grows with the guild: far enough to see the whole footprint (the camera bounds) × this " +
                 "margin, never closer than Far Distance and never farther than Max Far Distance.")]
        [SerializeField, Min(1f)] private float footprintFitMargin = 1.1f;
        [Tooltip("Furthest zoom out (units). Keep it under URP Shadows › Max Distance, or rooms at the back lose their shadows.")]
        [SerializeField, Min(1f)] private float maxFarDistance = 150f;
        [Tooltip("Seconds the zoom range takes to follow a grown (or shrunk) guild.")]
        [SerializeField, Min(0f)] private float footprintZoomSmoothTime = 0.6f;

        [Tooltip("Snap the camera to the render-pixel grid (at the focus distance) so textures don't crawl while panning.")]
        [SerializeField] private bool pixelSnap = true;

        public float FieldOfView => fieldOfView;
        public float FarDistance => Mathf.Max(farDistance, nearDistance);
        public float NearDistance => Mathf.Min(farDistance, nearDistance);
        public float FarPitch => farPitch;
        public float NearPitch => nearPitch;
        public float StartZoom => startZoom;
        public float StartYaw => startYaw;
        public float ZoomStep => zoomStep;
        public float ZoomSmoothTime => zoomSmoothTime;
        public float RotationStep => rotationStep;
        public float RotationSmoothTime => rotationSmoothTime;
        public float PanSpeed => panSpeed;
        public float PanSmoothTime => panSmoothTime;
        public float BoundsPadding => boundsPadding;
        public float FootprintFitMargin => footprintFitMargin;
        public float MaxFarDistance => Mathf.Max(maxFarDistance, FarDistance);
        public float FootprintZoomSmoothTime => footprintZoomSmoothTime;
        public bool PixelSnap => pixelSnap;
    }
    
    [Serializable]
    public class InteractionSettings
    {
        [Tooltip("Physics layer the interactables' colliders are put on (hover rays only hit this layer).")]
        [SerializeField, Range(0, 31)] private int interactableLayer = 8;

        [Tooltip("Rendering-layer bit switched on while hovered. MUST match the PixelOutline renderer feature's bit.")]
        [SerializeField, Range(0, 31)] private int outlineRenderingLayer = 7;

        [Tooltip("Hover outline thickness in UI pixels (× World View › Render Scale texels), so it matches the UI at any scale.")]
        [SerializeField, Range(1, 3)] private int outlineWidth = 1;

        [Tooltip("Longest hover ray (units).")]
        [SerializeField, Min(1f)] private float maxRayDistance = 200f;

        [Tooltip("Gap between the object's top and its name label (render pixels).")]
        [SerializeField, Min(0f)] private float labelGap = 2f;

        public int InteractableLayer => interactableLayer;
        public int InteractableMask => 1 << interactableLayer;
        public uint OutlineBit => 1u << outlineRenderingLayer;
        public int OutlineWidth => Mathf.Clamp(outlineWidth, 1, 3);
        public float MaxRayDistance => maxRayDistance;
        public float LabelGap => labelGap;
    }
    #endregion
    
    #region Facilities
    [Serializable]
    public class FacilitySettings
    {
        [Tooltip("The imported FacilityDatabase (Database › Load builds it).")]
        [SerializeField] private FacilityDatabase database;

        [Tooltip("Sheet ID of the Guild Hall — placed for free, already complete, on a new guild; can't be demolished.")]
        [SerializeField] private string guildHallId = "fac_guild_hall";
        [Tooltip("The Guild Hall's origin cell and rotation (0–3). Default centres a 20×28 hall on the world origin.")]
        [SerializeField] private Vector2Int guildHallOrigin = new(-10, -14);
        [SerializeField, Range(0, 3)] private int guildHallRotation;

        [Tooltip("Cells rooms may occupy (x, y = min corner; width, height).")]
        [SerializeField] private RectInt buildArea = new(-60, -60, 120, 120);

        [Tooltip("Share of a room's total cost returned when it's demolished.")]
        [SerializeField, Range(0f, 1f)] private float demolishRefund = 0.5f;

        [Tooltip("Reputation when a new room finishes construction (not for upgrades).")]
        [SerializeField] private int builtReputation = 1;

        [Tooltip("Shown over a footprint while it's being built or upgraded. Author it as ONE 1×1 cell with its pivot at the " +
                 "min corner (like rooms); it's stretched over the footprint. Empty = a plain box.")]
        [SerializeField] private GameObject scaffoldPrefab;

        [Tooltip("Extra space (units) around all rooms for the camera's bounds.")]
        [SerializeField, Min(0f)] private float cameraBoundsPadding = 1f;
        
        [Tooltip("Width (cells) kept clear in front of the Guild Hall's front door, from the hall to the edge of the build " +
                 "area (no length limit). Centred on the GuildEntrance marker. 0 = off.")]
        [SerializeField, Min(0)] private int entranceClearWidth = 2;

        public FacilityDatabase Database => database;
        public string GuildHallId => guildHallId;
        public Vector2Int GuildHallOrigin => guildHallOrigin;
        public int GuildHallRotation => guildHallRotation & 3;
        public RectInt BuildArea => buildArea;
        public float DemolishRefund => demolishRefund;
        public int BuiltReputation => builtReputation;
        public GameObject ScaffoldPrefab => scaffoldPrefab;
        public float CameraBoundsPadding => cameraBoundsPadding;
        public int EntranceClearWidth => entranceClearWidth;
    }
    
    [Serializable]
    public class BuildModeSettings
    {
        [Tooltip("Transparent unlit material for the ghost, footprint and grid (URP Unlit, Surface Transparent). Tinted per use.")]
        [SerializeField] private Material ghostMaterial;

        [SerializeField] private Color validColor = new(0.4f, 1f, 0.45f, 0.45f);
        [SerializeField] private Color invalidColor = new(1f, 0.35f, 0.3f, 0.45f);
        [SerializeField] private Color gridColor = new(1f, 1f, 1f, 0.15f);
        [Tooltip("Tint of the kept-clear strip in front of the Guild Hall's door while in build mode.")]
        [SerializeField] private Color entranceLaneColor = new(1f, 0.3f, 0.25f, 0.18f);

        [Tooltip("Grid lines drawn this many cells around the cursor.")]
        [SerializeField, Range(1, 20)] private int gridRadius = 6;

        [Tooltip("The ghost snaps to a fitting connection within this many cells; other rotations cost this much extra.")]
        [SerializeField, Min(0f)] private float snapDistance = 2.5f;
        [SerializeField, Min(0f)] private float rotationSnapPenalty = 0.5f;

        [Tooltip("Height of the floor the pointer is projected onto.")]
        [SerializeField] private float floorHeight;

        [Tooltip("Cursor label offset from the pointer (render pixels).")]
        [SerializeField] private Vector2 cursorLabelOffset = new(6f, -6f);

        public Material GhostMaterial => ghostMaterial;
        public Color ValidColor => validColor;
        public Color InvalidColor => invalidColor;
        public Color GridColor => gridColor;
        public Color EntranceLaneColor => entranceLaneColor;
        public int GridRadius => gridRadius;
        public float SnapDistance => snapDistance;
        public float RotationSnapPenalty => rotationSnapPenalty;
        public float FloorHeight => floorHeight;
        public Vector2 CursorLabelOffset => cursorLabelOffset;
    }
    #endregion
    
    #region Build
    [Serializable]
    public class BuildSettings
    {
        [Tooltip("Hand-made room part assets until the Build Studio exists (walls, doors, the guild door).")]
        [SerializeField] private RoomPartDatabase roomParts;
        
        [Tooltip("Hand-made item assets until the Build Studio exists (room stations, furniture, decorations, lights).")]
        [SerializeField] private PlaceableDatabase placeables;

        [Tooltip("Id of the plain wall that fills the guild door's old place when the guild door is moved.")]
        [SerializeField] private string plainWallId = "part_wall";

        [Tooltip("Cells the guild may build on (x, y = min corner). Width and height should be multiples of Module Cells.")]
        [SerializeField] private RectInt area = new(-60, -60, 120, 120);

        [Tooltip("Cells along one wall model — walls, doors and the guild door are all this long. Must match the models.")]
        [SerializeField, Min(1)] private int moduleCells = 4;

        [Tooltip("Share of what was paid for a room part that comes back when it's removed or replaced.")]
        [SerializeField, Range(0f, 1f)] private float roomPartRefund = 1f;

        [Tooltip("Share of what was paid for a room station, furniture, decoration or light that comes back when it's removed.")]
        [SerializeField, Range(0f, 1f)] private float itemRefund = 0.5f;
        
        [Tooltip("The room parts a new guild starts with (captured from the design scene with a Starting Layout Designer).")]
        [SerializeField] private StartingLayoutData startingLayout;

        public RoomPartDatabase RoomParts => roomParts;
        public PlaceableDatabase Placeables => placeables;
        public string PlainWallId => plainWallId;
        public RectInt Area => area;
        public int ModuleCells => Mathf.Max(1, moduleCells);
        public float RoomPartRefund => roomPartRefund;
        public float ItemRefund => itemRefund;
        public StartingLayoutData StartingLayout => startingLayout;
    }
    
    [Serializable]
    public class BuildViewSettings
    {
        [Tooltip("One floor tile per room module (4×4 cells), pivot at its centre. Empty = a generated placeholder.")]
        [SerializeField] private GameObject floorPrefab;
        [Tooltip("One pillar wherever walls of both axes meet (corners, T-junctions), pivot at its bottom centre. Empty = a placeholder.")]
        [SerializeField] private GameObject pillarPrefab;
        [Tooltip("Placeholders' material (walls, doors, floors, pillars without a prefab). Empty = Unity's default.")]
        [SerializeField] private Material placeholderMaterial;
        [Tooltip("Height of the wall models (placeholders use it too).")]
        [SerializeField, Min(0.1f)] private float wallHeight = 4f;
        [Tooltip("Thickness of the wall models (placeholders only).")]
        [SerializeField, Min(0.05f)] private float wallThickness = 0.375f;

        [Header("Cutaway")]
        [Tooltip("How walls between the camera and a room get out of the way. Needs the room-part cutaway material (setup).")]
        [SerializeField] private WallCutawayMode cutawayMode = WallCutawayMode.Lower;
        [Tooltip("Lower: how much of a cut wall stays standing (world units).")]
        [SerializeField, Min(0f)] private float stubHeight = 0.75f;
        [Tooltip("Fade: share of a cut wall's pixels dropped (dithered).")]
        [SerializeField, Range(0f, 1f)] private float fadeAmount = 0.75f;
        [Tooltip("Walls nearly parallel to the view (|cos| below this) are never cut — stops flicker while rotating.")]
        [SerializeField, Range(0f, 0.9f)] private float facingThreshold = 0.2f;
        [Tooltip("Shader property (world height above which a wall is clipped).")]
        [SerializeField] private string cutHeightProperty = "_CutHeight";
        [Tooltip("Shader property (0–1 share of pixels dithered away).")]
        [SerializeField] private string fadeProperty = "_Fade";

        [Header("Camera")]
        [Tooltip("Extra space (units) around the building for the camera's bounds.")]
        [SerializeField, Min(0f)] private float cameraBoundsPadding = 2f;

        public GameObject FloorPrefab => floorPrefab;
        public GameObject PillarPrefab => pillarPrefab;
        public Material PlaceholderMaterial => placeholderMaterial;
        public float WallHeight => wallHeight;
        public float WallThickness => wallThickness;
        public WallCutawayMode CutawayMode => cutawayMode;
        public float StubHeight => stubHeight;
        public float FadeAmount => fadeAmount;
        public float FacingThreshold => facingThreshold;
        public string CutHeightProperty => string.IsNullOrEmpty(cutHeightProperty) ? "_CutHeight" : cutHeightProperty;
        public string FadeProperty => string.IsNullOrEmpty(fadeProperty) ? "_Fade" : fadeProperty;
        public float CameraBoundsPadding => cameraBoundsPadding;
    }
    
    [Serializable]
    public class BuildToolSettings
    {
        [Tooltip("Id of the room part the Door tool places.")]
        [SerializeField] private string doorPartId = "part_door";

        [Tooltip("Transparent unlit material for the ghosts (URP Unlit, Surface Transparent) — tinted per use.")]
        [SerializeField] private Material ghostMaterial;
        [SerializeField] private Color validColor = new(0.4f, 1f, 0.45f, 0.45f);
        [SerializeField] private Color invalidColor = new(1f, 0.35f, 0.3f, 0.45f);
        [Tooltip("The part the Remove tool would take away.")]
        [SerializeField] private Color removeColor = new(1f, 0.65f, 0.2f, 0.55f);

        [Tooltip("World height of the floor the pointer is projected onto.")]
        [SerializeField] private float floorHeight;
        [Tooltip("Cursor label offset from the pointer (UI pixels).")]
        [SerializeField] private Vector2 cursorLabelOffset = new(6f, -6f);
        [Tooltip("Remove: how close to a part the pointer must be (modules; 0.3 ≈ 1.2 cells).")]
        [SerializeField, Range(0.05f, 0.5f)] private float removePickDistance = 0.3f;
        
        [Tooltip("Build mode's tint over the guild door's kept-clear lane.")]
        [SerializeField] private Color doorLaneColor = new(1f, 0.3f, 0.25f, 0.18f);

        public string DoorPartId => doorPartId;
        public Material GhostMaterial => ghostMaterial;
        public Color ValidColor => validColor;
        public Color InvalidColor => invalidColor;
        public Color RemoveColor => removeColor;
        public float FloorHeight => floorHeight;
        public Vector2 CursorLabelOffset => cursorLabelOffset;
        public float RemovePickDistance => removePickDistance;
        public Color DoorLaneColor => doorLaneColor;
    }
    #endregion
    
    #region Equipment
    [Serializable]
    public class EquipmentSettings
    {
        [Tooltip("EquipmentDatabase (the Data Studio's Equipment tab writes it).")]
        [SerializeField] private EquipmentDatabase database;

        [Tooltip("In-game hour when idle adventurers shop at the armory (once a day).")]
        [SerializeField, Range(0, 23)] private int shoppingHour = 9;

        [Tooltip("Most of an adventurer's current wealth one purchase may cost (they keep the rest as savings).")]
        [SerializeField, Range(0.1f, 1f)] private float spendFraction = 0.75f;

        [Tooltip("Share of a replaced item's price the guild pays back to the adventurer.")]
        [SerializeField, Range(0f, 1f)] private float sellBackFraction = 0.25f;
        
        [Tooltip("Share of an item's price the guild pays per unit restocked at dawn (rounded up).")]
        [SerializeField, Range(0f, 1f)] private float wholesaleFraction = 0.5f;

        [Tooltip("Reputation when the armory couldn't restock anything that was missing.")]
        [SerializeField] private int restockFailReputation = -1;
        
        [Header("Stat budget")]
        [Tooltip("Most stat points one item may give in all, by its rank F → National (no stat below 0).")]
        [SerializeField] private int[] statBudgetByRank = { 3, 5, 8, 12, 16, 21, 27, 34 };
        
        [Tooltip("A two-handed item's budget is its rank's budget × this (rounded half up) — it takes both hands.")]
        [SerializeField, Range(1f, 3f)] private float twoHandedBudgetMultiplier = 1.5f;

        [Header("Stock")]
        [Tooltip("Units of each item on sale the armory restocks to at dawn. NOTE: A stand-in until the build system decides the " +
                 "armory's capacity.")]
        [SerializeField, Min(1)] private int unitsPerItem = 3;

        public EquipmentDatabase Database => database;
        public int ShoppingHour => shoppingHour;
        public float SpendFraction => spendFraction;
        public float SellBackFraction => sellBackFraction;
        public float WholesaleFraction => wholesaleFraction;
        public int RestockFailReputation => restockFailReputation;
        
        // The rank's stat budget (the last entry covers any rank past the list; an empty list gives 0), × the two-handed multiplier
        // for two-handed items. NOTE: Rounded half up — Mathf.RoundToInt would round 4.5 down to 4.
        public int StatBudget(GuildRank rank, bool twoHanded)
        {
            var budget = statBudgetByRank is { Length: > 0 }
                ? Mathf.Max(0, statBudgetByRank[Mathf.Clamp((int)rank, 0, statBudgetByRank.Length - 1)])
                : 0;
            return twoHanded ? (int)Math.Round(budget * twoHandedBudgetMultiplier, MidpointRounding.AwayFromZero) : budget;
        }

        public int UnitsPerItem => Mathf.Max(1, unitsPerItem);
    }
    #endregion
    
    #region Tavern
    [Serializable]
    public class TavernSettings
    {
        [Tooltip("In-game hour of supper (once a day): everyone at the guild eats if they can pay.")]
        [SerializeField, Range(0, 23)] private int supperHour = 19;
        
        public int SupperHour => supperHour;
    }
    #endregion
    
    #region Alchemy
    [Serializable]
    public class AlchemySettings
    {
        [Tooltip("Potion tiers in order (tier 1 = first). Each exists for every quest category; the alchemist's level decides " +
                 "which tiers can be brewed.")]
        [SerializeField] private PotionTier[] tiers =
        {
            new("Minor", 10, 0.08f, 6),
            new("Greater", 20, 0.15f, 16),
            new("Superior", 30, 0.22f, 30)
        };

        [Tooltip("In-game hour of the morning brew prompt (only when the stock isn't full).")]
        [SerializeField, Range(0, 23)] private int brewHour = 5;
        
        [Tooltip("One icon per quest category (12×12, Point). The tier shows in the label. Missing = lettered placeholder.")]
        [SerializeField] private PotionIconEntry[] potionIcons = Array.Empty<PotionIconEntry>();

        public IReadOnlyList<PotionTier> Tiers => tiers ?? Array.Empty<PotionTier>();
        public int BrewHour => brewHour;
        
        // The category's potion icon (first matching entry), or null.
        public Sprite PotionIcon(QuestCategory category)
        {
            return potionIcons == null
                ? null
                : (from entry in potionIcons where entry.Category == category select entry.Icon).FirstOrDefault();
        }
    }
    #endregion
    
    #region Avatars
    [Serializable]
    public class AvatarSettings
    {
        [Tooltip("Lit, alpha-clipped material for avatar quads (URP Simple Lit: Alpha Clipping on, Render Face Both). The " +
                 "sheet texture and frame are set per avatar with a property block.")]
        [SerializeField] private Material material;

        [Tooltip("Which sheet each species + class combination uses (most specific entry wins).")]
        [SerializeField] private AvatarSheetCatalog catalog;

        [Tooltip("Pixel size of one frame in every sheet (sheets are frame width × columns by frame height × 4).")]
        [SerializeField] private Vector2Int frameSize = new(48, 52);

        [Tooltip("Height of a character in world units (one unit = one grid cell); the width follows the frame's aspect.")]
        [SerializeField, Min(0.1f)] private float worldHeight = 2.5f;

        [Tooltip("Walking speed in world units per second at Normal speed (Fast/Very Fast scale it).")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 3f;

        [Tooltip("Leisure: in-game minutes before picking something else (random in this range).")]
        [SerializeField] private Vector2Int dwellMinutes = new(30, 120);

        [Tooltip("Leisure: chance to go sit on a free Seat instead of wandering.")]
        [SerializeField, Range(0f, 1f)] private float seatChance = 0.5f;

        [Header("Schedule (visual only — meals and purchases still happen at their hours)")]
        [Tooltip("Sleep from this hour (wraps past midnight)…")]
        [SerializeField, Range(0, 23)] private int sleepStartHour = 22;
        [Tooltip("…until this hour.")]
        [SerializeField, Range(0, 23)] private int sleepEndHour = 6;

        [Tooltip("Head to a tavern Table this many minutes before supper, and stay this long after it starts.")]
        [SerializeField, Min(0)] private int supperLeadMinutes = 30;
        [SerializeField, Min(1)] private int supperStayMinutes = 90;

        [Tooltip("Head to the armory Counter this many minutes before the shopping hour, and stay this long after it.")]
        [SerializeField, Min(0)] private int shopLeadMinutes = 60;
        [SerializeField, Min(1)] private int shopStayMinutes = 60;

        [Header("World")]
        [Tooltip("Height of the floor avatars stand on.")]
        [SerializeField] private float floorHeight;

        [Tooltip("Most cells A* may visit before giving up (keeps a broken layout from stalling a frame).")]
        [SerializeField, Min(100)] private int maxPathNodes = 5000;
        
        [Header("Card")]
        [Tooltip("The floating card's offset from the avatar's label anchor (render pixels; +x = right).")]
        [SerializeField] private Vector2 cardOffset = new(8f, -10f);
        [Tooltip("Keep the card at least this far below the top of the view (clears the HUD bar).")]
        [SerializeField, Min(0f)] private float cardTopMargin = 26f;
        
        [Header("Poses (faked from the walk sheet)")]
        [Tooltip("Share of the FIGURE (measured per sheet, not the frame) hidden from the bottom when sitting — the legs — so " +
                 "short and tall species lose the same proportion. Rounded to whole sheet pixels.")]
        [SerializeField, Range(0f, 0.7f)] private float sitLegShare = 0.45f;
        [Tooltip("World units above the Seat / Table spot the bottom of a sitting sprite sits (0 = on the spot — put the spot on " +
                 "the seat surface).")]
        [SerializeField] private float sitOffset;
        [Tooltip("World units above the Bed spot a sleeping sprite lies (put the spot on the mattress top; a hair above it so " +
                 "the sprite never sinks in).")]
        [SerializeField] private float sleepOffset = 0.02f;
        [Tooltip("Size of a sleeping sprite relative to standing.")]
        [SerializeField, Range(0.3f, 1.2f)] private float sleepScale = 0.8f;
        [Tooltip("Longest a sleeping figure may be, in world units (the bed's length); taller species are scaled down to fit. " +
                 "0 = no limit.")]
        [SerializeField, Min(0f)] private float maxSleepLength = 1.8f;

        public Material Material => material;
        public AvatarSheetCatalog Catalog => catalog;
        public Vector2Int FrameSize => new(Mathf.Max(1, frameSize.x), Mathf.Max(1, frameSize.y));
        public float WorldHeight => worldHeight;
        public float WalkSpeed => walkSpeed;
        public Vector2Int DwellMinutes => new(Mathf.Max(1, dwellMinutes.x), Mathf.Max(dwellMinutes.x, dwellMinutes.y));
        public float SeatChance => seatChance;
        public int SleepStartHour => sleepStartHour;
        public int SleepEndHour => sleepEndHour;
        public int SupperLeadMinutes => supperLeadMinutes;
        public int SupperStayMinutes => supperStayMinutes;
        public int ShopLeadMinutes => shopLeadMinutes;
        public int ShopStayMinutes => shopStayMinutes;
        public float FloorHeight => floorHeight;
        public int MaxPathNodes => maxPathNodes;
        public Vector2 CardOffset => cardOffset;
        public float CardTopMargin => cardTopMargin;
        public float SitLegShare => sitLegShare;
        public float SitOffset => sitOffset;
        public float SleepOffset => sleepOffset;
        public float SleepScale => sleepScale;
        public float MaxSleepLength => maxSleepLength;
    }
    #endregion
    
    #region Risks
    [Serializable]
    public class InjurySettings
    {
        [Header("Failure")]
        [Tooltip("Injury chance per member on a failed quest, plus the next value × how outmatched (1 − power ÷ difficulty).")]
        [SerializeField, Range(0f, 1f)] private float failureInjuryChance = 0.4f;
        [SerializeField, Range(0f, 1f)] private float failureInjuryPerOutmatch = 0.4f;

        [Tooltip("Deaths only happen when party power ÷ difficulty is below this.")]
        [SerializeField, Range(0f, 1f)] private float deathRatioThreshold = 0.6f;
        [Tooltip("Death chance per member = (threshold − ratio) × this, capped below.")]
        [SerializeField, Min(0f)] private float deathChancePerDeficit = 0.5f;
        [SerializeField, Range(0f, 1f)] private float maxDeathChance = 0.25f;

        [Header("Success")]
        [Tooltip("Chance per member of a Light injury on a successful quest.")]
        [SerializeField, Range(0f, 1f)] private float successInjuryChance = 0.05f;

        [Header("Severity (weights Light, Serious, Grave)")]
        [Tooltip("At an even fight (ratio ≥ 1).")]
        [SerializeField] private Vector3 evenWeights = new(60f, 30f, 10f);
        [Tooltip("Fully outmatched (ratio 0); in between, the weights blend.")]
        [SerializeField] private Vector3 outmatchedWeights = new(20f, 40f, 40f);

        [Header("Recovery (in-game days, inclusive)")]
        [SerializeField] private Vector2Int lightDays = new(1, 2);
        [SerializeField] private Vector2Int seriousDays = new(3, 5);
        [SerializeField] private Vector2Int graveDays = new(6, 10);

        [Header("Death")]
        [SerializeField] private int deathReputation = -3;

        public float FailureInjuryChance => failureInjuryChance;
        public float FailureInjuryPerOutmatch => failureInjuryPerOutmatch;
        public float DeathRatioThreshold => deathRatioThreshold;
        public float DeathChancePerDeficit => deathChancePerDeficit;
        public float MaxDeathChance => maxDeathChance;
        public float SuccessInjuryChance => successInjuryChance;
        public Vector3 EvenWeights => evenWeights;
        public Vector3 OutmatchedWeights => outmatchedWeights;
        public int DeathReputation => deathReputation;

        public Vector2Int RecoveryDays(InjurySeverity severity)
        {
            var range = severity switch
            {
                InjurySeverity.Light => lightDays,
                InjurySeverity.Serious => seriousDays,
                InjurySeverity.Grave => graveDays,
                _ => Vector2Int.zero
            };
            return new Vector2Int(Mathf.Max(0, range.x), Mathf.Max(range.x, range.y));
        }
    }
    #endregion
    
    #region Parties
    [Serializable]
    public class PartySettings
    {
        [Tooltip("Successes the same group (none in a party) needs together to form a party.")]
        [SerializeField, Min(1)] private int formationSuccesses = 2;
        [SerializeField, Min(2)] private int minimumSize = 2;

        [Tooltip("Power bonus per success together after forming, capped below.")]
        [SerializeField, Range(0f, 0.2f)] private float teamworkPerSuccess = 0.02f;
        [SerializeField, Range(0f, 1f)] private float teamworkCap = 0.10f;

        [Tooltip("Failures in a row that break a party up.")]
        [SerializeField, Min(1)] private int disbandAfterFailures = 2;

        [Tooltip("Party names are 'The <adjective> <noun>'.")]
        [SerializeField] private string[] nameAdjectives = { "Iron", "Silver", "Crimson", "Wandering", "Golden", "Ashen", "Swift", "Stout", "Merry", "Grim" };
        [SerializeField] private string[] nameNouns = { "Wolves", "Lanterns", "Blades", "Ravens", "Oaks", "Foxes", "Shields", "Stags", "Embers", "Badgers" };

        public int FormationSuccesses => formationSuccesses;
        public int MinimumSize => minimumSize;
        public int DisbandAfterFailures => disbandAfterFailures;
        public IReadOnlyList<string> NameAdjectives => nameAdjectives ?? Array.Empty<string>();
        public IReadOnlyList<string> NameNouns => nameNouns ?? Array.Empty<string>();

        public float Teamwork(int sharedSuccesses) => Mathf.Min(teamworkCap, teamworkPerSuccess * Mathf.Max(0, sharedSuccesses));
    }
    #endregion
    
    #region Lodging
    [Serializable]
    public class LodgingSettings
    {
        [Tooltip("The bedroom facility (fac_bedroom). The first rooms of it are starter lodgings, exempt from its LIMIT.")]
        [SerializeField] private FacilityData starterFacility;

        [Tooltip("How many starter bedrooms (exempt from the limit; the opening goal).")]
        [SerializeField, Min(0)] private int starterCount = 3;

        public FacilityData StarterFacility => starterFacility;
        public int StarterCount => starterCount;
    }
    #endregion
    
    #region Quest Recall
    [Serializable]
    public class QuestRecallSettings
    {
        [Tooltip("Reputation change when the player recalls a party mid-quest (the only penalty).")]
        [SerializeField] private int reputation = -2;

        [Tooltip("Share of the quest's remaining time the party needs to get back (0.5 = half, rounded up).")]
        [SerializeField, Range(0f, 1f)] private float returnFraction = 0.5f;

        public int Reputation => reputation;
        public float ReturnFraction => returnFraction;
    }
    #endregion
    
    #region Advancement
    [Serializable]
    public class AdvancementSettings
    {
        [Tooltip("Trial fee = the promotion fee of the next rank × this.")]
        [SerializeField, Min(0f)] private float feeMultiplier = 1f;

        [Tooltip("In-game days a class trial takes (away, like an exam).")]
        [SerializeField, Min(1)] private int trialDays = 2;

        [Tooltip("Reputation when someone passes a class trial.")]
        [SerializeField] private int passReputation = 1;
        
        [Tooltip("Roster flag for someone ready for a class advancement trial (gold aside). Empty = a framed \"A\".")]
        [SerializeField] private Sprite readyIcon;

        public float FeeMultiplier => feeMultiplier;
        public int TrialDays => trialDays;
        public int PassReputation => passReputation;
        public Sprite ReadyIcon => readyIcon;
    }
    #endregion
    
    #region Text Limits
    // NOTE: Constants, not inspector values: they mirror the font and the USS box sizes, so the editor's text validator and the
    // studios read them without a scene. When a box's USS size changes, change its width here (each comment names the rule).
    public static class TextLimits
    {
        // monogram-extended at 12px (BaseFontSize): every character advances 4.5 UI px, a line is 9.49 UI px tall (× lines = a
        // box's USS max-height), and every OutlinedText adds a 2px gutter on each side. Other sizes scale both (8px: 3 / 6.33).
        public const float BaseFontSize = 12f;
        public const float SmallFontSize = 8f;
        public const float CharAdvance = 4.5f;
        public const float LineHeight = 9.49f;
        public const float Gutter = 4f;

        // Request card (the request UI remodel; previewed in the Requests Studio): name 12 characters at 12px; description 4
        // lines of 24 at 8px; "Category · Origin" 28 characters at 8px (the longest pair, "Investigation · Organization").
        // NOTE: The current board and lifted note (149px at 12px) are wider, so anything within these limits fits there too.
        public static readonly TextBox RequestTitle = new("Name", 59f, 1);
        public static readonly TextBox RequestObjective = new("Description", 77f, 4, SmallFontSize);
        public static readonly TextBox RequestMeta = new("Category · origin", 89f, 1, SmallFontSize);

        // Class and species names: 10 and 8 characters, spaces included (Class / Species Studio, Validate Text Lengths).
        // NOTE: No UI box yet — sized for 12px like the request name. When their UI exists, set these to its box widths (or
        // pass its font size).
        public static readonly TextBox ClassName = new("Class name", 50f, 1);
        public static readonly TextBox SpeciesName = new("Species name", 50f, 1);
        public static readonly TextBox EquipmentName = new("Equipment name", 80f, 1);

        // Lifted note's party column (QuestBoard.uss › .note-col--party, 119px): "Name · Lv 12".
        public static readonly TextBox NoteMember = new("Quest note member line", 119f, 1);

        // Build catalog card text (BuildMode.uss › .build-card: 104 − 2 border − 4 padding − 14 icon = 84px).
        public static readonly TextBox BuildCardLine = new("Build card line", 84f, 1);

        // Room card title (BuildMode.uss › .room-card: 156 − 2 border − 8 padding − 13 close button = 133px).
        public static readonly TextBox RoomCardTitle = new("Room card title", 133f, 1);
    }
    #endregion
    
    #region Doors
    [Serializable]
    public class DoorSettings
    {
        [Tooltip("A door opens while an adventurer is within this many units (flat distance) of it.")]
        [SerializeField, Min(0.1f)] private float openRadius = 1.6f;

        [Tooltip("Degrees per second a door leaf swings.")]
        [SerializeField, Min(1f)] private float swingSpeed = 300f;

        public float OpenRadius => openRadius;
        public float SwingSpeed => swingSpeed;
    }
    #endregion
    
    #region Interior
    [Serializable]
    public class InteriorLightSettings
    {
        [Tooltip("Daylight (0 night … 1 noon) at which interior lights start fading in.")]
        [SerializeField, Range(0f, 1f)] private float fadeStart = 0.5f;

        [Tooltip("Daylight at (and below) which they're fully on.")]
        [SerializeField, Range(0f, 1f)] private float fullOn = 0.2f;

        // 0 = off … 1 = full, smooth-stepped between the two daylight values.
        public float Strength(float daylight)
        {
            var high = Mathf.Max(fadeStart, fullOn + 0.001f);
            return Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(fullOn, high, daylight));
        }
    }
    #endregion
    
    #region Speech
    [Serializable]
    public class SpeechSettings
    {
        [Tooltip("The lines adventurers say (Create › Wanderer's Guild › Speech Library — created filled with defaults). " +
                 "Empty = no bubbles.")]
        [SerializeField] private SpeechLibrary library;

        [Header("When")]
        [Tooltip("Chance per in-game hour that an adventurer at the guild says something idle (at a random minute of the hour).")]
        [SerializeField, Range(0f, 1f)] private float chatterChance = 0.1f;
        [Tooltip("Chance a Happy / Unhappy adventurer's chatter is about their mood (never while asleep).")]
        [SerializeField, Range(0f, 1f)] private float moodChatterChance = 0.5f;
        [Tooltip("Chance each adventurer who ate supper remarks on it.")]
        [SerializeField, Range(0f, 1f)] private float wellFedChance = 0.35f;
        [Tooltip("Supper remarks come within this many in-game minutes of serving.")]
        [SerializeField, Min(0)] private int supperSpreadMinutes = 20;
        [Tooltip("In-game minutes a line waits for its speaker to come home (quest results, level-ups, injuries).")]
        [SerializeField, Min(1)] private int arrivalWaitMinutes = 120;
        [Tooltip("In-game minutes any other line may wait to be shown (busy speaker, too many bubbles) before it's dropped.")]
        [SerializeField, Min(1)] private int lineWaitMinutes = 30;

        [Header("Limits")]
        [Tooltip("Lines one adventurer may have waiting (the least important is dropped).")]
        [SerializeField, Min(1)] private int maxQueued = 2;
        [Tooltip("Most bubbles on screen at once (the pool size).")]
        [SerializeField, Min(1)] private int maxVisible = 5;
        [Tooltip("How many of those may be idle chatter.")]
        [SerializeField, Min(0)] private int maxChatterVisible = 2;

        [Header("Reading time (real seconds — frozen while paused, the same at every game speed)")]
        [SerializeField, Min(0.1f)] private float baseSeconds = 1.5f;
        [SerializeField, Min(0f)] private float secondsPerCharacter = 0.05f;
        [SerializeField, Min(0.1f)] private float maxSeconds = 4f;
        [Tooltip("Pause between two bubbles from the same adventurer.")]
        [SerializeField, Min(0f)] private float gapSeconds = 0.4f;
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.08f;
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.25f;

        [Header("Placement")]
        [Tooltip("UI pixels between the head and the tail's tip.")]
        [SerializeField, Min(0f)] private float headGapPixels = 2f;

        public SpeechLibrary Library => library;
        public float ChatterChance => chatterChance;
        public float MoodChatterChance => moodChatterChance;
        public float WellFedChance => wellFedChance;
        public int SupperSpreadMinutes => supperSpreadMinutes;
        public int ArrivalWaitMinutes => arrivalWaitMinutes;
        public int LineWaitMinutes => lineWaitMinutes;
        public int MaxQueued => maxQueued;
        public int MaxVisible => maxVisible;
        public int MaxChatterVisible => Mathf.Min(maxChatterVisible, maxVisible);
        public float GapSeconds => gapSeconds;
        public float FadeInSeconds => fadeInSeconds;
        public float FadeOutSeconds => fadeOutSeconds;
        public float HeadGapPixels => headGapPixels;

        // Seconds a line stays up: base + per character, capped.
        public float ReadingSeconds(int characters) =>
            Mathf.Clamp(baseSeconds + secondsPerCharacter * characters, baseSeconds, Mathf.Max(baseSeconds, maxSeconds));
    }
    #endregion
    
    #region Attention Markers
    [Serializable]
    public class AttentionMarkerSettings
    {
        [Tooltip("The bobbing mark above the reception desk / office while something waits there, drawn 1 sprite pixel = " +
                 "1 UI pixel. Empty = an outlined accent \"!\".")]
        [SerializeField] private Sprite icon;

        [Tooltip("Gap between the object's top and the mark's bottom at its lowest point (UI pixels).")]
        [SerializeField, Min(0f)] private float gapPixels = 3f;

        [Tooltip("How high the mark bobs (whole UI pixels; 0 = still).")]
        [SerializeField, Range(0, 6)] private int bobPixels = 2;

        [Tooltip("Seconds for one bob up and down (real time).")]
        [SerializeField, Min(0.1f)] private float bobPeriod = 1.2f;

        public Sprite Icon => icon;
        public float GapPixels => gapPixels;
        public int BobPixels => bobPixels;
        public float BobPeriod => Mathf.Max(0.1f, bobPeriod);
    }
    #endregion
    
    #region Processions
    [Serializable]
    public class ProcessionSettings
    {
        [Tooltip("Longest a departing party waits for everyone to reach the entrance (seconds at Normal speed; game speed scales " +
                 "every value here, like walking).")]
        [SerializeField, Min(0f)] private float maxGatherSeconds = 15f;
        [Tooltip("Seconds the gathered party stands together before heading out.")]
        [SerializeField, Min(0f)] private float huddleSeconds = 0.8f;
        [Tooltip("Seconds between party members walking out the door.")]
        [SerializeField, Min(0f)] private float fileGapSeconds = 0.4f;
        [Tooltip("Seconds between adventurers appearing at the entrance — a returning party comes in as a line.")]
        [SerializeField, Min(0f)] private float arrivalGapSeconds = 0.4f;

        public float MaxGatherSeconds => maxGatherSeconds;
        public float HuddleSeconds => huddleSeconds;
        public float FileGapSeconds => fileGapSeconds;
        public float ArrivalGapSeconds => arrivalGapSeconds;
    }
    #endregion
    
    #region Navigation
    [Serializable]
    public class NavigationSettings
    {
        [Tooltip("World units a NavObstacle's rectangle is grown by when deciding which cells it blocks (a cell is blocked when " +
                 "its centre falls inside). 0 = only cells whose centre it covers; negative shrinks it.")]
        [SerializeField, Range(-0.4f, 0.5f)] private float obstaclePadding = 0.1f;

        [Tooltip("Extra path cost for stepping onto a cell near a wall, another room or furniture: element 0 = touching, element 1 " +
                 "= one cell further, … Keeps avatars off the walls. Empty = no preference.")]
        [SerializeField] private float[] clearanceCosts = { 0.8f, 0.3f };

        [Tooltip("Straighten paths: skip waypoints while the straight line stays clear of walls and furniture.")]
        [SerializeField] private bool smoothPaths = true;

        public float ObstaclePadding => obstaclePadding;
        public IReadOnlyList<float> ClearanceCosts => clearanceCosts ?? Array.Empty<float>();
        public bool SmoothPaths => smoothPaths;
    }
    #endregion
    
    #region Avatar Bob
    [Serializable]
    public class AvatarBobSettings
    {
        [Tooltip("When avatars bob while walking: only for sheets without walk frames (the stand-in until walk animations " +
                 "exist), always, or never.")]
        [SerializeField] private AvatarBobMode mode = AvatarBobMode.WithoutWalkFrames;

        [Tooltip("Hop height in sheet pixels (whole pixels keep the art crisp). 0 = no hop.")]
        [SerializeField, Range(0, 4)] private int heightPixels = 2;

        [Tooltip("Side-to-side sway in sheet pixels, alternating each step. 0 = no sway.")]
        [SerializeField, Range(0, 4)] private int swayPixels = 1;

        [Tooltip("Lean toward the sway side, in degrees, around the feet. 0 = none (keeps the sprite pixel-perfect).")]
        [SerializeField, Range(0f, 12f)] private float leanDegrees = 4f;

        [Tooltip("Steps per second at Normal speed (game speed scales it, like the walking).")]
        [SerializeField, Min(0f)] private float stepsPerSecond = 4f;

        [Tooltip("Each avatar's cadence differs by up to this share, so groups don't bob in lockstep.")]
        [SerializeField, Range(0f, 0.3f)] private float cadenceVariation = 0.1f;

        public int HeightPixels => heightPixels;
        public int SwayPixels => swayPixels;
        public float LeanDegrees => leanDegrees;
        public float StepsPerSecond => stepsPerSecond;
        public float CadenceVariation => cadenceVariation;

        // NOTE: hasWalkFrames = the sheet has more than the idle column.
        public bool AppliesTo(bool hasWalkFrames) => mode switch
        {
            AvatarBobMode.Always => true,
            AvatarBobMode.Never => false,
            _ => !hasWalkFrames
        };
    }
    #endregion
    
    #region Avatar Sidestep
    [Serializable]
    public class AvatarSidestepSettings
    {
        [Tooltip("Walkers ease aside to pass each other and anyone standing in the way (off = they walk through, as before).")]
        [SerializeField] private bool enabled = true;

        [Tooltip("How far a walker eases aside (units; a cell is 1).")]
        [SerializeField, Range(0.1f, 0.8f)] private float sideDistance = 0.5f;

        [Tooltip("Extra room checked beyond the offset — about half a figure's width — so nobody leans into furniture or walls.")]
        [SerializeField, Range(0f, 0.5f)] private float clearance = 0.25f;

        [Tooltip("How far ahead (units) someone counts as in the way.")]
        [SerializeField, Min(0.5f)] private float lookAhead = 2.5f;

        [Tooltip("Someone closer than this to the walker's line (units) is in the way.")]
        [SerializeField, Min(0.1f)] private float passWidth = 1f;

        [Tooltip("Stay aside until the other is this far behind (units).")]
        [SerializeField, Min(0f)] private float keepBehind = 0.6f;

        [Tooltip("Within this distance of the route's end (units), ease back onto the line — the step onto a spot stays exact.")]
        [SerializeField, Min(0f)] private float settleDistance = 1f;

        [Tooltip("How fast the offset eases, in units per second at Normal speed (game speed scales it, like walking).")]
        [SerializeField, Min(0.1f)] private float easeSpeed = 2.5f;

        public bool Enabled => enabled;
        public float SideDistance => sideDistance;
        public float Clearance => clearance;
        public float LookAhead => lookAhead;
        public float PassWidth => passWidth;
        public float KeepBehind => keepBehind;
        public float SettleDistance => settleDistance;
        public float EaseSpeed => easeSpeed;
    }
    #endregion
    
    #region Tutorial
    [Serializable]
    public class TutorialSettings
    {
        [Tooltip("The start tutorial's own request (not from the sheet). Keep the asset OUTSIDE Data/Requests — Database › Load " +
                 "deletes request assets that aren't in the sheet. Recommended Party Size must match the starting party (2).")]
        [SerializeField] private RequestData startingRequest;

        [Tooltip("The start tutorial's rooms in build order: the hall west of the Guild Hall, the halls north and south of it, then " +
                 "a bedroom west of each hall. Debug › Tutorial › Log Placed Rooms prints these from a guild built by hand.")]
        [SerializeField] private TutorialPlacement[] placements = Array.Empty<TutorialPlacement>();

        [Tooltip("The guided tutorial's rooms take this share of their usual build time (0.25 = a quarter).")]
        [SerializeField, Range(0f, 1f)] private float guidedBuildTimeScale = 0.25f;

        [Tooltip("On: pressing Play in the Game scene without a save slot also starts with the tutorial prompt (testing). " +
                 "Off: no slot = tutorial done.")]
        [SerializeField] private bool tutorialWithoutSlot;
        
        [Header("Overlay (guided tutorial)")]
        [Tooltip("Gap between the instruction box and what it points at (UI pixels).")]
        [SerializeField, Min(0)] private int boxGap = 4;

        [Tooltip("Nearest the instruction box comes to the screen edges (UI pixels).")]
        [SerializeField, Min(0)] private int screenMargin = 4;

        [Tooltip("Top of the instruction box when it points at nothing (UI pixels — just under the HUD bar).")]
        [SerializeField, Min(0)] private int freeBoxTop = 36;

        [Tooltip("The highlight frame sits this far outside what it highlights (UI pixels).")]
        [SerializeField, Min(0)] private int highlightPadding = 2;

        [Tooltip("One blink of the highlight frame, on + off (seconds, real time).")]
        [SerializeField, Min(0.1f)] private float blinkSeconds = 0.8f;
        
        [Tooltip("Build spots are framed from the floor up to this height (units) — about a room's wall height.")]
        [SerializeField, Min(0.1f)] private float footprintHeight = 2.5f;
        
        [Header("Room guides (after the start tutorial)")]
        [Tooltip("In priority order — the first active one gets the goal line under the HUD bar.")]
        [SerializeField] private RoomGuide[] roomGuides = Array.Empty<RoomGuide>();

        public RequestData StartingRequest => startingRequest;
        public IReadOnlyList<TutorialPlacement> Placements => placements ?? Array.Empty<TutorialPlacement>();
        public float GuidedBuildTimeScale => guidedBuildTimeScale;
        public bool TutorialWithoutSlot => tutorialWithoutSlot;
        public int BoxGap => boxGap;
        public int ScreenMargin => screenMargin;
        public int FreeBoxTop => freeBoxTop;
        public int HighlightPadding => highlightPadding;
        public float BlinkSeconds => blinkSeconds;
        public float FootprintHeight => footprintHeight;
        public IReadOnlyList<RoomGuide> RoomGuides => roomGuides ?? Array.Empty<RoomGuide>();
    }
    #endregion
    
    #region Satisfaction
    [Serializable]
    public class SatisfactionSettings
    {
        [Header("Score (0–100)")]
        [Tooltip("Where a mood rests with nothing going on.")]
        [SerializeField, Range(0f, 100f)] private float baseline = 50f;
        [Tooltip("Level thresholds (ascending): below Miserable → Miserable, below Unhappy → Unhappy, from Happy → Happy.")]
        [SerializeField, Range(0f, 100f)] private float miserableBelow = 20f;
        [SerializeField, Range(0f, 100f)] private float unhappyBelow = 40f;
        [SerializeField, Range(0f, 100f)] private float happyFrom = 75f;

        [Header("Memories (fade to nothing over their days; one per reason)")]
        [SerializeField] private MoodEventValue[] memories =
        {
            new(MoodReason.NewArrival, 10f, 5f),
            new(MoodReason.AteSupper, 5f, 2f),
            new(MoodReason.WentHungry, -4f, 2f),
            new(MoodReason.QuestSucceeded, 6f, 4f),
            new(MoodReason.QuestFailed, -6f, 4f),
            new(MoodReason.GoodPay, 2f, 4f),
            new(MoodReason.PoorPay, -2f, 4f),
            new(MoodReason.Injured, -8f, 5f),
            new(MoodReason.InfirmaryCare, 5f, 4f),
            new(MoodReason.PromotionPassed, 10f, 6f),
            new(MoodReason.ExamFailed, -5f, 3f),
            new(MoodReason.ClassAdvanced, 10f, 6f),
            new(MoodReason.TrialFailed, -5f, 3f),
            new(MoodReason.PartyFormed, 5f, 4f),
            new(MoodReason.PartyBrokeUp, -6f, 4f),
            new(MoodReason.Recalled, -4f, 3f)
        };
        [Tooltip("The party share (%) that feels fair: Good Pay / Poor Pay are per 10% above / below it.")]
        [SerializeField, Range(0, 100)] private int fairSharePercent = 60;

        [Header("Situations (while they last)")]
        [SerializeField] private float lodgingOutside = -8f;
        [SerializeField] private float ownBed = 4f;
        [Tooltip("Idle dawns in a row before idling starts to hurt, then points per further idle dawn, down to the max penalty.")]
        [SerializeField, Min(0)] private int idleGraceDays = 2;
        [SerializeField] private float idlePerDay = -3f;
        [SerializeField, Min(0f)] private float idleMaxPenalty = 12f;

        [Header("Effects")]
        [Tooltip("Appeal an Unhappy / Miserable adventurer needs to sign up (1 = their normal expectation).")]
        [SerializeField, Min(1f)] private float unhappyAppeal = 1.2f;
        [SerializeField, Min(1f)] private float miserableAppeal = 1.4f;
        [Tooltip("Quest power bonus while Happy (0.03 = +3%).")]
        [SerializeField, Range(0f, 0.2f)] private float happyPowerBonus = 0.03f;
        [Tooltip("Miserable dawns in a row before a free adventurer quits (warned the day before). 0 = never.")]
        [SerializeField, Min(0)] private int leaveAfterDays = 3;
        [Tooltip("Reputation the guild loses when someone quits.")]
        [SerializeField, Min(0)] private int leaveReputation = 1;
        
        [Header("Look")]
        [Tooltip("Mood faces by level: Miserable, Unhappy, Content, Happy (12×12, Point filter). Empty = a framed coloured letter.")]
        [SerializeField] private Sprite[] moodIcons = new Sprite[4];
        [Tooltip("Mood text colours by level: Miserable, Unhappy, Content, Happy.")]
        [SerializeField] private Color[] levelColors =
        {
            new(0.86f, 0.33f, 0.31f),
            new(0.93f, 0.63f, 0.30f),
            new(0.86f, 0.84f, 0.78f),
            new(0.52f, 0.85f, 0.45f)
        };

        public float Baseline => baseline;
        public float MiserableBelow => miserableBelow;
        public float UnhappyBelow => unhappyBelow;
        public float HappyFrom => happyFrom;
        public int FairSharePercent => fairSharePercent;
        public float LodgingOutside => lodgingOutside;
        public float OwnBed => ownBed;
        public int IdleGraceDays => idleGraceDays;
        public float IdlePerDay => idlePerDay;
        public float IdleMaxPenalty => idleMaxPenalty;
        public float UnhappyAppeal => unhappyAppeal;
        public float MiserableAppeal => miserableAppeal;
        public float HappyPowerBonus => happyPowerBonus;
        public int LeaveAfterDays => leaveAfterDays;
        public int LeaveReputation => leaveReputation;

        // The tuning for a memory reason. False = not listed (that memory is never made).
        public bool TryGetMemory(MoodReason reason, out MoodEventValue value)
        {
            if (memories != null)
            {
                foreach (var candidate in memories)
                {
                    if (candidate.Reason != reason)
                        continue;
                    value = candidate;
                    return true;
                }
            }

            value = default;
            return false;
        }
        
        // NOTE: Short or empty lists → no sprite (the letter) / white.
        public Sprite IconFor(SatisfactionLevel level) =>
            moodIcons != null && (int)level < moodIcons.Length ? moodIcons[(int)level] : null;

        public Color ColorOf(SatisfactionLevel level) =>
            levelColors != null && (int)level < levelColors.Length ? levelColors[(int)level] : Color.white;
    }
    #endregion
    
    #region Platform
    [Serializable]
    public class PlatformSettings
    {
        [Tooltip("Editor only: show the web build's Options and menus (no window settings, no Quit). Saves still go to disk.")]
        [SerializeField] private bool simulateWebInEditor;

        [Tooltip("Web build: the folder in the browser's storage (IndexedDB) for saves and settings. Keep it fixed — renaming " +
                 "it loses every web player's saves.")]
        [SerializeField] private string webStorageFolder = "WanderersGuild";

        public bool SimulateWebInEditor => simulateWebInEditor;
        public string WebStorageFolder => string.IsNullOrWhiteSpace(webStorageFolder) ? "WanderersGuild" : webStorageFolder.Trim();
    }
    #endregion
    
    #region Log Book
    [Serializable]
    public class LogBookSettings
    {
        [Tooltip("In-game days an entry stays in the office log book.")]
        [SerializeField, Min(1)] private int retentionDays = 60;

        [Tooltip("Safety cap: past this many entries, the oldest are dropped even if they're recent.")]
        [SerializeField, Min(50)] private int maxEntries = 1500;

        public int RetentionDays => Mathf.Max(1, retentionDays);
        public int MaxEntries => Mathf.Max(50, maxEntries);
    }
    #endregion
}