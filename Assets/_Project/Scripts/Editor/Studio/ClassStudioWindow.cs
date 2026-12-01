// Class Studio (Tools › Wanderer's Guild › Studio): create, edit and delete adventurer classes — stats, ranks, upgrades,
// affinities, starting gear, icon — saved as ClassData assets with ClassDatabase rebuilt.
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassStudioWindow : StudioWindow<ClassDraft, ClassData>
    {
        [SerializeField] private ClassDraft draft;
        [SerializeField] private ClassDraft saved;
        [SerializeField] private bool hasDraft;

        private readonly List<EquipmentData> _equipment = new();
        private ClassEditorPane _form;

        [MenuItem(DataStudioConfig.ClassMenuPath)]
        private static void Open() => GetWindow<ClassStudioWindow>("Class Studio");

        protected override ClassDraft Draft { get => draft; set => draft = value; }
        protected override ClassDraft Saved { get => saved; set => saved = value; }
        protected override bool HasDraft { get => hasDraft; set => hasDraft = value; }

        protected override string Noun => "class";
        protected override string PluralNoun => "classes";
        protected override string IdPrefix => DataStudioConfig.ClassIdPrefix;

        protected override AssetStore<ClassData> CreateStore() =>
            new(DataStudioConfig.ClassFolder,
                AssetStore<ClassData>.DatabaseWriter<ClassDatabase>(DataStudioConfig.ClassDatabasePath,
                                                                    (database, items) => database.SetClasses(items)),
                CompareClasses);

        protected override ClassDraft CreateNewDraft() => ClassDraft.CreateNew();
        protected override ClassDraft DraftFrom(ClassData asset) => ClassDraft.FromAsset(asset);

        // NOTE: ApplyImport fills everything but the icon, which is written through its serialized field.
        protected override ClassData Write(ClassDraft classDraft, string id) =>
            Store.Save(id, asset =>
            {
                asset.ApplyImport(classDraft.ToRow(id));
                AssetIcon.Set(asset, classDraft.Icon);
            });

        protected override VisualElement BuildForm()
        {
            _form = new ClassEditorPane(DraftEdited);
            return _form.Root;
        }

        protected override void ShowInForm(ClassDraft classDraft) => _form.Show(classDraft, CurrentId, Store.Assets, _equipment);
        protected override void FocusForm() => _form.FocusName();

        protected override List<string> Problems(ClassDraft classDraft, string id) =>
            ClassDraftValidator.Problems(classDraft, id, Store);

        protected override List<string> Warnings(ClassDraft classDraft, string id) =>
            ClassDraftValidator.Warnings(classDraft, id, Graph(id), _equipment);

        protected override string BadgeOf(ClassData asset) => RankFormatter.BadgeLabel(asset.RequiredGuildRank);
        protected override string TitleOf(ClassData asset) => asset.DisplayName;
        protected override string TooltipOf(ClassData asset) => asset.Description;

        protected override string SearchTextOf(ClassData asset) =>
            $"{asset.DisplayName} {asset.Description} {string.Join(" ", asset.CategoryAffinities)}";

        // Starting gear choices: every item in the Equipment folder, by slot then name.
        protected override void ReloadExtras()
        {
            _equipment.Clear();
            _equipment.AddRange(FolderAssets.Load<EquipmentData>(DataStudioConfig.EquipmentFolder));
            _equipment.Sort(CompareEquipment);
        }

        protected override void AfterRefresh(string id) => _form?.SetLineage(Lineage(Graph(id), id));

        protected override string DeleteDetails(ClassData asset) => ClassReferences.Find(asset, Store.Assets, _equipment).Describe();

        // NOTE: Classes that upgrade to the deleted one lose just that upgrade; everything else on them is kept.
        protected override void OnDeleting(ClassData asset)
        {
            var references = ClassReferences.Find(asset, Store.Assets, _equipment);
            Store.Update(references.UpgradingFrom, other =>
            {
                var cleaned = ClassDraft.FromAsset(other);
                cleaned.RemoveUpgrade(asset.name);
                other.ApplyImport(cleaned.ToRow(other.name));
            });
        }

        private ClassUpgradeGraph Graph(string id) => new(Store.Assets, Draft, id);

        private string Lineage(ClassUpgradeGraph graph, string id)
        {
            var from = graph.LeadingTo(id);
            return from.Count == 0
                ? $"Base class — adventurers can arrive as it once the guild reaches rank {Draft.UnlockRank}."
                : $"Advanced class — reached by advancing from {string.Join(", ", from)} (guild rank {Draft.UnlockRank} needed).";
        }

        // By unlock rank, then name.
        private static int CompareClasses(ClassData a, ClassData b)
        {
            var byRank = a.RequiredGuildRank.CompareTo(b.RequiredGuildRank);
            return byRank != 0 ? byRank : string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        }

        private static int CompareEquipment(EquipmentData a, EquipmentData b)
        {
            var bySlot = a.Slot.CompareTo(b.Slot);
            return bySlot != 0 ? bySlot : string.Compare(a.DisplayName, b.DisplayName, StringComparison.OrdinalIgnoreCase);
        }
    }
}