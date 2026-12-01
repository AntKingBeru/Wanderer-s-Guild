// The Species Studio form: name (8 characters), icon, description, base stats and growth per level. Writes every edit into the
// bound draft.
using System;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpeciesEditorPane
    {
        private readonly Action _onEdited;
        private readonly LimitedNameField _name;
        private readonly ObjectField _icon;
        private readonly TextField _description;
        private readonly StatBlockField _stats;
        private readonly StatBlockField _growth;
        private SpeciesDraft _draft;

        public VisualElement Root { get; }

        public SpeciesEditorPane(Action onEdited)
        {
            _onEdited = onEdited;
            Root = StudioForm.Page();

            _name = new LimitedNameField("Name", TextLimits.SpeciesName, text => Edit(draft => draft.DisplayName = text));
            _icon = StudioForm.SpriteField("Icon", sprite => Edit(draft => draft.Icon = sprite));
            _description = StudioForm.TextInput("Description", true, text => Edit(draft => draft.Description = text));
            Root.Add(StudioForm.Section("Identity", _name.Root, _icon, _description));

            _stats = new StatBlockField("Base stats", "Added to the class's base stats; may be negative.",
                                        stats => Edit(draft => draft.Stats = stats));
            _growth = new StatBlockField("Growth per level", "General growth every level after the first, whatever the class.",
                                         stats => Edit(draft => draft.Growth = stats));
            Root.Add(StudioForm.Section("Stats", _stats.Root, _growth.Root,
                                        StudioForm.Caption("Final stats = class + species base + (species growth + class bonus) × (level − 1), each at least 1.")));
        }

        public void Show(SpeciesDraft draft)
        {
            _draft = draft;
            _name.SetValue(draft.DisplayName);
            StudioForm.SetSprite(_icon, draft.Icon);
            StudioForm.Set(_description, draft.Description);
            _stats.SetValue(draft.Stats);
            _growth.SetValue(draft.Growth);
        }

        public void FocusName() => _name.Focus();

        private void Edit(Action<SpeciesDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            _onEdited();
        }
    }
}