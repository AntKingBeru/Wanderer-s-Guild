// Queues a toast for each result — quests, promotion exams, new requests and arrivals, applicants giving up, and more.
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Uses its own SaveToastView (a generic toast) on its own document, so results never cut off a save toast.
    public class ResultToastPresenter : MonoBehaviour
    {
        [SerializeField] private SaveToastView view;

        private readonly Queue<(string message, bool isError)> _queue = new();
        private Tween _wait;
        private bool _isShowing;

        private void OnEnable()
        {
            GameEventsRelay.OnQuestPartyReady.AddListener(OnPartyReady);
            GameEventsRelay.OnQuestEnded.AddListener(OnQuestEnded);
            GameEventsRelay.OnQuestAttemptFailed.AddListener(OnQuestAttemptFailed);
            GameEventsRelay.OnPromotionExamEnded.AddListener(OnExamEnded);
            GameEventsRelay.OnRequestsArrived.AddListener(OnRequestsArrived);
            GameEventsRelay.OnAdventurersArrived.AddListener(OnAdventurersArrived);
            GameEventsRelay.OnApplicantLeft.AddListener(OnApplicantLeft);
            GameEventsRelay.OnAdventurerInjured.AddListener(OnInjured);
            GameEventsRelay.OnAdventurerRecovered.AddListener(OnRecovered);
            GameEventsRelay.OnAdventurerDied.AddListener(OnDied);
            GameEventsRelay.OnPartyFormed.AddListener(OnPartyFormed);
            GameEventsRelay.OnPartyDisbanded.AddListener(OnPartyDisbanded);
            GameEventsRelay.OnAdventurerReturned.AddListener(OnReturned);
            GameEventsRelay.OnClassAdvanced.AddListener(OnClassAdvanced);
            GameEventsRelay.OnClassTrialFailed.AddListener(OnClassTrialFailed);
            GameEventsRelay.OnClassUnlocked.AddListener(OnClassUnlocked);
            GameEventsRelay.OnAdventurerDismissed.AddListener(OnAdventurerDismissed);
            GameEventsRelay.OnAdventurerLeavingSoon.AddListener(OnAdventurerLeavingSoon);
            GameEventsRelay.OnAdventurerQuit.AddListener(OnAdventurerQuit);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnQuestPartyReady.RemoveListener(OnPartyReady);
            GameEventsRelay.OnQuestEnded.RemoveListener(OnQuestEnded);
            GameEventsRelay.OnQuestAttemptFailed.RemoveListener(OnQuestAttemptFailed);
            GameEventsRelay.OnPromotionExamEnded.RemoveListener(OnExamEnded);
            GameEventsRelay.OnRequestsArrived.RemoveListener(OnRequestsArrived);
            GameEventsRelay.OnAdventurersArrived.RemoveListener(OnAdventurersArrived);
            GameEventsRelay.OnApplicantLeft.RemoveListener(OnApplicantLeft);
            GameEventsRelay.OnAdventurerInjured.RemoveListener(OnInjured);
            GameEventsRelay.OnAdventurerRecovered.RemoveListener(OnRecovered);
            GameEventsRelay.OnAdventurerDied.RemoveListener(OnDied);
            GameEventsRelay.OnPartyFormed.RemoveListener(OnPartyFormed);
            GameEventsRelay.OnPartyDisbanded.RemoveListener(OnPartyDisbanded);
            GameEventsRelay.OnAdventurerReturned.RemoveListener(OnReturned);
            GameEventsRelay.OnClassAdvanced.RemoveListener(OnClassAdvanced);
            GameEventsRelay.OnClassTrialFailed.RemoveListener(OnClassTrialFailed);
            GameEventsRelay.OnClassUnlocked.RemoveListener(OnClassUnlocked);
            GameEventsRelay.OnAdventurerDismissed.RemoveListener(OnAdventurerDismissed);
            GameEventsRelay.OnAdventurerLeavingSoon.RemoveListener(OnAdventurerLeavingSoon);
            GameEventsRelay.OnAdventurerQuit.RemoveListener(OnAdventurerQuit);
            if (_wait.IsActive())
                _wait.Kill();
            _queue.Clear();
            _isShowing = false;
        }

        private void OnPartyReady(Quest quest) => Enqueue($"{quest.Request.DisplayName}: party ready", false);

        // NOTE: Cancelling is the player's own action — no toast.
        private void OnQuestEnded(Quest quest, QuestEndReason reason)
        {
            var title = quest.Request.DisplayName;
            switch (reason)
            {
                case QuestEndReason.Succeeded:
                    var guildGold = QuestFormatter.GuildShare(quest, quest.MemberIds.Count);
                    Enqueue($"Quest succeeded: {title}  +{guildGold:N0}g", false);
                    break;
                case QuestEndReason.Failed:
                    Enqueue($"Quest failed: {title}", true);
                    break;
                case QuestEndReason.Expired:
                    Enqueue($"Quest expired: {title}", true);
                    break;
            }
        }
        
        private void OnQuestAttemptFailed(Quest quest, int[] _) => Enqueue($"Quest failed: {quest.Request.DisplayName}", true);

        private void OnExamEnded(Adventurer adventurer, GuildRank target, bool passed) =>
            Enqueue(passed ? $"{adventurer.Name} passed the Rank {target} exam"
                           : $"{adventurer.Name} failed the Rank {target} exam", !passed);

        private void OnRequestsArrived(int count) =>
            Enqueue(count == 1 ? "1 new request at the reception desk" : $"{count} new requests at the reception desk", false);

        // NOTE: Every arrival is an applicant (they join only when accepted).
        private void OnAdventurersArrived(int count) =>
            Enqueue(count == 1 ? "1 new applicant" : $"{count} new applicants", false);

        // NOTE: Accepting / declining are the player's own actions — no toast.
        private void OnApplicantLeft(Applicant applicant, ApplicantEndReason reason)
        {
            if (reason == ApplicantEndReason.Expired)
                Enqueue($"{applicant.Adventurer.Name} stopped waiting", true);
        }
        
        private void OnInjured(Adventurer adventurer, InjurySeverity severity, int days) =>
            Enqueue($"{adventurer.Name} was {severity.ToString().ToLowerInvariant()}ly injured ({days}d)", true);

        private void OnRecovered(Adventurer adventurer) => Enqueue($"{adventurer.Name} has recovered", false);

        private void OnDied(Adventurer adventurer, Quest quest) =>
            Enqueue($"{adventurer.Name} died on {quest.Request.DisplayName}", true);
        
        // NOTE: "Bran, Ada and Kel formed The Iron Wolves".
        private void OnPartyFormed(GuildParty party)
        {
            var names = (from id in party.MemberIds
                select AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(id) : null
                into member where member != null select member.Name).ToList();

            var who = names.Count <= 1 ? string.Join("", names)
                : string.Join(", ", names.GetRange(0, names.Count - 1)) + " and " + names[^1];
            Enqueue($"{who} formed {party.Name}", false);
        }

        // NOTE: Disbanding by the player is their own action — no toast.
        private void OnPartyDisbanded(GuildParty party, PartyEndReason reason)
        {
            switch (reason)
            {
                case PartyEndReason.Death:
                    Enqueue($"{party.Name} broke up (a member died)", true);
                    break;
                case PartyEndReason.Failures:
                    Enqueue($"{party.Name} broke up (two failures)", true);
                    break;
                case PartyEndReason.Dismissed:
                    Enqueue($"{party.Name} broke up (a member was dismissed)", true);
                    break;
                case PartyEndReason.Left:
                    Enqueue($"{party.Name} broke up (a member left)", true);
                    break;
            }
        }
        
        private void OnReturned(Adventurer adventurer) => Enqueue($"{adventurer.Name} is back", false);
        
        private void OnClassAdvanced(Adventurer adventurer, ClassData from, ClassData to) =>
            Enqueue($"{adventurer.Name} is now a {to.DisplayName}!", false);

        private void OnClassTrialFailed(Adventurer adventurer, ClassData target) =>
            Enqueue($"{adventurer.Name} failed the {target.DisplayName} trial", true);
        
        private void OnClassUnlocked(ClassData classData) =>
            Enqueue($"{classData.DisplayName} adventurers may now join your guild", false);
        
        private void OnAdventurerDismissed(Adventurer adventurer, int reputationLoss) =>
            Enqueue(reputationLoss > 0 ? $"{adventurer.Name} was dismissed (-{reputationLoss} reputation)"
                : $"{adventurer.Name} was dismissed", true);
        
        private void OnAdventurerLeavingSoon(Adventurer adventurer) =>
            Enqueue($"{AdventurerFormatter.GivenName(adventurer.Name)} is miserable and may leave tomorrow", true);

        private void OnAdventurerQuit(Adventurer adventurer, int reputationLoss) =>
            Enqueue(reputationLoss > 0 ? $"{adventurer.Name} quit the guild, unhappy (-{reputationLoss} reputation)"
                : $"{adventurer.Name} quit the guild, unhappy", true);

        private void Enqueue(string message, bool isError)
        {
            if (!view)
                return;

            _queue.Enqueue((message, isError));
            if (!_isShowing)
                ShowNext();
        }

        // NOTE: The next toast waits for fade in + hold + fade out, so toasts never overlap or cut each other off.
        private void ShowNext()
        {
            if (_queue.Count == 0)
            {
                _isShowing = false;
                return;
            }

            _isShowing = true;
            var (message, isError) = _queue.Dequeue();

            var hold = GameConfig.Instance.QuestPanel.ResultToastHold;
            var fade = GameConfig.Instance.SaveGame.ToastFadeDuration;
            view.Show(message, isError, hold);

            _wait = DOVirtual.DelayedCall(fade * 2f + hold, ShowNext).SetUpdate(true).SetLink(gameObject);
        }
    }
}