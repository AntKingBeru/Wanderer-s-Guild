// One guild adventurer: identity, species and class, experience (level derived, capped by rank), class growth, rank + progress,
// wealth, status, exam, gear, supper buff, injury, party, return from a recall, class trial and advancement.
namespace WanderersGuild
{
    public sealed class Adventurer
    {
        private readonly AdventurerSettings _settings;

        public Adventurer(int id, string name, SpeciesData species, ClassData classData, long experience, GuildRank rank,
                          int wealth, AdventurerStatus status, long joinedAtMinutes, StatBlock classGrowth, AdventurerSettings settings,
                          float rankProgress = 0f, long examReturnsAtMinutes = 0, EquipmentData[] equipment = null,
                          float wellFedBonus = 0f, InjurySeverity injury = InjurySeverity.None, long injuredUntilMinutes = 0,
                          long returningUntilMinutes = 0, string trialClassId = null, long trialReturnsAtMinutes = 0)
        {
            _settings = settings;
            Id = id;
            Name = name;
            Species = species;
            Class = classData;
            Rank = rank;

            // NOTE: After Rank — XP never passes the rank's cap (it stops there until the next promotion).
            Experience = System.Math.Clamp(experience, 0L, Table.ThresholdFor(LevelCap));
            Wealth = System.Math.Max(0, wealth);
            Status = status;
            JoinedAtMinutes = joinedAtMinutes;
            ClassGrowth = classGrowth;
            RankProgress = System.Math.Max(0f, rankProgress);
            ExamReturnsAtMinutes = System.Math.Max(0L, examReturnsAtMinutes);
            WellFedBonus = System.Math.Max(0f, wellFedBonus);
            Injury = injury;
            InjuredUntilMinutes = System.Math.Max(0L, injuredUntilMinutes);
            ReturningUntilMinutes = System.Math.Max(0L, returningUntilMinutes);
            TrialClassId = trialClassId ?? string.Empty;
            TrialReturnsAtMinutes = System.Math.Max(0L, trialReturnsAtMinutes);

            // NOTE: Each item goes into its own slot; nulls (unknown ids) leave the slot empty.
            if (equipment == null)
                return;
            foreach (var item in equipment)
            {
                if (item != null)
                    Equipment.Set(item.Slot, item);
            }
        }

        // Unique per guild (saved).
        public int Id { get; }
        public string Name { get; }
        public SpeciesData Species { get; }

        // Current class — changes only by passing a class trial (AdvanceTo).
        public ClassData Class { get; private set; }

        // Total XP over the adventurer's whole career (never reset); held at the rank's cap.
        public long Experience { get; private set; }

        // Adventurer rank — raised only by passing a promotion exam.
        public GuildRank Rank { get; private set; }

        // Progress toward the next rank's exam (from successful quests; capped by the promotion system).
        public float RankProgress { get; private set; }

        public int Wealth { get; private set; }

        // Idle, signed up, on a quest, in an exam, injured, returning or in a trial.
        public AdventurerStatus Status { get; private set; }
        public long JoinedAtMinutes { get; }

        // When a running promotion exam ends; 0 = none.
        public long ExamReturnsAtMinutes { get; private set; }

        // Every level's class points so far — each level added in the class held then (AddExperience).
        public StatBlock ClassGrowth { get; private set; }

        // Worn gear (changed by the armory and class advancement).
        public AdventurerEquipment Equipment { get; } = new();

        // Quest power bonus from supper (0 = not well-fed). Set only by the tavern at supper.
        public float WellFedBonus { get; private set; }

        public bool IsWellFed => WellFedBonus > 0f;

        // Current injury (None when healthy) and when it heals.
        public InjurySeverity Injury { get; private set; }
        public long InjuredUntilMinutes { get; private set; }

        // When a recalled adventurer gets back (meaningful only while Returning).
        public long ReturningUntilMinutes { get; private set; }

        // A running class trial: the target class id and when they're back (meaningful only while InTrial).
        public string TrialClassId { get; private set; }
        public long TrialReturnsAtMinutes { get; private set; }

        // The party they belong to (0 = none) and its teamwork power bonus. Set only by PartyManager (not saved
        // here — rebuilt from the saved parties on load).
        public int PartyId { get; private set; }
        public float TeamworkBonus { get; private set; }
        public bool IsInParty => PartyId != 0;

        // Quest power bonus from satisfaction (Happy). Set only by SatisfactionManager (not saved — recomputed on load).
        public float MoraleBonus { get; private set; }

        public void SetMorale(float bonus) => MoraleBonus = System.Math.Max(0f, bonus);

        private ExperienceTable Table => _settings.Experience;

        // The highest level of the adventurer's rank / of any rank, and the highest level overall.
        public int LevelCap => _settings.LevelCap(Rank);
        public int LevelCapFor(GuildRank rank) => _settings.LevelCap(rank);
        public int MaxLevel => Table.MaxLevel;

        public int Level => System.Math.Min(Table.LevelFor(Experience), LevelCap);
        public bool IsAtLevelCap => Level >= LevelCap;
        public float LevelProgress => IsAtLevelCap ? 1f : Table.Progress(Experience);

        // The stat formula without gear (base, species boost × level, class growth).
        public StatBlock BaseStats => AdventurerStats.Compute(Species, Level, ClassGrowth, _settings.BaseStat);

        // Stats including gear — what quests, exams and the roster use.
        public StatBlock Stats => BaseStats + Equipment.Bonus;

        // Adds XP, stopping at the rank's cap; every level gained adds the current class's points. Returns levels gained.
        public int AddExperience(long amount)
        {
            if (amount <= 0 || IsAtLevelCap)
                return 0;

            var before = Level;
            var cap = Table.ThresholdFor(LevelCap);
            Experience = amount > cap - Experience ? cap : Experience + amount;

            var gained = Level - before;
            if (gained > 0)
                ClassGrowth += Class.Growth * gained;
            return gained;
        }

