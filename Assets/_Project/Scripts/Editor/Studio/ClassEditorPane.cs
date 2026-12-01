// The Class Studio form: name (10 characters), icon, description; base stats and bonus per level; unlock and max rank, a
// base/advanced line and upgrades; quest affinities; starting gear. Writes every edit into the bound draft.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassEditorPane
    {
        private static readonly List<(QuestCategory Key, string Label)> CategoryChoices = BuildCategoryChoices();

        private readonly Action _onEdited;
        private readonly LimitedNameField _name;
        private readonly ObjectField _icon;
        private readonly TextField _description;
        private readonly StatBlockField _stats;
        private readonly StatBlockField _growth;
        private readonly EnumField _unlock;
        private readonly EnumField _maxRank;
        private readonly Label _lineage;
        private readonly ChoiceToggles<string> _upgrades;
        private readonly ChoiceToggles<QuestCategory> _affinities;
        private readonly ChoiceToggles<string> _gear;
        private ClassDraft _draft;

        public VisualElement Root { get; }

        public ClassEditorPane(Action onEdited)
        {
            _onEdited = onEdited;
            Root = StudioForm.Page();

            _name = new LimitedNameField("Name", TextLimits.ClassName, text => Edit(draft => draft.DisplayName = text));
            _icon = StudioForm.SpriteField("Icon", sprite => Edit(draft => draft.Icon = sprite));
            _description = StudioForm.TextInput("Description", true, text => Edit(draft => draft.Description = text));
            Root.Add(StudioForm.Section("Identity", _name.Root, _icon, _description));

            _stats = new StatBlockField("Base stats", "Added to the species' base stats.",
                                        stats => Edit(draft => draft.BaseStats = stats));
            _growth = new StatBlockField("Bonus per level", "Added on top of the species' growth for every level after the first.",
                                         stats => Edit(draft => draft.Growth = stats));
            Root.Add(StudioForm.Section("Stats", _stats.Root, _growth.Root));

            _unlock = StudioForm.Choice("Unlock (guild rank)", DataStudioConfig.DefaultUnlockRank,
                                        rank => Edit(draft => draft.UnlockRank = rank));
            _unlock.tooltip = "Guild rank needed before adventurers of this class can arrive or advance into it.";
            _maxRank = StudioForm.Choice("Max adventurer rank", DataStudioConfig.DefaultMaxRank,
                                         rank => Edit(draft => draft.MaxRank = rank));
            _maxRank.tooltip = "Highest rank an adventurer of this class reaches; past it they must advance to another class.";
            _lineage = StudioForm.Note();
            _upgrades = new ChoiceToggles<string>("No other classes yet.", ids => Edit(draft => draft.SetUpgrades(ids)));
            Root.Add(StudioForm.Section("Progression", _unlock, _maxRank, _lineage, StudioForm.Caption("Can advance to"),
                                        _upgrades.Root));

            _affinities = new ChoiceToggles<QuestCategory>("No categories.",
                                                           categories => Edit(draft => draft.SetAffinities(categories)));
            Root.Add(StudioForm.Section("Quest affinities", _affinities.Root));

            _gear = new ChoiceToggles<string>("No equipment imported yet (Database › Load).",
                                              ids => Edit(draft => draft.SetStartingGear(ids)));
            Root.Add(StudioForm.Section("Starting gear",
                                        StudioForm.Caption("Every new adventurer of this class arrives wearing these."), _gear.Root));
        }
        
        public void Show(ClassDraft draft, string id, IReadOnlyList<ClassData> classes, IReadOnlyList<EquipmentData> equipment)
        {
            _draft = draft;
            _name.SetValue(draft.DisplayName);
            StudioForm.SetSprite(_icon, draft.Icon);
            StudioForm.Set(_description, draft.Description);
            _stats.SetValue(draft.BaseStats);
            _growth.SetValue(draft.Growth);
            StudioForm.SetChoice(_unlock, draft.UnlockRank);
            StudioForm.SetChoice(_maxRank, draft.MaxRank);
            _upgrades.Show(UpgradeChoices(classes, id), draft.Upgrades, missing => $"{missing} (missing)");
            _affinities.Show(CategoryChoices, draft.Affinities, category => category.ToString());
            _gear.Show(GearChoices(equipment), draft.StartingGear, missing => $"{missing} (not in equipment)");
        }

        // The "Base class — …" / "Advanced class — …" line (the window works it out from every class).
        public void SetLineage(string text) => _lineage.text = text;

        public void FocusName() => _name.Focus();

        private void Edit(Action<ClassDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            _onEdited();
        }

        // Every saved class except this one: "Knight (class_Knight)".
        private static List<(string Key, string Label)> UpgradeChoices(IReadOnlyList<ClassData> classes, string ownId) =>
            (from data in classes where data && !string.Equals(data.name, ownId, StringComparison.OrdinalIgnoreCase)
                select (data.name, $"{data.DisplayName} ({data.name})")).ToList();

        // "Basic Sword · Weapon · two-handed · starter" (starter = not sold in the armory).
        private static List<(string Key, string Label)> GearChoices(IReadOnlyList<EquipmentData> equipment)
        {
            List<(string Key, string Label)> choices = new();
            foreach (var item in equipment)
            {
                if (!item)
                    continue;

                var label = $"{item.DisplayName} · {item.Slot}";
                if (item.TwoHanded)
                    label += " · two-handed";
                if (!item.IsSoldInArmory)
                    label += " · starter";
                choices.Add((item.Id, label));
            }
            return choices;
        }

        private static List<(QuestCategory Key, string Label)> BuildCategoryChoices() =>
            (from QuestCategory category in Enum.GetValues(typeof(QuestCategory)) select (category, category.ToString())).ToList();
    }
}