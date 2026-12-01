// Species Studio (Tools › Wanderer's Guild › Studio): create, edit and delete adventurer species — stats, growth, icon — saved
// as SpeciesData assets with SpeciesDatabase rebuilt.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpeciesStudioWindow : StudioWindow<SpeciesDraft, SpeciesData>
    {
        [SerializeField] private SpeciesDraft draft;
        [SerializeField] private SpeciesDraft saved;
        [SerializeField] private bool hasDraft;

        private SpeciesEditorPane _form;

        [MenuItem(DataStudioConfig.SpeciesMenuPath)]
        private static void Open() => GetWindow<SpeciesStudioWindow>("Species Studio");

        protected override SpeciesDraft Draft { get => draft; set => draft = value; }
        protected override SpeciesDraft Saved { get => saved; set => saved = value; }
        protected override bool HasDraft { get => hasDraft; set => hasDraft = value; }

        protected override string Noun => "species";
        protected override string PluralNoun => "species";
        protected override string IdPrefix => DataStudioConfig.SpeciesIdPrefix;

        protected override AssetStore<SpeciesData> CreateStore() =>
            new(DataStudioConfig.SpeciesFolder,
                AssetStore<SpeciesData>.DatabaseWriter<SpeciesDatabase>(DataStudioConfig.SpeciesDatabasePath,
                                                                        (database, items) => database.SetSpecies(items)),
                (a, b) => string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase));

        protected override SpeciesDraft CreateNewDraft() => SpeciesDraft.CreateNew();
        protected override SpeciesDraft DraftFrom(SpeciesData asset) => SpeciesDraft.FromAsset(asset);

        // NOTE: ApplyImport fills everything but the icon, which is written through its serialized field.
        protected override SpeciesData Write(SpeciesDraft speciesDraft, string id) =>
            Store.Save(id, asset =>
            {
                asset.ApplyImport(speciesDraft.ToRow(id));
                AssetIcon.Set(asset, speciesDraft.Icon);
            });

        protected override VisualElement BuildForm()
        {
            _form = new SpeciesEditorPane(DraftEdited);
            return _form.Root;
        }

        protected override void ShowInForm(SpeciesDraft speciesDraft) => _form.Show(speciesDraft);
        protected override void FocusForm() => _form.FocusName();

        // NOTE: Besides the shared empty-name and ID rules: the 8-character name limit. Any stats are valid (final stats ≥ 1).
        protected override List<string> Problems(SpeciesDraft speciesDraft, string id)
        {
            List<string> problems = new();
            NameLimit.Check(TextLimits.SpeciesName, speciesDraft.DisplayName, problems);
            return problems;
        }

        protected override string TitleOf(SpeciesData asset) => asset.DisplayName;
        protected override string SearchTextOf(SpeciesData asset) => $"{asset.DisplayName} {asset.Description}";
        protected override string TooltipOf(SpeciesData asset) => asset.Description;

        protected override string DeleteDetails(SpeciesData asset)
        {
            List<string> lines = new();
            if (GameConfigReferences.References(asset))
                lines.Add("• The GameConfig prefab uses it (e.g. Starting Party) — reassign it there.");
            lines.Add("• Saved adventurers of this species can't be loaded and are dropped.");
            return string.Join("\n", lines);
        }
    }
}