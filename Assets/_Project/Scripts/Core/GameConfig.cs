// The single access point for the game's settings. Each section is its own asset in the Config Set, looked up by type;
// edit them in Tools › Wanderer's Guild › Game Config. Runs first (order −101) and lives across scenes.
using UnityEngine;

namespace WanderersGuild
{
    [DefaultExecutionOrder(-101)]
    public class GameConfig : Singleton<GameConfig>
    {
        [Tooltip("Every section asset (Data/Config/ConfigSet). Edit the values in Tools › Wanderer's Guild › Game Config.")]
        [SerializeField] private ConfigSet configSet;

        protected override bool PersistsAcrossScenes => true;

        // NOTE: For editor tools and checks; game code reads the typed properties below.
        public ConfigSet Set => configSet;

        #region App (scenes, input, settings, saves, audio, platform)
        public SceneSettings Scenes => Get<SceneSettings>();
        public TransitionSettings Transitions => Get<TransitionSettings>();
        public TweeningSettings Tweening => Get<TweeningSettings>();
        public InputBindingSettings InputBindings => Get<InputBindingSettings>();
        public ControlsSettings Controls => Get<ControlsSettings>();
        public PlatformSettings Platform => Get<PlatformSettings>();
        public PlayerSettingsConfig PlayerSettings => Get<PlayerSettingsConfig>();
        public DisplaySettingsConfig DisplaySettings => Get<DisplaySettingsConfig>();
        public SaveSlotSettings SaveSlots => Get<SaveSlotSettings>();
        public UIScaleSettings UIScale => Get<UIScaleSettings>();
        public AudioMixerSettings AudioMixer => Get<AudioMixerSettings>();
        public MusicSettings Music => Get<MusicSettings>();
        public UISoundSettings UISounds => Get<UISoundSettings>();
        public SaveGameSettings SaveGame => Get<SaveGameSettings>();
        #endregion

        #region Front end (splash, title, menus, intro)
        public SplashSettings Splash => Get<SplashSettings>();
        public TitleScreenSettings TitleScreen => Get<TitleScreenSettings>();
        public CameraPanSettings CameraPan => Get<CameraPanSettings>();
        public ParallaxSettings Parallax => Get<ParallaxSettings>();
        public PupilFollowSettings PupilFollow => Get<PupilFollowSettings>();
        public TitleCharacterReactionSettings TitleCharacterReactions => Get<TitleCharacterReactionSettings>();
        public MenuButtonSettings MenuButtons => Get<MenuButtonSettings>();
        public MenuEntranceSettings MenuEntrance => Get<MenuEntranceSettings>();
        public PanelTransitionSettings PanelTransitions => Get<PanelTransitionSettings>();
        public CreditsSettings Credits => Get<CreditsSettings>();
        public IntroSettings Intro => Get<IntroSettings>();
        #endregion

        #region Guild
        public NewGuildSettings NewGuild => Get<NewGuildSettings>();
        public GuildRankSettings GuildRanks => Get<GuildRankSettings>();
        public ReputationSettings Reputation => Get<ReputationSettings>();
        public GuildHudSettings GuildHud => Get<GuildHudSettings>();
        #endregion

        #region Time and lighting
        public TimeSettings Time => Get<TimeSettings>();
        public LightingSettings Lighting => Get<LightingSettings>();
        #endregion

        #region Quests
        public RequestSettings Requests => Get<RequestSettings>();
        public ApplicationSettings Applications => Get<ApplicationSettings>();
        public QuestSettings Quests => Get<QuestSettings>();
        public QuestClipboardSettings QuestClipboard => Get<QuestClipboardSettings>();
        public QuestPanelSettings QuestPanel => Get<QuestPanelSettings>();
        public InjurySettings Injuries => Get<InjurySettings>();
        public QuestRecallSettings QuestRecall => Get<QuestRecallSettings>();
        #endregion

        #region Adventurers
        public AdventurerSettings Adventurers => Get<AdventurerSettings>();
        public PromotionSettings Promotion => Get<PromotionSettings>();
        public RecruitmentSettings Recruitment => Get<RecruitmentSettings>();
        public PartySettings Parties => Get<PartySettings>();
        public AdvancementSettings Advancement => Get<AdvancementSettings>();
        public SatisfactionSettings Satisfaction => Get<SatisfactionSettings>();
        #endregion

        #region World
        public WorldViewSettings WorldView => Get<WorldViewSettings>();
        public GuildCameraSettings GuildCamera => Get<GuildCameraSettings>();
        public InteractionSettings Interaction => Get<InteractionSettings>();
        public AvatarSettings Avatars => Get<AvatarSettings>();
        public DoorSettings Doors => Get<DoorSettings>();
        public InteriorLightSettings InteriorLights => Get<InteriorLightSettings>();
        public SpeechSettings Speech => Get<SpeechSettings>();
        public AttentionMarkerSettings AttentionMarkers => Get<AttentionMarkerSettings>();
        public ProcessionSettings Processions => Get<ProcessionSettings>();
        public NavigationSettings Navigation => Get<NavigationSettings>();
        public AvatarBobSettings AvatarBob => Get<AvatarBobSettings>();
        public AvatarSidestepSettings AvatarSidestep => Get<AvatarSidestepSettings>();
        #endregion

        #region Build
        public BuildSettings Build => Get<BuildSettings>();
        public BuildViewSettings BuildViews => Get<BuildViewSettings>();
        public BuildToolSettings BuildTools => Get<BuildToolSettings>();
        #endregion

        #region Equipment
        public EquipmentSettings Equipment => Get<EquipmentSettings>();
        #endregion

        #region Log Book
        public LogBookSettings LogBook => Get<LogBookSettings>();
        #endregion

        protected override void OnSingletonAwake()
        {
            if (!configSet)
                Debug.LogError("[Config] GameConfig has no Config Set — every section uses its code defaults.", this);
        }

        // NOTE: Every property goes through here: the set's section of that type, or its code defaults if there's no set.
        private T Get<T>() where T : ConfigSection => configSet ? configSet.Get<T>() : ConfigFallbacks.For<T>();
    }
}