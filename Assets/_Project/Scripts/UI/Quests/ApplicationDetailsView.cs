// The applications details pane: one scroll view with the quest summary and every applicant (each with Decline);
// the potion choice, Decline all and Approve stay below it.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    public sealed class ApplicationDetailsView
    {
        private const string WarningClass = "app-potion-effect--warning";

        private readonly ScrollView _content;
        private readonly OutlinedText _empty;
        private readonly OutlinedText _title;
        private readonly OutlinedText _meta;
        private readonly OutlinedText _terms;
        private readonly OutlinedText _split;
        private readonly OutlinedText _timeChance;
        private readonly OutlinedText _hint;
        private readonly VisualElement _potionRow;
        private readonly OutlinedText _potionLabel;
        private readonly OutlinedText _potionEffect;
        private readonly VisualElement _applicantList;
        private readonly IconSlot _potionIcon;
        private readonly List<ApplicantRowView> _applicants = new();
        private readonly List<Button> _declineButtons = new();

        public Button DeclineAll { get; }
        public Button Approve { get; }
        public Button Potion { get; }

        // The pooled per-applicant Decline buttons, in list order (for setup and navigation).
        public IReadOnlyList<Button> DeclineButtons => _declineButtons;

        private ApplicationDetailsView(VisualElement root)
        {
            _content = root.Q<ScrollView>("app-content");
            _empty = root.Q<OutlinedText>("app-empty");
            _title = root.Q<OutlinedText>("app-title");
            _meta = root.Q<OutlinedText>("app-meta");
            _terms = root.Q<OutlinedText>("app-terms");
            _split = root.Q<OutlinedText>("app-split");
            _timeChance = root.Q<OutlinedText>("app-time-chance");
            _hint = root.Q<OutlinedText>("app-hint");
            _potionRow = root.Q<VisualElement>("app-potion-row");
            _potionEffect = root.Q<OutlinedText>("app-potion-effect");
            _applicantList = root.Q<VisualElement>("app-applicants");
            _potionIcon = IconSlot.Bind(root, "app-potion-icon");
            DeclineAll = root.Q<Button>("app-decline-all");
            Approve = root.Q<Button>("app-approve");
            Potion = root.Q<Button>("app-potion");
            _potionLabel = root.Q<OutlinedText>("app-potion-label");
        }

        private bool IsComplete =>
            _content != null && _empty != null && _title != null && _meta != null && _terms != null && _split != null &&
            _timeChance != null && _hint != null && _potionRow != null && _potionEffect != null && _potionLabel != null &&
            _applicantList != null && _potionIcon != null && DeclineAll != null && Approve != null && Potion != null;

        /// <param name="root"></param>
        /// <param name="maxApplicants">Pooled applicant rows — the largest party size the settings allow.</param>
        /// <param name="onDecline"></param>
        public static ApplicationDetailsView Bind(VisualElement root, int maxApplicants, Action<Adventurer> onDecline)
        {
            ApplicationDetailsView view = new(root);
            if (!view.IsComplete)
                return null;

            // NOTE: The whole pane scrolls (summary + applicants); a focused Decline scrolls its row into view.
            for (var i = 0; i < Math.Max(1, maxApplicants); i++)
            {
                ApplicantRowView row = new(onDecline);
                row.Decline.RegisterCallback<FocusEvent>(_ => view._content.ScrollTo(row.Root));
                view._applicantList.Add(row.Root);
                view._applicants.Add(row);
                view._declineButtons.Add(row.Decline);
            }
            return view;
        }

        /// <param name="quest"></param>
        /// <param name="applicants"></param>
        /// <param name="split">The gold-split line for the current potion choice.</param>
        /// <param name="successChance">The chance for the current potion choice.</param>
        /// <param name="nowMinutes"></param>
        /// <param name="potion"></param>
        public void Show(Quest quest, IReadOnlyList<Adventurer> applicants, string split, float successChance, long nowMinutes,
                         PotionPreview potion)
        {
            var request = quest.Request;

            _title.Text = request.DisplayName;
            _meta.Text = QuestFormatter.Meta(request);
            _terms.Text = QuestFormatter.Terms(quest);
            _split.Text = split;
            _timeChance.Text = ApplicationFormatter.TimeAndChance(quest, successChance, applicants.Count > 0, nowMinutes);

            var hint = ApplicationFormatter.ApproveHint(quest, successChance, GameConfig.Instance.Quests);
            _hint.Text = hint;
            _hint.style.display = hint.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;

            for (var i = 0; i < _applicants.Count; i++)
            {
                if (i < applicants.Count)
                    _applicants[i].Show(applicants[i]);
                else
                    _applicants[i].Hide();
            }

            ShowPotion(potion, quest.State == QuestState.Ready);
            
            // NOTE: "None" keeps the icon's space (blank) so the button doesn't shift while cycling.
            if (potion.Potion.IsNone)
                _potionIcon.Blank();
            else
                _potionIcon.Set(GameConfig.Instance.Alchemy.PotionIcon(potion.Potion.Category), potion.Potion.Category.ToString());

            _content.style.display = DisplayStyle.Flex;
            _empty.style.display = DisplayStyle.None;
            DeclineAll.SetEnabled(applicants.Count > 0);
            Approve.SetEnabled(quest.State == QuestState.Ready && potion.CanAfford);
        }

        public void ShowEmpty(string message)
        {
            _empty.Text = message;
            _content.style.display = DisplayStyle.None;
            _empty.style.display = DisplayStyle.Flex;
            _hint.style.display = DisplayStyle.None;
            ShowPotion(PotionPreview.Hidden, false);

            foreach (var row in _applicants)
                row.Hide();

            DeclineAll.SetEnabled(false);
            Approve.SetEnabled(false);
        }

        // NOTE: The warning (refusal / can't afford) replaces the effect line, in red.
        private void ShowPotion(PotionPreview potion, bool isReady)
        {
            _potionRow.style.display = potion.Visible ? DisplayStyle.Flex : DisplayStyle.None;
            Potion.SetEnabled(potion.Visible && isReady);
            if (!potion.Visible)
                return;

            _potionLabel.Text = potion.Label;
            var warn = potion.Warning.Length > 0;
            _potionEffect.Text = warn ? potion.Warning : potion.Effect;
            _potionEffect.EnableInClassList(WarningClass, warn);
            _potionEffect.style.display = _potionEffect.Text.Length > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
    }
}