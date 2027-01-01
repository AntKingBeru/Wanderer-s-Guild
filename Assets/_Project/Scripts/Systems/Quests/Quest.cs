// A posted quest: its request, terms, state (waiting → ready → in progress, back to waiting after a failure), applicants by id,
// re-apply blocks, timing, the outcome rolled at departure, potions.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    public sealed class Quest
    {
        private readonly List<int> _memberIds;

        // NOTE: Adventurer id → until when they can't apply to this quest (declined, or for a party that failed it).
        private readonly Dictionary<int, long> _blockedUntil = new();

        public Quest(int id, RequestData request, long postedAtMinutes, long expiresAtMinutes, QuestTerms terms,
                     QuestState state = QuestState.Waiting, IEnumerable<int> memberIds = null,
                     long departedAtMinutes = 0, long returnsAtMinutes = 0,
                     int[] blockedIds = null, long[] blockedUntilMinutes = null,
                     int potionTier = 0, int potionShareCut = 0, float potionChanceBonus = 0f, bool willSucceed = false)
        {
            Id = id;
            Request = request;
            PostedAtMinutes = postedAtMinutes;
            ExpiresAtMinutes = expiresAtMinutes;
            Terms = terms;
            State = state;
            _memberIds = memberIds != null ? new List<int>(memberIds) : new List<int>();
            DepartedAtMinutes = departedAtMinutes;
            ReturnsAtMinutes = returnsAtMinutes;
            PotionTier = System.Math.Max(0, potionTier);
            PotionShareCut = System.Math.Max(0, potionShareCut);
            PotionChanceBonus = System.Math.Max(0f, potionChanceBonus);
            WillSucceed = willSucceed;

            // NOTE: Block arrays are paired by index; a length mismatch (edited save) keeps only the matched pairs.
            if (blockedIds != null && blockedUntilMinutes != null)
            {
                for (var i = 0; i < blockedIds.Length && i < blockedUntilMinutes.Length; i++)
                    _blockedUntil[blockedIds[i]] = blockedUntilMinutes[i];
            }
        }

        // Unique per guild (saved).
        public int Id { get; }
        public RequestData Request { get; }
        public long PostedAtMinutes { get; }

        // The request's deadline (counted from when it arrived). Not departed by then → it expires; a party away past it is
        // waited for.
        public long ExpiresAtMinutes { get; }
        public QuestTerms Terms { get; }
        public QuestState State { get; private set; }
        public long DepartedAtMinutes { get; private set; }
        public long ReturnsAtMinutes { get; private set; }

        // The outcome rolled when the party left (QuestTiming) — applied when they return. Meaningless before departure.
        public bool WillSucceed { get; private set; }

        // Potions taken at departure (0 = none). The cut and bonus are copied then, so later tier edits don't
        // change a quest that's already out.
        public int PotionTier { get; private set; }
        public int PotionShareCut { get; private set; }
        public float PotionChanceBonus { get; private set; }

        // Applicant / member ids — resolved through AdventurerManager when needed (never held as objects).
        public IReadOnlyList<int> MemberIds => _memberIds;
        public bool IsFull => _memberIds.Count >= Terms.PartySize;

        // True until the party leaves (waiting or ready) — declines, cancels and expiry apply.
        public bool IsBeforeDeparture => State != QuestState.InProgress;

        // The share the party actually gets: the posted share minus any potion cut (never below 0).
        public int EffectiveSharePercent => System.Math.Max(0, Terms.RewardSharePercent - PotionShareCut);

        // The party's total share of the request's gold.
        public int PartyGold => (int)((long)Request.Reward.Gold * EffectiveSharePercent / 100);

        // What each member of a full party receives (the rounding remainder goes to the guild).
        public int GoldPerMember => PartyGold / System.Math.Max(1, Terms.PartySize);

        public bool IsPastDeadline(long nowMinutes) => nowMinutes >= ExpiresAtMinutes;

        // Open (waiting, not full), not already a member, and not blocked from this quest.
        public bool CanApply(int adventurerId, long nowMinutes) =>
            State == QuestState.Waiting && !IsFull && !_memberIds.Contains(adventurerId) &&
            !(_blockedUntil.TryGetValue(adventurerId, out var until) && nowMinutes < until);

        // False when not open, full, or already a member (blocks are checked by CanApply).
        public bool TryAddMember(int adventurerId)
        {
            if (State != QuestState.Waiting || IsFull || _memberIds.Contains(adventurerId))
                return false;

            _memberIds.Add(adventurerId);
            return true;
        }

        // A full waiting quest becomes ready (waits for approval). True if it changed.
        public bool MarkReadyIfFull()
        {
            if (State != QuestState.Waiting || !IsFull)
                return false;

            State = QuestState.Ready;
            return true;
        }

        // Declines an applicant: removed, can't re-apply here until the time given; a ready quest reopens.
        public bool Decline(int adventurerId, long blockedUntilMinutes)
        {
            if (!IsBeforeDeparture || !_memberIds.Remove(adventurerId))
                return false;

            _blockedUntil[adventurerId] = blockedUntilMinutes;
            if (State == QuestState.Ready)
                State = QuestState.Waiting;
            return true;
        }

        // After a failed attempt: back to waiting with no members, each former member blocked from it until the time given;
        // potions and trip times cleared for the next party. Only from in progress — true if it changed.
        public bool Reopen(long blockedUntilMinutes)
        {
            if (State != QuestState.InProgress)
                return false;

            foreach (var id in _memberIds)
                _blockedUntil[id] = blockedUntilMinutes;

            _memberIds.Clear();
            State = QuestState.Waiting;
            DepartedAtMinutes = 0;
            ReturnsAtMinutes = 0;
            WillSucceed = false;
            PotionTier = 0;
            PotionShareCut = 0;
            PotionChanceBonus = 0f;
            return true;
        }

        // Drops member ids that no longer exist (load repair); a ready quest that's no longer full reopens.
        public void PruneMembers(System.Predicate<int> exists)
        {
            _memberIds.RemoveAll(id => !exists(id));
            if (State == QuestState.Ready && !IsFull)
                State = QuestState.Waiting;
        }

        // Takes potions along (only before departure — QuestManager calls it right before Depart).
        public void SetPotions(int tier, int shareCut, float chanceBonus)
        {
            if (!IsBeforeDeparture)
                return;

            PotionTier = System.Math.Max(0, tier);
            PotionShareCut = System.Math.Max(0, shareCut);
            PotionChanceBonus = System.Math.Max(0f, chanceBonus);
        }

        // The party leaves with its outcome already rolled; they're back at returnsAtMinutes.
        public void Depart(long nowMinutes, long returnsAtMinutes, bool willSucceed)
        {
            State = QuestState.InProgress;
            DepartedAtMinutes = nowMinutes;
            ReturnsAtMinutes = returnsAtMinutes;
            WillSucceed = willSucceed;
        }

        // NOTE: Blocks that have run out are dropped when saving.
        public SavedQuest ToSaved(long nowMinutes)
        {
            List<int> ids = new();
            List<long> until = new();
            foreach (var pair in _blockedUntil.Where(pair => pair.Value > nowMinutes))
            {
                ids.Add(pair.Key);
                until.Add(pair.Value);
            }

            return new SavedQuest(Id, Request.Id, PostedAtMinutes, ExpiresAtMinutes, Terms, State, _memberIds.ToArray(),
                                  DepartedAtMinutes, ReturnsAtMinutes, ids.ToArray(), until.ToArray(),
                                  PotionTier, PotionShareCut, PotionChanceBonus, WillSucceed);
        }
    }
}