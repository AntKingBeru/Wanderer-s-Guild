// The Data Studio's Classes tab: create, edit and delete adventurer classes on a preview card — saved as ClassData assets with
// ClassDatabase rebuilt.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    [Serializable]
    public sealed class ClassStudioTab : CardStudioTab<ClassDraft, ClassData>
    {
        [SerializeField] private ClassDraft draft;
        [SerializeField] private ClassDraft saved;
        [SerializeField] private bool hasDraft;

        [NonSerialized] private ClassCardView _card;

        protected override ClassDraft Draft { get => draft; set => draft = value; }
        protected override ClassDraft Saved { get => saved; set => saved = value; }
        protected override bool HasDraft { get => hasDraft; set => hasDraft = value; }

        public override string Title => "Classes";
        protected override string Noun => "class";
        protected override string PluralNoun => "classes";
        protected override string IdPrefix => DataStudioConfig.ClassIdPrefix;

        protected override AssetStore<ClassData> CreateStore() =>
            new(DataStudioConfig.ClassFolder,
                AssetStore<ClassData>.DatabaseWriter<ClassDatabase>(DataStudioConfig.ClassDatabasePath,
                                                                    (database, items) => database.SetClasses(items)),
                Compare);

        protected override ClassDraft CreateNewDraft() => ClassDraft.CreateNew();
        protected override ClassDraft DraftFrom(ClassData asset) => ClassDraft.FromAsset(asset);

        // NOTE: Upgrades start where their class tops out — saving a new last rank moves the classes that upgrade from this one
        // and still fit above it (the others keep their ranks and are flagged on their own card).
        protected override ClassData Write(ClassDraft classDraft, string id)
        {
            var asset = Store.Save(id, target => target.ApplyRecord(classDraft.ToRecord(id)));

            var realign = ClassDraftValidator.ToRealign(id, asset.MaxRank, Store.Assets);
            if (realign.Count > 0)
            {
                Store.Update(realign, other =>
                {
                    var moved = ClassDraft.FromAsset(other);
                    moved.MinRank = asset.MaxRank;
                    other.ApplyRecord(moved.ToRecord(other.name));
                });
            }
            return asset;
        }

        protected override VisualElement BuildCard()
        {
            _card = new ClassCardView(DraftEdited, SetStatus);
            return _card.Root;
        }

        protected override Vector2 CardSize => ClassCardLayout.CardSize;
        protected override void SetCardZoom(int value) => _card.SetZoom(value);
        protected override void ShowInCard(ClassDraft classDraft) => _card.Bind(classDraft, Store.Assets);
        protected override void FocusCard() => _card.FocusName();

        protected override List<string> Problems(ClassDraft classDraft, string id) =>
            ClassDraftValidator.Problems(classDraft, id, Store.Assets);

        protected override List<string> Warnings(ClassDraft classDraft, string id) =>
            ClassDraftValidator.Warnings(classDraft, Store.Assets);

        protected override string BadgeOf(ClassData asset) => RankFormatter.BadgeLabel(asset.MinRank);
        protected override string TitleOf(ClassData asset) => asset.DisplayName;

        protected override string SearchTextOf(ClassData asset) =>
            $"{asset.DisplayName} {asset.MinRank} {asset.MaxRank} {string.Join(" ", asset.CategoryAffinities)} {asset.UpgradesFromId}";

        protected override string TooltipOf(ClassData asset) =>
            $"Ranks {asset.MinRank} to {asset.MaxRank} · {asset.GrowthPoints} points per level · " +
            $"{string.Join(", ", asset.CategoryAffinities)}" +
            (asset.IsBaseClass ? " · base class" : $" · upgrades from {asset.UpgradesFromId}");

        // Classes upgrading from any of them become base classes; GameConfig references (Starting Party) must be reassigned.
        protected override string DeleteDetails(IReadOnlyList<ClassData> assets)
        {
            List<string> lines = new();
            var dependents = OutsideDependents(assets);
            if (dependents.Count > 0)
                lines.Add($"These classes upgrade from one being deleted and become base classes: {Names(dependents)}.");

            var referenced = assets.Where(asset => GameConfigReferences.References(asset)).ToList();
            if (referenced.Count > 0)
                lines.Add($"GameConfig refers to {Names(referenced)} (e.g. Starting Party) — reassign those entries.");
            return string.Join("\n\n", lines);
        }

        protected override void OnDeleting(IReadOnlyList<ClassData> assets) =>
            Store.Update(OutsideDependents(assets), other =>
            {
                var cleaned = ClassDraft.FromAsset(other);
                cleaned.UpgradesFromId = string.Empty;
                other.ApplyRecord(cleaned.ToRecord(other.name));
            });

        // NOTE: Saved classes upgrading from one of these that aren't being deleted themselves (those are left alone).
        private List<ClassData> OutsideDependents(IReadOnlyList<ClassData> deleting) =>
            deleting.SelectMany(asset => ClassDraftValidator.Dependents(asset.Id, Store.Assets))
                .Where(other => !deleting.Contains(other)).Distinct().ToList();

        private static string Names(IEnumerable<ClassData> classes) => string.Join(", ", classes.Select(data => data.DisplayName));

        // By first rank, last rank, then name.
        private static int Compare(ClassData a, ClassData b)
        {
            var byMin = a.MinRank.CompareTo(b.MinRank);
            if (byMin != 0)
                return byMin;
            var byMax = a.MaxRank.CompareTo(b.MaxRank);
            return byMax != 0 ? byMax : string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        }
    }
}