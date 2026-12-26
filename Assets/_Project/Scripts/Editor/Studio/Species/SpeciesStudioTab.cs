// The Data Studio's Species tab: create, edit and delete adventurer species on a preview card — saved as SpeciesData assets with
// SpeciesDatabase rebuilt.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    [Serializable]
    public sealed class SpeciesStudioTab : CardStudioTab<SpeciesDraft, SpeciesData>
    {
        [SerializeField] private SpeciesDraft draft;
        [SerializeField] private SpeciesDraft saved;
        [SerializeField] private bool hasDraft;

        [NonSerialized] private SpeciesCardView _card;

        protected override SpeciesDraft Draft { get => draft; set => draft = value; }
        protected override SpeciesDraft Saved { get => saved; set => saved = value; }
        protected override bool HasDraft { get => hasDraft; set => hasDraft = value; }

        public override string Title => "Species";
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

        // NOTE: ApplyRecord leaves the hand-assigned name list alone.
        protected override SpeciesData Write(SpeciesDraft speciesDraft, string id) =>
            Store.Save(id, asset => asset.ApplyRecord(speciesDraft.ToRecord(id)));

        protected override VisualElement BuildCard()
        {
            _card = new SpeciesCardView(DraftEdited, SetStatus);
            return _card.Root;
        }

        protected override Vector2 CardSize => SpeciesCardLayout.CardSize;
        protected override void SetCardZoom(int value) => _card.SetZoom(value);
        protected override void ShowInCard(SpeciesDraft speciesDraft) => _card.Bind(speciesDraft);
        protected override void FocusCard() => _card.FocusName();

        protected override List<string> Problems(SpeciesDraft speciesDraft, string id) => SpeciesDraftValidator.Problems(speciesDraft);
        protected override List<string> Warnings(SpeciesDraft speciesDraft, string id) => SpeciesDraftValidator.Warnings(speciesDraft);

        protected override string TitleOf(SpeciesData asset) => asset.DisplayName;
        protected override string SearchTextOf(SpeciesData asset) => $"{asset.DisplayName} {asset.Affinity}";
        protected override string TooltipOf(SpeciesData asset) => $"Good at {asset.Affinity} · boost {asset.StatBoost}";

        // NOTE: Saved adventurers of a deleted species can't be rebuilt — AdventurerManager skips them with a warning.
        protected override string DeleteDetails(IReadOnlyList<SpeciesData> assets)
        {
            var details = assets.Count == 1 ? "Adventurers of this species in existing saves won't load."
                : "Adventurers of these species in existing saves won't load.";
            var referenced = assets.Where(GameConfigReferences.References).ToList();
            return referenced.Count == 0
                ? details
                : details + $"\n\nGameConfig refers to {string.Join(", ", referenced.Select(asset => asset.DisplayName))} " +
                  "(e.g. Starting Party) — reassign those entries.";
        }
    }
}