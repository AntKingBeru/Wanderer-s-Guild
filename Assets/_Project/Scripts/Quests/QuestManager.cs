// Game-scene owner of posted quests: board slots, posting, sign-ups, approval (with potions)/declines, departure (outcome and
// trip rolled), expiry, cancel, resolution (a failure reopens the quest until its deadline), save.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Quests are restored in Start (after every manager's Awake),
    // because their members are adventurer ids that AdventurerManager must have loaded first.
    public class QuestManager : Singleton<QuestManager>, ISaveContributor
    {
        private readonly List<Quest> _quests = new();
        private Dictionary<string, RequestData> _requests = new();
        private IReadOnlyList<SavedQuest> _pendingRestore;
        private QuestSettings _settings;
        private QuestBoardLayout _board; // NOTE: The one slot layout — the Quest Board screen and the world board share it.
        private int _nextId = 1;

        public IReadOnlyList<Quest> Quests => _quests;

        // Board slots open at the guild's current rank (3 + rank by default). Every posted quest uses one
        // until it ends — waiting, ready or away.
        public int OpenSlots => _settings.OpenSlots(CurrentGuildRank);
        
        // The quest in each board slot (null = free), shared by the Quest Board screen and the board's papers in the world.
        // NOTE: Recomputed on read (cheap): kept quests stay in their slot, new ones take the lowest free open slot.
        public IReadOnlyList<Quest> BoardSlots
        {
            get
            {
                _board.Update(_quests, OpenSlots);
                return _board.Slots;
            }
        }

        // The board slot a quest is pinned in (−1 = not on the board).
        public int BoardSlotOf(int questId)
        {
            _board.Update(_quests, OpenSlots);
            return _board.SlotOf(questId);
        }

        public bool HasFreeSlot => _quests.Count < OpenSlots;

        private static long Now => RequestManager.NowMinutes;

        private static GuildRank CurrentGuildRank =>
            GuildManager.HasInstance ? GuildManager.Instance.Rank.Rank : GameConfig.Instance.NewGuild.StartingRank;

        protected override void OnSingletonAwake()
        {
            _settings = GameConfig.Instance.Quests;
            _board = new QuestBoardLayout(_settings.BoardSlots);

            var database = GameConfig.Instance.Requests.Database;
            if (database != null)
                _requests = database.BuildLookup();

            var data = SaveGameService.HasInstance ? SaveGameService.Instance.LoadedData : null;
            if (data != null)
            {
                _nextId = Mathf.Max(1, data.NextQuestId);
                _pendingRestore = data.Quests;
            }
        }

        private void OnEnable()
        {
            GameEventsRelay.OnHourStarted.AddListener(OnHourStarted);
            GameEventsRelay.OnTimeTick.AddListener(OnTimeTick);
        }

        private void OnDisable()
        {
            GameEventsRelay.OnHourStarted.RemoveListener(OnHourStarted);
            GameEventsRelay.OnTimeTick.RemoveListener(OnTimeTick);
        }

        private void Start()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Register(this);

            Restore();
            GameEventsRelay.OnQuestBoardChanged.Invoke(); // NOTE: Loaded quests appear on the world board.
            ReconcileStatuses();
        }

        protected override void OnDestroy()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Unregister(this);

            base.OnDestroy();
        }

        public QuestTerms DefaultTerms(RequestData request) => QuestCalculator.DefaultTerms(request, _settings);

        // Turns a board request into a posted quest with the given terms (clamped).
        // False if the quest board has no free slot or the request is gone (the request stays on its board then).
        public bool TryPost(int requestInstanceId, QuestTerms terms, out Quest quest)
        {
            quest = null;
            if (!HasFreeSlot)
                return false;
            if (!RequestManager.HasInstance || !RequestManager.Instance.TryTake(requestInstanceId, out var request))
                return false;

            var clamped = QuestCalculator.ClampTerms(terms, request.Data, _settings);
            quest = new Quest(_nextId++, request.Data, Now, request.ExpiresAtMinutes, clamped);
            _quests.Add(quest);

            GameEventsRelay.OnQuestPosted.Invoke(quest);
            GameEventsRelay.OnQuestBoardChanged.Invoke();
            return true;
        }

        // Sends a ready (full) party off — the duration starts now. With a potion (of the quest's category, in
        // stock): if a member would refuse the lower share, the party leaves without it (it stays in stock;
        // OnPotionsRefused); otherwise one unit is taken and applied. False (nothing happens) unless Ready and the potion
        // is valid and in stock.
        // NOTE: Refusal is checked before taking the potion; the potion is taken before it's applied and the party departs.
        public bool Approve(int questId, PotionKey potion)
        {
            var quest = Find(questId);
            if (quest is not { State: QuestState.Ready })
                return false;

            if (!potion.IsNone)
            {
                if (potion.Category != quest.Request.Category || !Alchemy.TryGetTier(potion.Tier, out var tier))
                    return false;
                if (!AlchemyManager.HasInstance || AlchemyManager.Instance.Stock.Count(potion) <= 0)
                    return false;

                var refuser = Alchemy.FindRefuser(quest, MembersOf(quest), tier, _settings);
                if (refuser != null)
                {
                    GameEventsRelay.OnPotionsRefused.Invoke(quest, refuser);
                }
                else
                {
                    if (!AlchemyManager.Instance.TryTake(potion))
                        return false;
                    quest.SetPotions(potion.Tier, tier.ShareCutPercent, tier.ChanceBonus);
                }
            }

            Depart(quest, Now);
            return true;
        }

        // Approve without a potion.
        public bool Approve(int questId) => Approve(questId, PotionKey.None);
        
                // Signs these adventurers up at once (scripted — the tutorial's starting party), skipping appeal and cooldowns; a full
        // quest becomes Ready. Anyone not idle, or already in, is skipped. Returns how many joined.
        public int ForceSignUp(int questId, IEnumerable<Adventurer> adventurers)
        {
            var quest = Find(questId);
            if (quest is not { State: QuestState.Waiting } || adventurers == null)
                return 0;

            var added = 0;
            foreach (var adventurer in new List<Adventurer>(adventurers)) // NOTE: Copied — status changes raise events.
            {
                if (adventurer is not { Status: AdventurerStatus.Idle } || !quest.TryAddMember(adventurer.Id))
                    continue;

                SetStatus(adventurer, AdventurerStatus.SignedUp);
                added++;
            }

            if (added > 0)
                GameEventsRelay.OnQuestUpdated.Invoke(quest);
            if (quest.MarkReadyIfFull())
            {
                GameEventsRelay.OnQuestUpdated.Invoke(quest);
                GameEventsRelay.OnQuestPartyReady.Invoke(quest);
            }
            return added;
        }

        // Resolves an in-progress quest now with a set outcome (scripted — the tutorial). It's marked safe first, so no
        // injuries or deaths are rolled. False unless the quest is in progress.
        public bool ResolveScripted(int questId, bool success)
        {
            var quest = Find(questId);
            if (quest is not { State: QuestState.InProgress })
                return false;

            ScriptedQuests.MarkSafe(quest.Id);
            ScriptedQuests.Release(quest.Id);
            Resolve(quest, success);
            return true;
        }

        // Declines one applicant: they go idle and can't re-apply to this quest for the cooldown; a ready quest
        // reopens. False after departure or if they aren't an applicant.
        public bool Decline(int questId, int adventurerId)
        {
            var quest = Find(questId);
            if (quest == null)
                return false;

            var blockedUntil = Now + GameConfig.Instance.Applications.ReapplyCooldownMinutes;
            if (!quest.Decline(adventurerId, blockedUntil))
                return false;

            var adventurer = AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(adventurerId) : null;
            if (adventurer is { Status: AdventurerStatus.SignedUp })
                SetStatus(adventurer, AdventurerStatus.Idle);

            GameEventsRelay.OnQuestUpdated.Invoke(quest);
            return true;
        }

        // Declines every applicant (copy of the ids first — declining edits the list). Returns how many.
        public int DeclineAll(int questId)
        {
            var quest = Find(questId);
            return quest is not { IsBeforeDeparture: true } ? 0 : new List<int>(quest.MemberIds).Count(id => Decline(questId, id));
        }

        // Withdraws a quest before departure (−1 reputation by default); its applicants go back to idle.
        public bool Cancel(int questId)
        {
            var quest = Find(questId);
            if (quest is not { IsBeforeDeparture: true })
                return false;

            ChangeReputation(GameConfig.Instance.Requests.DismissReputation, ReputationSource.RequestDismissed);
            End(quest, QuestEndReason.Cancelled);
            return true;
        }
        
        // Minutes a recalled party would need to get back now: ⌈remaining × ReturnFraction⌉ (0 if overdue).
        public long RecallReturnMinutes(Quest quest)
        {
            var remaining = System.Math.Max(0L, quest.ReturnsAtMinutes - Now);
            return (long)System.Math.Ceiling(remaining * GameConfig.Instance.QuestRecall.ReturnFraction);
        }

        // Recalls a party mid-quest: the quest leaves the board now (no rewards, no injuries, no party record);
        // members become Returning and get back after half the remaining time; the only penalty is the recall reputation.
        // False (nothing happens) unless the quest is in progress.
        // NOTE: Members switch to Returning BEFORE End, which only releases Signed up / On quest — so they stay away.
        public bool Recall(int questId)
        {
            var quest = Find(questId);
            if (quest is not { State: QuestState.InProgress })
                return false;

            var backAt = Now + RecallReturnMinutes(quest);
            foreach (var member in MembersOf(quest).Where(member => member.Status == AdventurerStatus.OnQuest))
            {
                member.StartReturn(backAt);
                GameEventsRelay.OnAdventurerChanged.Invoke(member);
            }

            ChangeReputation(GameConfig.Instance.QuestRecall.Reputation, ReputationSource.QuestRecalled);
            End(quest, QuestEndReason.Recalled);
            return true;
        }

        public Quest Find(int questId)
        {
            return _quests.FirstOrDefault(quest => quest.Id == questId);
        }

        // Members that still exist in the roster — a NEW list each call.
        // NOTE: Never a shared/reused list: callers loop over it while raising events (SetStatus → OnAdventurerChanged), and
        // listeners (the Applications screen) call this again mid-loop. A shared list would be cleared under the loop.
        public List<Adventurer> MembersOf(Quest quest)
        {
            List<Adventurer> members = new(quest.MemberIds.Count);
            if (!AdventurerManager.HasInstance)
                return members;

            members.AddRange(quest.MemberIds.Select(id => AdventurerManager.Instance.Find(id)).Where(adventurer => adventurer != null));
            return members;
        }

        // The success chance with the current (or would-be) members and any potions taken.
        public float SuccessChance(Quest quest) => SuccessChanceWith(quest, quest.PotionChanceBonus);

        // The chance with a given potion bonus (the Applications preview). NOTE: The party's affinity bonus joins the potions as a
        // flat bonus.
        public float SuccessChanceWith(Quest quest, float potionBonus)
        {
            var members = MembersOf(quest);
            var bonus = potionBonus + QuestAffinity.ChanceBonus(members, quest.Request.Category, _settings);
            var power = QuestCalculator.PartyPower(members, QuestCalculator.ProfileFor(quest.Request, _settings), _settings);
            return QuestCalculator.SuccessChance(power, QuestCalculator.Difficulty(quest.Request, GameConfig.Instance), _settings, bonus);
        }

        // Debug and testing: run the sign-up pass now / resolve every quest in progress now.
        public void RunSignUpsNow() => RunSignUps(Now);

        public void ResolveAllNow()
        {
            foreach (var quest in new List<Quest>(_quests).Where(quest => quest.State == QuestState.InProgress))
            {
                Resolve(quest);
            }
        }

        public void WriteTo(GameSaveData data)
        {
            var saved = _quests.Select(quest => quest.ToSaved(Now)).ToList();

            data.SetQuests(saved);
            data.NextQuestId = _nextId;
        }

        // NOTE: Sign-ups run on the hour (before the tick's expiry check).
        private void OnHourStarted(GameDateTime now) => RunSignUps(now.TotalMinutes);

        // NOTE: Due quests are collected first, then handled — never modifies the list while iterating it.
        // Anything not yet departed (waiting or ready) expires at the request's expiry. Held quests (scripted) are skipped.
        private void OnTimeTick(GameDateTime now)
        {
            ReturningAdventurers.ReleaseDue(now.TotalMinutes);

            List<Quest> due = null;
            foreach (var quest in from quest in _quests
                     where !ScriptedQuests.IsHeld(quest.Id)
                     let expired = quest.IsBeforeDeparture && now.TotalMinutes >= quest.ExpiresAtMinutes
                     let returned = quest.State == QuestState.InProgress && now.TotalMinutes >= quest.ReturnsAtMinutes
                     where expired || returned select quest)
            {
                (due ??= new List<Quest>()).Add(quest);
            }

            if (due == null)
                return;

            foreach (var quest in due)
            {
                if (quest.State == QuestState.InProgress)
                {
                    Resolve(quest);
                }
                else
                {
                    ChangeReputation(GameConfig.Instance.Requests.ExpiryReputation, ReputationSource.RequestExpired);
                    End(quest, QuestEndReason.Expired);
                }
            }
        }

        // NOTE: A quest that fills becomes Ready and waits for the player's approval (Applications); it doesn't depart.
        private void RunSignUps(long nowMinutes)
        {
            if (!AdventurerManager.HasInstance || _quests.Count == 0)
                return;

            var parties = PartyManager.HasInstance ? PartyManager.Instance.Parties : System.Array.Empty<GuildParty>();
            System.Func<Adventurer, float> required = SatisfactionManager.HasInstance ? SatisfactionManager.Instance.RequiredAppeal : null;
            var filled = QuestSignUps.Run(AdventurerManager.Instance.Adventurers, _quests, parties,
                AdventurerManager.Instance.Find, _settings, nowMinutes, OnSignedUp, required);
            foreach (var quest in filled.Where(quest => quest.MarkReadyIfFull()))
            {
                GameEventsRelay.OnQuestUpdated.Invoke(quest);
                GameEventsRelay.OnQuestPartyReady.Invoke(quest);
            }
        }

        private void OnSignedUp(Quest quest, Adventurer adventurer)
        {
            GameEventsRelay.OnAdventurerChanged.Invoke(adventurer);
            GameEventsRelay.OnQuestUpdated.Invoke(quest);
        }

        // NOTE: The outcome is rolled as the party leaves, with the chance at that moment (potions included) — the trip's length
        // depends on it: the likelier the result, the sooner they're back (QuestTiming). Waiting for approval never shortens it.
        private void Depart(Quest quest, long nowMinutes)
        {
            var (success, minutes) = QuestTiming.Roll(quest.Request, SuccessChance(quest), _settings);
            quest.Depart(nowMinutes, nowMinutes + minutes, success);

            foreach (var member in MembersOf(quest))
                SetStatus(member, AdventurerStatus.OnQuest);

            GameEventsRelay.OnQuestUpdated.Invoke(quest);
        }

        // NOTE: The outcome was rolled at departure; a scripted outcome replaces it. OnQuestOutcome fires after the payout and
        // before the members are released, so injuries/deaths (InjuryManager) apply and stick. A quest whose members are all gone
        // (dropped on load) counts as a failed attempt without the reputation penalty.
        private void Resolve(Quest quest, bool? forcedSuccess = null)
        {
            var members = MembersOf(quest);
            if (members.Count == 0)
            {
                FailAttempt(quest);
                return;
            }

            var profile = QuestCalculator.ProfileFor(quest.Request, _settings);
            var power = QuestCalculator.PartyPower(members, profile, _settings);
            var difficulty = QuestCalculator.Difficulty(quest.Request, GameConfig.Instance);
            var success = forcedSuccess ?? quest.WillSucceed;

            if (success)
                PaySuccess(quest, members);
            else
                ChangeReputation(_settings.FailureReputation, ReputationSource.QuestFailed);

            var ratio = difficulty > 0f ? power / difficulty : 1f;
            GameEventsRelay.OnQuestOutcome.Invoke(quest, members, success, ratio);

            if (success)
                End(quest, QuestEndReason.Succeeded);
            else
                FailAttempt(quest);
        }

        // NOTE: Past its deadline (it ran out while the party was away) the quest ends as failed. Otherwise, it goes back on the
        // board: members still On quest go idle (the injured stay injured), each is blocked from it for the re-apply cooldown,
        // and anyone else may sign up. The ids are copied first — Reopen clears the list. A scripted quest's "safe" mark goes
        // too, so later parties can be hurt.
        private void FailAttempt(Quest quest)
        {
            var now = Now;
            if (quest.IsPastDeadline(now))
            {
                End(quest, QuestEndReason.Failed);
                return;
            }

            var formerIds = quest.MemberIds.ToArray();
            foreach (var member in MembersOf(quest).Where(member => member.Status == AdventurerStatus.OnQuest))
                SetStatus(member, AdventurerStatus.Idle);

            quest.Reopen(now + GameConfig.Instance.Applications.ReapplyCooldownMinutes);
            ScriptedQuests.Forget(quest.Id);

            GameEventsRelay.OnQuestAttemptFailed.Invoke(quest, formerIds);
            GameEventsRelay.OnQuestUpdated.Invoke(quest);
            GameEventsRelay.OnQuestBoardChanged.Invoke();
        }

        // NOTE: The party share (after any potion cut) is split evenly; the guild keeps the rest of the request's gold plus
        // the rounding remainder. Rank progress is granted by PromotionManager when it hears OnQuestEnded (Succeeded).
        private void PaySuccess(Quest quest, List<Adventurer> members)
        {
            var questRank = quest.Request.RecommendedRank;
            var partyGold = quest.PartyGold;
            var perMember = partyGold / members.Count;
            var guildGold = quest.Request.Reward.Gold - (long)perMember * members.Count;

            foreach (var member in members)
            {
                member.AddWealth(perMember);
                if (AdventurerManager.HasInstance)
                    AdventurerManager.Instance.GrantExperience(member.Id, _settings.Experience(questRank));
            }

            if (GuildManager.HasInstance)
            {
                GuildManager.Instance.Wallet.Add(guildGold, GoldReason.QuestReward);
                GuildManager.Instance.Rank.AddPoints(_settings.RankPoints(questRank));
            }

            ChangeReputation(_settings.SuccessReputation, ReputationSource.QuestSucceeded);
        }

        // NOTE: Every way out of the list goes through here. Only quest-owned statuses (Signed up / On quest) are released
        // back to idle — an injury applied during the outcome stays. A scripted quest is forgotten after its listeners ran.
        private void End(Quest quest, QuestEndReason reason)
        {
            foreach (var member in MembersOf(quest).Where(member => member.Status is AdventurerStatus.SignedUp or AdventurerStatus.OnQuest))
            {
                SetStatus(member, AdventurerStatus.Idle);
            }

            _quests.Remove(quest);
            GameEventsRelay.OnQuestEnded.Invoke(quest, reason);
            GameEventsRelay.OnQuestBoardChanged.Invoke();
            ScriptedQuests.Forget(quest.Id);
        }

        private static void SetStatus(Adventurer adventurer, AdventurerStatus status)
        {
            if (adventurer.SetStatus(status))
                GameEventsRelay.OnAdventurerChanged.Invoke(adventurer);
        }

        private static void ChangeReputation(int delta, ReputationSource source)
        {
            if (delta != 0 && GuildManager.HasInstance)
                GuildManager.Instance.Reputation.Change(delta, source);
        }

        // NOTE: Quests whose request no longer exists are dropped with a warning. Member ids no longer in the roster are
        // pruned (a ready quest that's no longer full reopens). Potions come back as saved (0 in older saves).
        private void Restore()
        {
            if (_pendingRestore == null)
                return;

            foreach (var saved in _pendingRestore)
            {
                if (string.IsNullOrEmpty(saved.RequestId) || !_requests.TryGetValue(saved.RequestId, out var request))
                {
                    Debug.LogWarning($"[QuestManager] Saved quest #{saved.Id} uses request '{saved.RequestId}', which isn't in the database any more; dropped.", this);
                    continue;
                }

                Quest quest = new(saved.Id, request, saved.PostedAtMinutes, saved.ExpiresAtMinutes, saved.Terms, saved.State,
                    saved.MemberIds, saved.DepartedAtMinutes, saved.ReturnsAtMinutes,
                    saved.BlockedIds, saved.BlockedUntilMinutes,
                    saved.PotionTier, saved.PotionShareCut, saved.PotionChanceBonus, saved.WillSucceed);
                if (AdventurerManager.HasInstance)
                    quest.PruneMembers(id => AdventurerManager.Instance.Find(id) != null);

                _quests.Add(quest);
                _nextId = Mathf.Max(_nextId, saved.Id + 1);
            }

            _pendingRestore = null;
        }

        // NOTE: Only the statuses quests own are reconciled: applicants of waiting/ready quests are SignedUp, members of
        // departed quests OnQuest, and anyone else marked SignedUp/OnQuest goes back to idle. InExam is left alone.
        private void ReconcileStatuses()
        {
            if (!AdventurerManager.HasInstance)
                return;

            Dictionary<int, AdventurerStatus> expected = new();
            foreach (var quest in _quests)
            {
                var status = quest.State == QuestState.InProgress ? AdventurerStatus.OnQuest : AdventurerStatus.SignedUp;
                foreach (var id in quest.MemberIds)
                    expected[id] = status;
            }

            foreach (var adventurer in AdventurerManager.Instance.Adventurers)
            {
                if (expected.TryGetValue(adventurer.Id, out var status))
                    adventurer.SetStatus(status);
                else if (adventurer.Status is AdventurerStatus.SignedUp or AdventurerStatus.OnQuest)
                    adventurer.SetStatus(AdventurerStatus.Idle);
            }
        }
    }
}