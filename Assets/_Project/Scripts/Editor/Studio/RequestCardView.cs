// The preview card, edited in place: each change goes into the bound draft (name and description stay within their limits
// while typing; a rank change keeps the party size within its limits) and the window is told.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class RequestCardView
    {
        private static readonly GuildRank[] Ranks = (GuildRank[])Enum.GetValues(typeof(GuildRank));
        private static readonly QuestCategory[] Categories = (QuestCategory[])Enum.GetValues(typeof(QuestCategory));
        private static readonly RequestSource[] Sources = (RequestSource[])Enum.GetValues(typeof(RequestSource));

        private readonly CardScaler _scaler = new();
        private readonly RequestCardLayout _layout;
        private readonly PartySizeRules _partyRules;
        private readonly Action _onChanged;
        private readonly List<EditableTint> _tints = new();
        private readonly List<int> _partySizes = new();
        private RequestDraft _draft;

        public VisualElement Root => _layout.Root;

        public RequestCardView(PartySizeRules partyRules, Action onChanged, Action<string> onRefused)
        {
            _partyRules = partyRules;
            _onChanged = onChanged;
            _layout = new RequestCardLayout(_scaler);

            _layout.Rank.SetChoices(Labels(Ranks, RankLabel));
            _layout.Category.SetChoices(Labels(Categories, category => category.ToString()));
            _layout.Source.SetChoices(Labels(Sources, source => source.ToString()));

            GuardTexts(onRefused);
            ListenToPickers();
            AddTints();
        }

        public void SetZoom(int zoom) => _scaler.SetZoom(zoom);

        public void Bind(RequestDraft draft)
        {
            _draft = draft;
            Show();
        }

        // Puts the caret in the name (where a new request starts).
        public void FocusName() => _layout.Name.schedule.Execute(() => _layout.Name.Focus());

        // Rebuilds the party choices for the draft's rank (e.g. after GameConfig changed). NOTE: Doesn't change the size — an
        // out-of-range size stays visible and the validator reports it.
        public void ShowPartyLimits()
        {
            if (_draft == null)
                return;

            var limits = _partyRules.For(_draft.Rank);
            _partySizes.Clear();
            List<string> labels = new();
            for (var size = limits.x; size <= limits.y; size++)
            {
                _partySizes.Add(size);
                labels.Add(PartyLabel(size));
            }

            _layout.Party.SetChoices(labels);
            _layout.Party.SetValue(PartyLabel(_draft.PartySize));
        }

        private void Show()
        {
            if (_draft == null)
                return;

            SetText(_layout.Name, _draft.DisplayName);
            _layout.Rank.SetValue(RankLabel(_draft.Rank));
            _layout.Category.SetValue(_draft.Category.ToString());
            _layout.Source.SetValue(_draft.Source.ToString());
            SetText(_layout.Description, _draft.Description);
            _layout.Reward.SetValue(_draft.Gold);

            ShowPartyLimits();
            RefreshTints();
        }

        private void GuardTexts(Action<string> onRefused)
        {
            var title = TextLimits.RequestTitle;
            TextLimitGuard.Attach(_layout.Name, CleanName, text => text.Length, title.CharsPerLine,
                text => Edit(draft => draft.DisplayName = text),
                () => onRefused($"Name: at most {title.CharsPerLine} characters."));

            var body = TextLimits.RequestObjective;
            TextLimitGuard.Attach(_layout.Description, CleanDescription, text => TextFit.CountLines(text, body.CharsPerLine),
                body.MaxLines,
                text => Edit(draft => draft.Description = text),
                () => onRefused($"Description: at most {body.MaxLines} lines of {body.CharsPerLine} characters."));
        }

        private void ListenToPickers()
        {
            _layout.Rank.Field.RegisterValueChangedCallback(_ => PickRank(_layout.Rank.Field.index));
            _layout.Party.Field.RegisterValueChangedCallback(_ =>
            {
                var index = _layout.Party.Field.index;
                if (index >= 0 && index < _partySizes.Count)
                    Edit(draft => draft.PartySize = _partySizes[index]);
            });
            _layout.Category.Field.RegisterValueChangedCallback(_ =>
                Pick(_layout.Category.Field.index, Categories, (draft, category) => draft.Category = category));
            _layout.Source.Field.RegisterValueChangedCallback(_ =>
                Pick(_layout.Source.Field.index, Sources, (draft, source) => draft.Source = source));
            _layout.Reward.Field.RegisterValueChangedCallback(evt =>
            {
                var gold = Mathf.Clamp(evt.newValue, 0, RequestStudioConfig.MaxReward);
                if (gold != evt.newValue)
                    _layout.Reward.SetValue(gold);
                Edit(draft => draft.Gold = gold);
            });
        }

        // NOTE: The party choices depend on the rank, so the size is clamped into the new limits and the list rebuilt before
        // the window re-validates.
        private void PickRank(int index)
        {
            if (_draft == null || index < 0 || index >= Ranks.Length)
                return;

            _draft.Rank = Ranks[index];
            _draft.PartySize = _partyRules.Clamp(_draft.PartySize, _draft.Rank);
            ShowPartyLimits();
            Changed();
        }

        private void Pick<T>(int index, T[] values, Action<RequestDraft, T> apply)
        {
            if (index >= 0 && index < values.Length)
                Edit(draft => apply(draft, values[index]));
        }

        private void Edit(Action<RequestDraft> apply)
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
            var fill = RequestStudioConfig.DropdownFill;
            _tints.Add(new EditableTint(_layout.Name, _layout.NameInput, clear, () => string.IsNullOrEmpty(_layout.Name.value)));
            _tints.Add(new EditableTint(_layout.Rank.Field, _layout.Rank.Input, fill));
            _tints.Add(new EditableTint(_layout.Party.Field, _layout.Party.Input, fill));
            _tints.Add(new EditableTint(_layout.Category.Field, _layout.Category.Input, fill));
            _tints.Add(new EditableTint(_layout.Source.Field, _layout.Source.Input, fill));
            _tints.Add(new EditableTint(_layout.Description, _layout.DescriptionInput, clear,
                                        () => string.IsNullOrEmpty(_layout.Description.value)));
            _tints.Add(new EditableTint(_layout.Reward.Field, _layout.Reward.Input, clear));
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
        private static string PartyLabel(int size) => $"Party of {size}";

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
    }
}