        // Adds personal gold (saturating; never below 0).
        public void AddWealth(int amount)
        {
            if (amount <= 0)
                return;
            Wealth = amount > int.MaxValue - Wealth ? int.MaxValue : Wealth + amount;
        }

        // Spends personal gold. False (nothing spent) if they can't pay.
        public bool TrySpendWealth(int amount)
        {
            if (amount < 0 || amount > Wealth)
                return false;
            Wealth -= amount;
            return true;
        }

        // Sets the supper buff (0 clears it). Only the tavern calls this.
        public void SetWellFed(float bonus) => WellFedBonus = System.Math.Max(0f, bonus);

        public void SetParty(int partyId, float teamworkBonus)
        {
            PartyId = partyId;
            TeamworkBonus = System.Math.Max(0f, teamworkBonus);
        }

        public void ClearParty() => SetParty(0, 0f);

        // True if this call changed it.
        public bool SetStatus(AdventurerStatus status)
        {
            if (Status == status)
                return false;
            Status = status;
            return true;
        }

        // Adds rank progress, never beyond the cap. True if it changed.
        public bool AddRankProgress(float amount, float cap)
        {
            var next = System.Math.Min(cap, RankProgress + System.Math.Max(0f, amount));
            if (next <= RankProgress)
                return false;

            RankProgress = next;
            return true;
        }

        // NOTE: Class trial + advancement — only the advancement system calls these.
        public void StartTrial(string classId, long returnsAtMinutes)
        {
            TrialClassId = classId ?? string.Empty;
            TrialReturnsAtMinutes = System.Math.Max(0L, returnsAtMinutes);
            Status = AdventurerStatus.InTrial;
        }

        // Back from a trial (passed or not): Idle, trial data cleared.
        public void EndTrial()
        {
            ClearTrial();
            Status = AdventurerStatus.Idle;
        }

        // Clears trial data without touching the status (load repair).
        public void ClearTrial()
        {
            TrialClassId = string.Empty;
            TrialReturnsAtMinutes = 0;
        }

        // Becomes the new class: level, XP and growth so far are kept (later levels use the new class's points); rank kept,
        // rank progress reset.
        public void AdvanceTo(ClassData newClass)
        {
            if (newClass == null)
                return;

            Class = newClass;
            RankProgress = 0f;
        }

        // NOTE: Recall lifecycle — only the quest system calls these.
        public void StartReturn(long untilMinutes)
        {
            ReturningUntilMinutes = System.Math.Max(0L, untilMinutes);
            Status = AdventurerStatus.Returning;
        }

        // Home again: Idle.
        public void FinishReturn()
        {
            ReturningUntilMinutes = 0;
            Status = AdventurerStatus.Idle;
        }

        // NOTE: Injury lifecycle — only the injury system calls these. A new injury replaces a lighter or shorter one only
        // if it's worse or lasts longer (never shortens a recovery).
        public void Injure(InjurySeverity severity, long untilMinutes)
        {
            if (severity == InjurySeverity.None)
                return;

            if (severity > Injury)
                Injury = severity;
            InjuredUntilMinutes = System.Math.Max(InjuredUntilMinutes, untilMinutes);
            Status = AdventurerStatus.Injured;
        }

        // NOTE: The infirmary takes time off an injury; the recovery itself happens at the injury system's next check.
        public void HasteRecovery(long minutes)
        {
            if (Status != AdventurerStatus.Injured || minutes <= 0)
                return;

            InjuredUntilMinutes = System.Math.Max(0L, InjuredUntilMinutes - minutes);
        }

        // Healed: back to Idle.
        public void Recover()
        {
            ClearInjury();
            Status = AdventurerStatus.Idle;
        }

        // Clears the injury without touching the status (load repair).
        public void ClearInjury()
        {
            Injury = InjurySeverity.None;
            InjuredUntilMinutes = 0;
        }

        // NOTE: Exam lifecycle — only the promotion system calls these.
        public void StartExam(long returnsAtMinutes)
        {
            ExamReturnsAtMinutes = returnsAtMinutes;
            Status = AdventurerStatus.InExam;
        }

        // Passed: the new rank (a higher level cap — XP resumes), progress back to 0.
        public void PassExam(GuildRank newRank)
        {
            Rank = newRank;
            RankProgress = 0f;
            EndExam();
        }

        // Failed: progress keeps this share (GameConfig › Promotion › Fail Progress Kept).
        public void FailExam(float keptShare)
        {
            RankProgress *= System.Math.Clamp(keptShare, 0f, 1f);
            EndExam();
        }

        // Clears an exam without a result (repairs inconsistent saves).
        public void ClearExam(bool resetStatus)
        {
            ExamReturnsAtMinutes = 0;
            if (resetStatus) Status = AdventurerStatus.Idle;
        }

#if UNITY_EDITOR
        // Editor debug only: sets the rank directly (testing advancement).
        public void DebugSetRank(GuildRank rank) => Rank = rank;
#endif

        public SavedAdventurer ToSaved() =>
            new(Id, Name, Species.Id, Class.Id, Experience, Rank, Wealth, Status, JoinedAtMinutes, ClassGrowth,
                RankProgress, ExamReturnsAtMinutes, Equipment.ToIds(), WellFedBonus, Injury, InjuredUntilMinutes,
                ReturningUntilMinutes, TrialClassId, TrialReturnsAtMinutes);

        private void EndExam()
        {
            ExamReturnsAtMinutes = 0;
            Status = AdventurerStatus.Idle;
        }
    }
}