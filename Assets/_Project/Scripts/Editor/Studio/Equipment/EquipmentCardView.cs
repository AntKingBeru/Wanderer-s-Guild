// The preview card, edited in place: each change goes into the bound draft (name and description stay within their limits
// while typing; a rank change keeps the party size within its limits) and the window is told.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using WanderersGuild;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class EquipmentCardView
    {
        private static readonly GuildRank[] Ranks = (GuildRank[])Enum.GetValues(typeof(GuildRank));
        private static readonly EquipmentType[] Types = (EquipmentType[])Enum.GetValues(typeof(EquipmentType));
        
        private readonly CardScaler _scaler = new();
        private readonly EquipmentCardLayout _layout;
        private readonly Action _onChanged;
        private readonly List<EditableTint> _tints = new();
        private EquipmentDraft _draft;
        private EquipmentSettings settings = new();
        private int totalBudget = 0;

        public VisualElement Root => _layout.Root;

        public EquipmentCardView(Action onChanged, Action<string> onRefused)
        {
            _onChanged = onChanged;
            _layout = new EquipmentCardLayout(_scaler);
            
            _layout.Rank.SetChoices(Labels(Ranks, RankLabel));
            _layout.Type.SetChoices(Labels(Types, TypeLabel));

            totalBudget = settings.StatBudget(GuildRank.F, false);
            
            _layout.Stats.Changed += growth =>
            {
                if (_draft == null)
                {
                    Edit(draft => draft.Stats = growth);
                    return;
                }
                
                // Calculating used budget and checking if I am exceeding budget.
                // If we exceed the budget, the change won't happen
                if(growth.Total > totalBudget)
                {
                    _layout.Stats.SetValue(_draft.Stats);
                }
                else
                {
                    Edit(draft => draft.Stats = growth);
                    _layout.UsedBudget.SetValue(_draft.Stats.Total);
                }
            };
            
            _layout.Icon.Picked += item =>
            {
                var sprite = item as Sprite;
                _layout.Icon.SetItem(sprite);
                Edit(draft => draft.Icon = sprite);
            };
            ResetAllData();
            GuardTexts(onRefused);
            ListenToPickers();
            AddTints();
            
        }

        public void SetZoom(int zoom) => _scaler.SetZoom(zoom);

        public void Bind(EquipmentDraft draft)
        {
            _draft = draft;
            Show();
        }

        // Puts the caret in the name (where a new request starts).
        public void FocusName()
        {
            _layout.Name.schedule.Execute(() => _layout.Name.Focus());
            ResetAllData();
        }

        private void Show()
        {
            if (_draft == null)
                return;

            SetText(_layout.Name, _draft.DisplayName);
            _layout.Rank.SetValue(RankLabel(_draft.Rank));
            _layout.Price.SetValue(_draft.Price);
            _layout.Type.SetValue(TypeLabel(_draft.Type));
            
            RefreshTints();
        }

        private void GuardTexts(Action<string> onRefused)
        {
            var title = TextLimits.EquipmentName;
            TextLimitGuard.Attach(_layout.Name, CleanName, text => text.Length, title.CharsPerLine,
                text => Edit(draft => draft.DisplayName = text),
                () => onRefused($"Name: at most {title.CharsPerLine} characters."));
        }

        private void ListenToPickers()
        {
            _layout.Rank.Field.RegisterValueChangedCallback(_ =>
            {
                PickUnlockRank(_layout.Rank.Field.index);
                UpdateTotalBudget();
                _layout.UsedBudget.SetValue(_draft.Stats.Total);
            });
            _layout.Type.Field.RegisterValueChangedCallback(_ =>
            {
                PickType(_layout.Type.Field.index);
                if (EquipmentTypeRules.IsTwoHanded(_draft.Type, false)) // For must be two handed, like bow
                {
                    ShowTwoHanded(true);
                    // Always true here no matter what
                    _layout.TwoHanded.SetEnabled(false); // Cannot be changed
                    _layout.TwoHanded.SetValueWithoutNotify(true);
                    _draft.TwoHanded = true;
                    UpdateTotalBudget(); // affected by twoHanded or not
                } 
                else if (EquipmentTypeRules.CanBeTwoHanded(_draft.Type))
                {
                    ShowTwoHanded(true);
                    _layout.TwoHanded.SetEnabled(true);
                }
                else
                {
                    ShowTwoHanded(false);
                    // Always false here no matter what
                    _layout.TwoHanded.SetEnabled(false); // Cannot be changed
                    _layout.TwoHanded.SetValueWithoutNotify(false);
                    _draft.TwoHanded = false;
                    UpdateTotalBudget(); // affected by twoHanded or not
                }
            });
            _layout.Price.Field.RegisterValueChangedCallback(evt =>
            {
                _draft.Price = evt.newValue;
            });

            _layout.TwoHanded.RegisterValueChangedCallback(evt =>
            {
                _draft.TwoHanded = evt.newValue;
                UpdateTotalBudget();
            });
        }

        // NOTE: The party choices depend on the rank, so the size is clamped into the new limits and the list rebuilt before
        // the window re-validates.
        private void PickUnlockRank(int index)
        {
            if (_draft == null || index < 0 || index >= Ranks.Length)
                return;

            _draft.Rank = Ranks[index];
            Changed();
        }
        
        private void PickType(int index)
        {
            if (_draft == null || index < 0 || index >= Types.Length)
                return;

            _draft.Type = Types[index];
            Changed();
        }

        private void Pick<T>(int index, T[] values, Action<EquipmentDraft, T> apply)
        {
            if (index >= 0 && index < values.Length)
                Edit(draft => apply(draft, values[index]));
        }

        private void Edit(Action<EquipmentDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            Changed();
        }

        private void Changed()
        {
            RefreshTints();
            _onChanged?.Invoke();
        }

        // NOTE: Dropdowns rest on a visible fill (they must read as dropdowns); text fields only tint while empty.
        private void AddTints()
        {
            var clear = Color.clear;
            var fill = EquipmentStudioConfig.DropdownFill;
            _tints.Add(new EditableTint(_layout.Name, _layout.NameInput, clear, () => string.IsNullOrEmpty(_layout.Name.value)));
            _tints.Add(new EditableTint(_layout.Rank.Field, _layout.Rank.Input, fill));
            _tints.Add(new EditableTint(_layout.Price.Field, _layout.Price.Input, fill));
            _tints.Add(new EditableTint(_layout.Type.Field, _layout.Type.Input, fill));
            foreach (var number in _layout.Stats.Numbers)
                _tints.Add(new EditableTint(number.Field, number.Input, fill));
        }

        private void RefreshTints()
        {
            foreach (var tint in _tints)
                tint.Refresh();
        }

        // NOTE: The name is one line (pasted breaks become spaces); the description keeps breaks in one style.
        private static string CleanName(string text) =>
            text.Replace("\r\n", " ").Replace('\r', ' ').Replace('\n', ' ').Replace('\t', ' ');

        private static string CleanDescription(string text) =>
            text.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\t', ' ');

        private static string RankLabel(GuildRank rank) => $"Rank {rank}";
        
        private static string TypeLabel(EquipmentType type) => $"{type}";

        private static List<string> Labels<T>(T[] values, Func<T, string> label)
        {
            List<string> labels = new(values.Length);
            labels.AddRange(values.Select(label));
            return labels;
        }

        private static void SetText(BaseField<string> field, string value)
        {
            if (field.value != value)
                field.SetValueWithoutNotify(value);
        }

        private void UpdateTotalBudget()
        {
            totalBudget = settings.StatBudget(_draft.Rank, _draft.TwoHanded);
            _layout.MaxBudget.SetValue(totalBudget);
        }

        private void ShowTwoHanded(bool shouldShow)
        {
            if (shouldShow)
            {
                _layout.TwoHanded.style.display = DisplayStyle.Flex;
                _layout.TwoHandedLabel.style.display = DisplayStyle.Flex;
            }
            else
            {
                _layout.TwoHanded.style.display = DisplayStyle.None;
                _layout.TwoHandedLabel.style.display = DisplayStyle.None;
            }
        }

        private void ResetAllData()
        {
            if (_draft == null) return;
            ShowTwoHanded(false);
            _layout.Stats.SetValue(_draft.Stats);
            UpdateTotalBudget();
            _layout.UsedBudget.SetValue(_draft.Stats.Total);
        }
    }
}