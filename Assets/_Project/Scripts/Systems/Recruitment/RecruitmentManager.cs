// Game-scene owner of the applicant list: open once the guild door stands; waiting slots, accept (needs a free bed), decline,
// expiry, dismissal, save.
using System.Linq;
using System.Collections.Generic;

namespace WanderersGuild
{
    // NOTE: Scene-scoped — untick "Persist Across Scenes". Applicants are rebuilt in Start (after AdventurerManager's Awake
    // has built its class/species lookups). Every adventurer arrives as an applicant (AdventurerManager rolls the arrivals).
    public class RecruitmentManager : Singleton<RecruitmentManager>, ISaveContributor
    {
        private readonly List<Applicant> _applicants = new();
        private RecruitmentSettings _settings;
        private IReadOnlyList<SavedApplicant> _pendingRestore;

        public IReadOnlyList<Applicant> Applicants => _applicants;

        // Waiting slots (GameConfig › Recruitment; later from the Reception Desk's rank, with the effects).
        public int MaxWaiting => _settings.MaxWaiting;

        // True while the guild door stands — nobody comes before it. Applicants already waiting stay if it's taken down.
        public bool AcceptsApplicants => BuildManager.HasInstance && BuildManager.Instance.HasGuildDoor;

        public bool HasRoom => _applicants.Count < MaxWaiting;

        private static long Now => RequestManager.NowMinutes;

        protected override void OnSingletonAwake()
        {
            _settings = GameConfig.Instance.Recruitment;
            var data = SaveGameService.HasInstance ? SaveGameService.Instance.LoadedData : null;
            if (data != null)
                _pendingRestore = data.Applicants;
        }

        private void OnEnable() => GameEventsRelay.OnTimeTick.AddListener(OnTimeTick);

        private void OnDisable() => GameEventsRelay.OnTimeTick.RemoveListener(OnTimeTick);

        private void Start()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Register(this);

            Restore();
        }

        protected override void OnDestroy()
        {
            if (SaveGameService.HasInstance)
                SaveGameService.Instance.Unregister(this);
            base.OnDestroy();
        }

        public Applicant Find(int id)
        {
            return _applicants.FirstOrDefault(applicant => applicant.Id == id);
        }

        // Names in use by applicants (the roster's names are checked separately).
        public IEnumerable<string> Names
        {
            get { return _applicants.Select(applicant => applicant.Adventurer.Name); }
        }

        // A new arrival starts waiting. False when the waiting list is full.
        public bool AddApplicant(Adventurer adventurer)
        {
            if (adventurer == null || !HasRoom)
                return false;

            Applicant applicant = new(adventurer, Now + _settings.WaitMinutes);
            _applicants.Add(applicant);
            GameEventsRelay.OnApplicantArrived.Invoke(applicant);
            return true;
        }

        // Moves the applicant into the roster. False if they're gone or there's no free bed (they keep waiting).
        // NOTE: The roster's capacity is the bed count, so TryAddMember refuses without a free bed; BedManager then gives
        // them one on OnAdventurerJoined. The Recruits screen disables Accept in that case already.
        public bool Accept(int applicantId)
        {
            var applicant = Find(applicantId);
            if (applicant == null || !AdventurerManager.HasInstance)
                return false;
            if (!AdventurerManager.Instance.TryAddMember(applicant.Adventurer))
                return false;

            End(applicant, ApplicantEndReason.Accepted);
            return true;
        }

        public bool Decline(int applicantId)
        {
            var applicant = Find(applicantId);
            if (applicant == null)
                return false;

            End(applicant, ApplicantEndReason.Declined);
            return true;
        }

        // Whether this adventurer can be dismissed now, and what it would cost (the roster's Dismiss button and confirm).
        public DismissalCheck CheckDismissal(Adventurer adventurer) => DismissalRules.Check(adventurer, _settings);

        // Dismisses an adventurer: re-checked here, the guild loses reputation, their party breaks up, and they leave with
        // their gear. False = nothing changed.
        // NOTE: OnAdventurerDismissed fires before the roster removal, so the party ends as "dismissed" (not "died"); the
        // removal's own event then frees the bed and takes the avatar away, as for any departure.
        public bool Dismiss(int adventurerId)
        {
            var adventurer = AdventurerManager.HasInstance ? AdventurerManager.Instance.Find(adventurerId) : null;
            var check = CheckDismissal(adventurer);
            if (!check.Allowed)
                return false;

            GameEventsRelay.OnAdventurerDismissed.Invoke(adventurer, check.ReputationLoss);
            if (adventurer != null && !AdventurerManager.Instance.RemoveMember(adventurer.Id))
                return false;

            if (check.ReputationLoss > 0 && GuildManager.HasInstance)
                GuildManager.Instance.Reputation.Change(-check.ReputationLoss, ReputationSource.AdventurerDismissed);
            return true;
        }

        // Debug and testing: every waiting applicant leaves now (as if their time ran out).
        public void ExpireAllNow()
        {
            foreach (var applicant in new List<Applicant>(_applicants))
                End(applicant, ApplicantEndReason.Expired);
        }

        public void WriteTo(GameSaveData data)
        {
            var saved = _applicants.Select(applicant => applicant.ToSaved()).ToList();
            data.SetApplicants(saved);
        }

        // NOTE: Due applicants are collected first, then removed — never modifies the list while iterating it.
        private void OnTimeTick(GameDateTime now)
        {
            List<Applicant> due = null;
            foreach (var applicant in _applicants.Where(applicant => now.TotalMinutes >= applicant.ExpiresAtMinutes))
            {
                (due ??= new List<Applicant>()).Add(applicant);
            }

            if (due == null) return;
            foreach (var applicant in due)
                End(applicant, ApplicantEndReason.Expired);
        }

        private void End(Applicant applicant, ApplicantEndReason reason)
        {
            _applicants.Remove(applicant);
            GameEventsRelay.OnApplicantLeft.Invoke(applicant, reason);
        }

        // NOTE: Unknown class/species are dropped with a warning (by AdventurerManager.TryRebuild).
        private void Restore()
        {
            if (_pendingRestore == null)
                return;

            if (AdventurerManager.HasInstance)
            {
                foreach (var saved in _pendingRestore)
                {
                    if (AdventurerManager.Instance.TryRebuild(saved.Adventurer, out var adventurer))
                        _applicants.Add(new Applicant(adventurer, saved.ExpiresAtMinutes));
                }
            }

            _pendingRestore = null;
        }
    }
}