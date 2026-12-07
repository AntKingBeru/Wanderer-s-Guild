// The Classes tab's preview card, edited in place: each change goes into the bound draft, and the points, rank, affinity and
// upgrade choices are kept so the card only offers valid picks.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassCardView
    {
        private const string NoneLabel = "None";
        private const string BrokenMark = " !";

        private static readonly GuildRank[] Ranks = (GuildRank[])Enum.GetValues(typeof(GuildRank));

        // NOTE: Dungeon is never an affinity (Dungeon requests aren't random).
        private static readonly QuestCategory[] Categories =
            ((QuestCategory[])Enum.GetValues(typeof(QuestCategory))).Where(category => category != QuestCategory.Dungeon).ToArray();

        private readonly CardScaler _scaler = new();
        private readonly ClassCardLayout _layout;
        private readonly Action _onChanged;
        private readonly Action<string> _onStatus;
        private readonly List<EditableTint> _tints = new();
        private readonly List<GuildRank> _minChoices = new();
        private readonly List<GuildRank> _maxChoices = new();
        private readonly List<QuestCategory> _secondChoices = new();
        private readonly List<string> _upgradeIds = new();
        private IReadOnlyList<ClassData> _classes = Array.Empty<ClassData>();
        private ClassDraft _draft;
        private string _pendingStatus;

        public ClassCardView(Action onChanged, Action<string> onStatus)
        {
            _onChanged = onChanged;
            _onStatus = onStatus;
            _layout = new ClassCardLayout(_scaler);
            _layout.Affinity.SetChoices(Categories.Select(category => category.ToString()).ToList());

            var nameBox = TextLimits.ClassName;
            TextLimitGuard.Attach(_layout.Name, CleanName, text => text.Length, nameBox.CharsPerLine,
                text => Edit(draft => draft.DisplayName = text),
                () => onStatus($"Name: at most {nameBox.CharsPerLine} characters, no spaces."));

            _layout.GrowthPoints.Field.RegisterValueChangedCallback(evt => PickGrowthPoints(evt.newValue));
            _layout.Stats.Changed += growth => Edit(draft => draft.Growth = growth);
            _layout.Stats.Refused += message => onStatus($"Growth: {message}");
            _layout.Icon.Picked += item =>
            {
                var sprite = item as Sprite;
                _layout.Icon.SetItem(sprite);
                Edit(draft => draft.Icon = sprite);
            };

            _layout.MinRank.Field.RegisterValueChangedCallback(_ => PickMinRank(_layout.MinRank.Field.index));
            _layout.MaxRank.Field.RegisterValueChangedCallback(_ => PickMaxRank(_layout.MaxRank.Field.index));
            _layout.Affinity.Field.RegisterValueChangedCallback(_ => PickAffinity(_layout.Affinity.Field.index));
            _layout.SecondAffinity.Field.RegisterValueChangedCallback(_ => PickSecondAffinity(_layout.SecondAffinity.Field.index));
            _layout.UpgradesFrom.Field.RegisterValueChangedCallback(_ => PickUpgrade(_layout.UpgradesFrom.Field.index));

            AddTints();
        }

        public VisualElement Root => _layout.Root;

        public void SetZoom(int zoom) => _scaler.SetZoom(zoom);

        public void FocusName() => _layout.Name.schedule.Execute(() => _layout.Name.Focus());

        // Shows a draft. classes = every saved class (for the upgrade choices).
        public void Bind(ClassDraft draft, IReadOnlyList<ClassData> classes)
        {
            _draft = draft;
            _classes = classes ?? Array.Empty<ClassData>();
            if (_draft == null)
                return;

            if (_layout.Name.value != draft.DisplayName)
                _layout.Name.SetValueWithoutNotify(draft.DisplayName);
            _layout.GrowthPoints.SetValue(draft.GrowthPoints);
            _layout.Stats.SetLimits(draft.GrowthPoints, draft.GrowthPoints);
            _layout.Stats.SetValue(draft.Growth);
            _layout.Icon.SetItem(draft.Icon);
            ShowRanks();
            ShowAffinities();
            ShowUpgrades();
            RefreshTints();
        }

        #region Growth points
        // NOTE: Clamped to 1–9 (one digit). Lowering it under the points already given removes none — saving is blocked until
        // the total matches, and lowering a stat always works.
        private void PickGrowthPoints(int typed)
        {
            if (_draft == null)
                return;

            var points = Mathf.Clamp(typed, DataStudioConfig.MinGrowthPoints, DataStudioConfig.MaxGrowthPoints);
            if (points != typed)
                _layout.GrowthPoints.SetValue(points);

            _draft.GrowthPoints = points;
            _layout.Stats.SetLimits(points, points);
            if (_draft.Growth.Total > points)
                _pendingStatus = $"Growth now uses {_draft.Growth.Total} of {points} points — take some off to save.";
            Changed();
        }
        #endregion

        #region Ranks
        // NOTE: The first offers only ranks below the second, the second only ranks above the first.
        private void ShowRanks()
        {
            _minChoices.Clear();
            _maxChoices.Clear();
            foreach (var rank in Ranks)
            {
                if (rank < _draft.MaxRank)
                    _minChoices.Add(rank);
                if (rank > _draft.MinRank)
                    _maxChoices.Add(rank);
            }

            _layout.MinRank.SetChoices(_minChoices.Select(rank => rank.ToString()).ToList());
            _layout.MinRank.SetValue(_draft.MinRank.ToString());
            _layout.MaxRank.SetChoices(_maxChoices.Select(rank => rank.ToString()).ToList());
            _layout.MaxRank.SetValue(_draft.MaxRank.ToString());
        }

        private void PickMinRank(int index)
        {
            if (_draft == null || index < 0 || index >= _minChoices.Count)
                return;

            _draft.MinRank = _minChoices[index];
            ShowRanks();
            DropBrokenUpgrade();
            ShowUpgrades();
            Changed();
        }

        private void PickMaxRank(int index)
        {
            if (_draft == null || index < 0 || index >= _maxChoices.Count)
                return;

            _draft.MaxRank = _maxChoices[index];
            ShowRanks();
            Changed();
        }
        #endregion

        #region Affinities
        private void ShowAffinities()
        {
            _layout.Affinity.SetValue(_draft.Affinity.ToString());

            _secondChoices.Clear();
            _secondChoices.AddRange(Categories.Where(category => category != _draft.Affinity));
            List<string> labels = new() { NoneLabel };
            labels.AddRange(_secondChoices.Select(category => category.ToString()));
            _layout.SecondAffinity.SetChoices(labels);
            _layout.SecondAffinity.SetValue(_draft.HasSecondAffinity ? _draft.SecondAffinity.ToString() : NoneLabel);
        }

        private void PickAffinity(int index)
        {
            if (_draft == null || index < 0 || index >= Categories.Length)
                return;

            _draft.Affinity = Categories[index];
            if (_draft.HasSecondAffinity && _draft.SecondAffinity == _draft.Affinity)
            {
                _draft.ClearSecondAffinity();
                _pendingStatus = "Second affinity cleared — it was the same as the first.";
            }
            ShowAffinities();
            Changed();
        }

        // Index 0 = None.
        private void PickSecondAffinity(int index)
        {
            if (_draft == null || index < 0 || index > _secondChoices.Count)
                return;

            if (index == 0)
                _draft.ClearSecondAffinity();
            else
                _draft.SetSecondAffinity(_secondChoices[index - 1]);
            Changed();
        }
        #endregion

        #region Upgrades from
        // None + every other saved class that tops out below this class's first rank (by max rank, then name).
        // NOTE: A saved link that no longer qualifies, or whose class is gone, stays listed with " !" until changed (the
        // validator explains it).
        private void ShowUpgrades()
        {
            _upgradeIds.Clear();
            List<string> labels = new() { NoneLabel };

            var selfId = _draft.IsNew ? null : _draft.Id;
            var options = _classes.Where(data => data && data.Id != selfId && data.MaxRank < _draft.MinRank)
                                  .OrderBy(data => data.MaxRank)
                                  .ThenBy(data => data.DisplayName, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var option in options)
            {
                _upgradeIds.Add(option.Id);
                labels.Add(Label(option, options));
            }

            var shown = NoneLabel;
            var current = _draft.UpgradesFromId;
            if (!string.IsNullOrEmpty(current))
            {
                var index = _upgradeIds.IndexOf(current);
                if (index >= 0)
                {
                    shown = labels[index + 1];
                }
                else
                {
                    var found = ClassDraftValidator.Find(current, _classes);
                    shown = (found ? found.DisplayName : current) + BrokenMark;
                    _upgradeIds.Add(current);
                    labels.Add(shown);
                }
            }

            _layout.UpgradesFrom.SetChoices(labels);
            _layout.UpgradesFrom.SetValue(shown);
        }

        // Index 0 = None.
        private void PickUpgrade(int index)
        {
            if (_draft == null || index < 0 || index > _upgradeIds.Count)
                return;

            _draft.UpgradesFromId = index == 0 ? string.Empty : _upgradeIds[index - 1];
            ShowUpgrades();
            Changed();
        }

        // NOTE: Lowering the first rank can break the link — it's cleared, with a note, rather than saved by mistake.
        private void DropBrokenUpgrade()
        {
            var from = ClassDraftValidator.Find(_draft.UpgradesFromId, _classes);
            if (from == null || from.MaxRank < _draft.MinRank)
                return;

            _draft.UpgradesFromId = string.Empty;
            _pendingStatus = $"Upgrades from cleared — {from.DisplayName} reaches rank {from.MaxRank}.";
        }

        // NOTE: Same display name twice → "Name (id)", so the dropdown's labels stay unique.
        private static string Label(ClassData option, List<ClassData> options) =>
            options.Count(other => other.DisplayName == option.DisplayName) > 1 ? $"{option.DisplayName} ({option.Id})" : option.DisplayName;
        #endregion

        private void Edit(Action<ClassDraft> apply)
        {
            if (_draft == null)
                return;

            apply(_draft);
            Changed();
        }

        // NOTE: The tab clears its status line when told of a change, so a pending note is shown after that.
        private void Changed()
        {
            RefreshTints();
            _onChanged?.Invoke();
            if (_pendingStatus == null)
                return;

            _onStatus?.Invoke(_pendingStatus);
            _pendingStatus = null;
        }

        // NOTE: Everything editable rests on a visible fill, except the name, which only tints while empty.
        private void AddTints()
        {
            var fill = RequestStudioConfig.DropdownFill;
            _tints.Add(new EditableTint(_layout.Name, _layout.NameInput, Color.clear, () => string.IsNullOrEmpty(_layout.Name.value)));
            _tints.Add(new EditableTint(_layout.GrowthPoints.Field, _layout.GrowthPoints.Input, fill));
            foreach (var number in _layout.Stats.Numbers)
                _tints.Add(new EditableTint(number.Field, number.Input, fill));
            foreach (var dropdown in new[] { _layout.MinRank, _layout.MaxRank, _layout.Affinity, _layout.SecondAffinity, _layout.UpgradesFrom })
                _tints.Add(new EditableTint(dropdown.Field, dropdown.Input, fill));
            _tints.Add(new EditableTint(_layout.Icon.Root, _layout.Icon.Root, fill));
        }

        private void RefreshTints()
        {
            foreach (var tint in _tints)
                tint.Refresh();
        }

        // NOTE: Class names have no spaces — every whitespace character typed or pasted is dropped.
        private static string CleanName(string text) => new(text.Where(c => !char.IsWhiteSpace(c)).ToArray());
    }
}