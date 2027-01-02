// Config section for Satisfaction: its values are the SatisfactionSettings asset in Data/Config/Adventurers, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class SatisfactionSettings : ConfigSection
    {
        [Header("Score (0–100)")]
        [Tooltip("Where a mood rests with nothing going on.")]
        [SerializeField, Range(0f, 100f)] private float baseline = 50f;
        [Tooltip("Level thresholds (ascending): below Miserable → Miserable, below Unhappy → Unhappy, from Happy → Happy.")]
        [SerializeField, Range(0f, 100f)] private float miserableBelow = 20f;
        [SerializeField, Range(0f, 100f)] private float unhappyBelow = 40f;
        [SerializeField, Range(0f, 100f)] private float happyFrom = 75f;

        [Header("Memories (fade to nothing over their days; one per reason)")]
        [SerializeField] private MoodEventValue[] memories =
        {
            new(MoodReason.NewArrival, 10f, 5f),
            new(MoodReason.AteSupper, 5f, 2f),
            new(MoodReason.WentHungry, -4f, 2f),
            new(MoodReason.QuestSucceeded, 6f, 4f),
            new(MoodReason.QuestFailed, -6f, 4f),
            new(MoodReason.GoodPay, 2f, 4f),
            new(MoodReason.PoorPay, -2f, 4f),
            new(MoodReason.Injured, -8f, 5f),
            new(MoodReason.InfirmaryCare, 5f, 4f),
            new(MoodReason.PromotionPassed, 10f, 6f),
            new(MoodReason.ExamFailed, -5f, 3f),
            new(MoodReason.ClassAdvanced, 10f, 6f),
            new(MoodReason.TrialFailed, -5f, 3f),
            new(MoodReason.PartyFormed, 5f, 4f),
            new(MoodReason.PartyBrokeUp, -6f, 4f),
            new(MoodReason.Recalled, -4f, 3f)
        };
        [Tooltip("The party share (%) that feels fair: Good Pay / Poor Pay are per 10% above / below it.")]
        [SerializeField, Range(0, 100)] private int fairSharePercent = 60;

        [Header("Situations (while they last)")]
        [SerializeField] private float lodgingOutside = -8f;
        [SerializeField] private float ownBed = 4f;
        [Tooltip("Idle dawns in a row before idling starts to hurt, then points per further idle dawn, down to the max penalty.")]
        [SerializeField, Min(0)] private int idleGraceDays = 2;
        [SerializeField] private float idlePerDay = -3f;
        [SerializeField, Min(0f)] private float idleMaxPenalty = 12f;

        [Header("Effects")]
        [Tooltip("Appeal an Unhappy / Miserable adventurer needs to sign up (1 = their normal expectation).")]
        [SerializeField, Min(1f)] private float unhappyAppeal = 1.2f;
        [SerializeField, Min(1f)] private float miserableAppeal = 1.4f;
        [Tooltip("Quest power bonus while Happy (0.03 = +3%).")]
        [SerializeField, Range(0f, 0.2f)] private float happyPowerBonus = 0.03f;
        [Tooltip("Miserable dawns in a row before a free adventurer quits (warned the day before). 0 = never.")]
        [SerializeField, Min(0)] private int leaveAfterDays = 3;
        [Tooltip("Reputation the guild loses when someone quits.")]
        [SerializeField, Min(0)] private int leaveReputation = 1;

        [Header("Look")]
        [Tooltip("Mood faces by level: Miserable, Unhappy, Content, Happy (12×12, Point filter). Empty = a framed coloured letter.")]
        [SerializeField] private Sprite[] moodIcons = new Sprite[4];
        [Tooltip("Mood text colours by level: Miserable, Unhappy, Content, Happy.")]
        [SerializeField] private Color[] levelColors =
        {
            new(0.86f, 0.33f, 0.31f),
            new(0.93f, 0.63f, 0.30f),
            new(0.86f, 0.84f, 0.78f),
            new(0.52f, 0.85f, 0.45f)
        };

        public float Baseline => baseline;
        public float MiserableBelow => miserableBelow;
        public float UnhappyBelow => unhappyBelow;
        public float HappyFrom => happyFrom;
        public int FairSharePercent => fairSharePercent;
        public float LodgingOutside => lodgingOutside;
        public float OwnBed => ownBed;
        public int IdleGraceDays => idleGraceDays;
        public float IdlePerDay => idlePerDay;
        public float IdleMaxPenalty => idleMaxPenalty;
        public float UnhappyAppeal => unhappyAppeal;
        public float MiserableAppeal => miserableAppeal;
        public float HappyPowerBonus => happyPowerBonus;
        public int LeaveAfterDays => leaveAfterDays;
        public int LeaveReputation => leaveReputation;

        // The tuning for a memory reason. False = not listed (that memory is never made).
        public bool TryGetMemory(MoodReason reason, out MoodEventValue value)
        {
            if (memories != null)
            {
                foreach (var candidate in memories)
                {
                    if (candidate.Reason != reason)
                        continue;
                    value = candidate;
                    return true;
                }
            }

            value = default;
            return false;
        }

        // NOTE: Short or empty lists → no sprite (the letter) / white.
        public Sprite IconFor(SatisfactionLevel level) =>
            moodIcons != null && (int)level < moodIcons.Length ? moodIcons[(int)level] : null;

        public Color ColorOf(SatisfactionLevel level) =>
            levelColors != null && (int)level < levelColors.Length ? levelColors[(int)level] : Color.white;
    }
}
