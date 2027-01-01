// The Cleanup folder map: where every script folder, data class and ScriptableObject asset goes. Screens stay put
// until the UI overhaul (Panels, UI/Quests, UI/Adventurer, UI/LogBook, UI/Progression, UI/Build).
using System;
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ReorgMap
    {
        public const string Root = "Assets/_Project/";
        private const string S = Root + "Scripts/";
        private const string I = S + "Interfaces";
        private const string D = Root + "ScriptableObjects/Scripts";
        private const string E = S + "Editor";

        private static List<ReorgRule> _rules;

        // NOTE: A file rule beats a folder rule; among folder rules the longest source wins (ReorgPlanner.Match).
        public static IReadOnlyList<ReorgRule> Rules => _rules ??= Build();

        // Deleted outright (folders or files).
        public static IReadOnlyList<string> Deletes { get; } = new[] { E + "/Migrations" };

        // "Assets/_Project/Scripts/X.cs" → "Scripts/X.cs", for the dry-run list.
        public static string Short(string path) => path.StartsWith(Root, StringComparison.Ordinal) ? path.Substring(Root.Length) : path;

        private static List<ReorgRule> Build()
        {
            var rules = new List<ReorgRule>();
            void Folder(string source, string destination) => rules.Add(new ReorgRule(source, destination));
            void Asset(string path, string destination) => rules.Add(new ReorgRule(path, destination));
            void Files(string folder, string names, string destination)
            {
                foreach (var name in names.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    rules.Add(new ReorgRule($"{folder}/{name}.cs", destination));
            }

            // ---- App
            Folder(S + "Scenes/", S + "App/Scenes/");
            Folder(S + "States/", S + "App/States/");
            Folder(S + "Commands/", S + "App/Commands/");
            Folder(S + "Saves/", S + "App/Saves/");
            Folder(S + "Settings/", S + "App/Settings/");
            Files(S + "Settings", "PixelDropdown PixelDropdownBase PixelChecklistDropdown DropdownPopup OptionsCycler KeepSettingsPrompt", S + "UI/Controls/");
            Folder(S + "Audio/", S + "App/Audio/");
            Folder(S + "Input/", S + "App/Input/");
            Folder(S + "Tweens/", S + "App/Tweens/");
            Folder(S + "Cutscenes/", S + "App/Cutscenes/");
            Folder(S + "Guild/Naming/", S + "App/Intro/");
            Files(S + "Guild", "GameExitFlow", S + "App/Scenes/");
            Files(S + "Guild", "PauseMenuController", S + "UI/Hud/");

            // ---- Systems
            Folder(S + "Guild/", S + "Systems/Guild/");
            Folder(S + "Adventurers/", S + "Systems/Adventurers/");
            Files(S + "Adventurers", "AdvancementManager AdvancementRules AdvancementFormatter PromotionManager PromotionRules LevelRules ClassLineage", S + "Systems/Adventurers/Progression/");
            Files(S + "Adventurers", "RosterFilterRules RosterReadinessRules RosterSorter", S + "Systems/Adventurers/Roster/");
            Files(S + "Adventurers", "RecruitFormatter", S + "Systems/Recruitment/");
            Files(S + "Adventurers", "AdventurerCardController", S + "UI/WorldCards/");
            Files(S + "Adventurers", "PlaceholderAvatarSheets", S + "Placeholders/");
            Folder(S + "Adventurers/Party/", S + "Systems/Adventurers/Parties/");
            Folder(S + "Quests/", S + "Systems/Quests/");
            Files(S + "Quests", "ActiveRequest RequestBoard RequestFormatter RequestGenerator RequestManager", S + "Systems/Quests/Requests/");
            Files(S + "Quests", "InjuryManager QuestRisks", S + "Systems/Quests/Injuries/");
            Folder(S + "Build/", S + "Systems/Build/");
            Files(S + "Build", "BuildGrid BuildPieceLayout BuildingLayout PlacedRoomPart LayoutChange", S + "Systems/Build/Layout/");
            Files(S + "Build", "Room RoomMap RoomMapBuilder RoomDetector RoomIdMatcher RoomStates RoomChangeEvaluator", S + "Systems/Build/Rooms/");
            Files(S + "Build", "RoomPartPlan RoomPartPlanner RoomPartNetwork GuildDoorLaneRule GuildDoorLanes", S + "Systems/Build/Planning/");
            Files(S + "Build", "LayoutLoader LayoutSaver LayoutReport StartingLayoutValidator", S + "Systems/Build/Persistence/");
            Files(S + "Build", "BuildMoney GuildBuildWallet UnlimitedBuildWallet", S + "Systems/Build/Economy/");
            Files(S + "Build", "CutawayRules", S + "World/Build/Views/");
            Folder(S + "Build/Items/", S + "Systems/Build/Items/");
            Folder(S + "Build/Tools/", S + "World/Build/Tools/");
            Folder(S + "Build/Views/", S + "World/Build/Views/");
            Folder(S + "Build/Design/", S + "World/Build/Design/");
            foreach (var system in new[] { "Recruitment", "Lodging", "Infirmary", "Equipment", "Satisfaction", "LogBook", "Time" })
                Folder(S + system + "/", S + "Systems/" + system + "/");
            Files(S + "Time", "DayNightCycle SunController", S + "World/Lighting/");

            // ---- World
            Files(S + "World", "ActivitySpot ActivitySpotRegistry", S + "World/Spots/");
            Files(S + "World", "AttentionMarkerDirector AttentionRules GuildInteractable GuildInteractables GuildInteractionController InteractableLabels WorldHoverLabel", S + "World/Interaction/");
            Files(S + "World", "PixelOutlineFeature PixelOutlineRequests WorldRenderTarget", S + "World/Rendering/");
            Files(S + "World", "QuestBoardPapers", S + "World/Props/");
            Folder(S + "Camera/", S + "World/Camera/");
            Folder(S + "Background/", S + "World/MenuBackground/");

            // ---- UI
            Files(S + "UI", "FloatingNumberView IconSlot OutlinedText PixelShake PixelUIScaler TextFit", S + "UI/Framework/");
            Files(S + "UI/MainMenu", "MenuPanel MenuPanelHost MenuNavigation PanelTransitionAnimator", S + "UI/Framework/");
            Files(S + "UI/MainMenu", "MainMenuEntry MainMenuPresenter MainMenuView MenuButtonFeedback MenuEntranceAnimator", S + "UI/Front/MainMenu/");
            Folder(S + "UI/Guild/", S + "UI/Hud/");
            Files(S + "UI/Guild", "GuildNamingView", S + "UI/Front/Intro/");
            Folder(S + "UI/Time/", S + "UI/Hud/");
            Files(S + "UI/Time", "SeasonPlaceholderIcons", S + "Placeholders/");
            Folder(S + "UI/World/", S + "UI/WorldCards/");
            Folder(S + "UI/Splash/", S + "UI/Front/Splash/");
            Folder(S + "UI/Title/", S + "UI/Front/Title/");
            Folder(S + "UI/SaveSlots/", S + "UI/Front/SaveSlots/");
            Folder(S + "UI/Settings/", S + "UI/Front/Settings/");
            Folder(S + "UI/Cutscenes/", S + "UI/Front/Cutscenes/");
            Folder(S + "Text/", S + "UI/Text/");
            Folder(S + "Testing/", S + "Placeholders/");

            // ---- Interfaces (one folder, sub-folders per system)
            Files(I, "IIdentifiable ISaveContributor IState", I + "/Core/");
            Files(I, "IMenuCommand IMenuPanelHost", I + "/UI/");
            Files(I, "IBuildTool IBuildWallet IItemChangeValidator IRoomChangeValidator IRoomContents IRotatableTool IWorldPointer", I + "/Build/");
            Files(I, "IGuestAvatarHost IProcessionHost INavGrid IWorldInteractable", I + "/World/");
            Files(I, "ICharacterReaction IRevealTarget", I + "/Front/");

            // ---- Data classes (out of ScriptableObjects/Scripts)
            Files(D, "AdventurerNameList AdventurerSpriteSheet AvatarSheetCatalog ClassData ClassDatabase SpeciesData SpeciesDatabase", S + "Data/Adventurers/");
            Files(D, "EquipmentData EquipmentDatabase", S + "Data/Equipment/");
            Files(D, "RequestData RequestDatabase QuestCategoryIcons", S + "Data/Quests/");
            Files(D, "RoomPartData RoomPartDatabase StartingLayoutData", S + "Data/Build/");
            Folder(D + "/Placeables/", S + "Data/Build/Placeables/");
            Files(D, "CreditsData CutsceneData", S + "Data/Front/");
            Files(D, "GuildHudArt", S + "Data/UI/");
            Files(D, "SpeechLibrary", S + "Data/World/");

            // ---- ScriptableObject assets → Data, test prefabs → Prefabs/Build
            Folder(Root + "ScriptableObjects/Cutscenes/", Root + "Data/Cutscenes/");
            Folder(Root + "ScriptableObjects/Names/", Root + "Data/Names/");
            Folder(Root + "ScriptableObjects/SpriteSheets/", Root + "Data/SpriteSheets/");
            Asset(Root + "ScriptableObjects/AdventurerNameList.asset", Root + "Data/Names/");
            Asset(Root + "ScriptableObjects/CreditsData.asset", Root + "Data/Front/");
            Asset(Root + "ScriptableObjects/GuildHudArt.asset", Root + "Data/UI/");
            Asset(Root + "ScriptableObjects/QuestCategoryIcons.asset", Root + "Data/Quests/");
            Asset(Root + "ScriptableObjects/SpeechLibrary.asset", Root + "Data/Speech/");
            Folder(Root + "Prefabs/Testing/", Root + "Prefabs/Build/RoomParts/");

            // ---- Editor
            Folder(E + "/Database/", E + "/Tools/");
            Files(E + "/Database", "NameTextCheck RequestTextCheck TextLengthValidator", E + "/Tools/TextChecks/");
            Files(E, "AdventurerDataTextCheck", E + "/Tools/TextChecks/");
            Folder(E + "/Lodging/", E + "/Tests/");
            Folder(E + "/Recruitment/", E + "/Tests/");
            Files(E + "/Build", "BuildItemRulesSelfTest BuildLayoutSelfTest BuildNavRulesSelfTest BuildToolRulesSelfTest BuildViewRulesSelfTest", E + "/Tests/");

            return rules;
        }
    }
}