using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: [Serializable] and held by DataStudioWindow, so the equipment being edited (and its saved state) and the zoom settings
    // survive script reloads. Everything else is rebuilt by Build.
    [Serializable]
    public sealed class EquipmentStudioTab : CardStudioTab<EquipmentDraft, EquipmentData>
    {
        [SerializeField] private EquipmentDraft draft;
        [SerializeField] private EquipmentDraft saved;
        [SerializeField] private bool hasDraft;
        
        [NonSerialized] private EquipmentCardView _card;
        
        protected override EquipmentDraft Draft { get => draft; set => draft = value; }
        protected override EquipmentDraft Saved { get => saved; set => saved = value; }
        protected override bool HasDraft { get => hasDraft; set => hasDraft = value; }
        
        public override string Title => "Equipments";
        protected override string Noun => "equipment";
        protected override string PluralNoun => "equipments";
        protected override string IdPrefix => DataStudioConfig.EquipmentIdPrefix;
        
        protected override AssetStore<EquipmentData> CreateStore() =>
            new(DataStudioConfig.EquipmentFolder,
                AssetStore<EquipmentData>.DatabaseWriter<EquipmentDatabase>(DataStudioConfig.EquipmentDatabasePath,
                    (database, items) => database.SetItems(items)),
                Compare);
        
        protected override EquipmentDraft CreateNewDraft() => EquipmentDraft.CreateNew();
        protected override EquipmentDraft DraftFrom(EquipmentData asset) => EquipmentDraft.FromAsset(asset);
        
        // NOTE: Upgrades start where their class tops out — saving a new last rank moves the classes that upgrade from this one
        // and still fit above it (the others keep their ranks and are flagged on their own card).
        protected override EquipmentData Write(EquipmentDraft draft, string id)
        {
            var asset = Store.Save(id, target => target.ApplyRecord(draft.ToRow(id)));

            IReadOnlyList<EquipmentData> assets = Store.Assets;
            if (assets.Count > 0)
            {
                Store.Update(assets, other =>
                {
                    var moved = EquipmentDraft.FromAsset(other);
                    other.ApplyRecord(moved.ToRow(other.name));
                });
            }
            return asset;
        }
        
        protected override VisualElement BuildCard()
        {
            _card = new EquipmentCardView(DraftEdited, SetStatus);
            return _card.Root;
        }
        
        protected override Vector2 CardSize => EquipmentCardLayout.CardSize;
        protected override void SetCardZoom(int value) => _card.SetZoom(value);
        protected override void ShowInCard(EquipmentDraft draft) => _card.Bind(draft, Store.Assets);
        protected override void FocusCard() => _card.FocusName();
        
        protected override List<string> Problems(EquipmentDraft draft, string id) =>
            EquipmentDraftValidator.Problems(draft, id, Store.Assets);

        protected override List<string> Warnings(EquipmentDraft draft, string id) =>
            EquipmentDraftValidator.Warnings(draft, Store.Assets);
        
        protected override string BadgeOf(EquipmentData asset) => RankFormatter.BadgeLabel(asset.Rank);
        protected override string TitleOf(EquipmentData asset) => asset.DisplayName;
        
        protected override string SearchTextOf(EquipmentData asset) =>
            $"{asset.DisplayName}";

        protected override string TooltipOf(EquipmentData asset) => $"Equipment {asset.DisplayName}";
        
        // Classes upgrading from any of them become base classes; GameConfig references (Starting Party) must be reassigned.
        protected override string DeleteDetails(IReadOnlyList<EquipmentData> assets)
        {
            List<string> lines = new();
            var referenced = assets.Where(asset => GameConfigReferences.References(asset)).ToList();
            if (referenced.Count > 0)
                lines.Add($"GameConfig refers to {Names(referenced)} (e.g. Starting Party) — reassign those entries.");
            return string.Join("\n\n", lines);
        }
        
        protected override void OnDeleting(IReadOnlyList<EquipmentData> assets) =>
            Store.Update(assets, other =>
            {
                var cleaned = EquipmentDraft.FromAsset(other);
                other.ApplyRecord(cleaned.ToRow(other.name));
            });
        
        private static string Names(IEnumerable<EquipmentData> equipments) => string.Join(", ", equipments.Select(data => data.DisplayName));
        
        // By first rank, last rank, then name.
        private static int Compare(EquipmentData a, EquipmentData b)
        {
            return string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        }
    }
}
