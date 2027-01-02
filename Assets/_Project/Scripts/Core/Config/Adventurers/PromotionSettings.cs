// Config section for Adventurers: its values are the PromotionSettings asset in Data/Config/Adventurers, edited in the Game Config window.
using System;
using UnityEngine;

namespace WanderersGuild
{
    public class PromotionSettings : ConfigSection
    {
        [Header("Rank progress")]
        [Tooltip("Progress needed before an adventurer can take the exam for the next rank.")]
        [SerializeField, Min(0.5f)] private float progressRequired = 4f;
        [Tooltip("Progress per successful quest: quest one or more ranks above the adventurer's, same rank, one rank below. Two or more below gives 0.")]
        [SerializeField, Min(0f)] private float aboveRankProgress = 2f;
        [SerializeField, Min(0f)] private float sameRankProgress = 1f;
        [SerializeField, Min(0f)] private float oneBelowProgress = 0.5f;

        [Header("Eligibility")]
        [Tooltip("An exam needs the adventurer within this share of their rank's level cap (0.1: F cap 25 → level 22). " +
                 "National always needs the highest level.")]
        [SerializeField, Range(0f, 0.5f)] private float examLevelShare = 0.1f;

        [Header("Exam")]
        [Tooltip("Fee the guild pays for an exam, by target rank F → National.")]
        [SerializeField] private long[] feeByRank = { 0, 50, 100, 200, 400, 800, 1600, 3200 };
        [Tooltip("In-game days the adventurer is away for the exam, by target rank F → National (F is never a target).")]
        [SerializeField] private int[] examDaysByRank = { 1, 1, 2, 2, 3, 3, 4, 5 };
        [Tooltip("Exams are judged against this share of the target rank's per-member quest difficulty (1 = as hard as a " +
                 "quest slot of that rank; lower = easier). Class trials aren't affected.")]
        [SerializeField, Range(0.5f, 1f)] private float examDifficultyScale = 0.85f;
        [Tooltip("Share of rank progress kept after a failed exam (0.5 = half).")]
        [SerializeField, Range(0f, 1f)] private float failProgressKept = 0.5f;
        [Tooltip("Reputation when an adventurer passes (an adventurer achievement).")]
        [SerializeField] private int passReputation = 1;

        [Tooltip("Roster flag for someone ready for their promotion exam (gold aside). Empty = a framed \"P\".")]
        [SerializeField] private Sprite readyIcon;

        public float ExamLevelShare => examLevelShare;
        public float ProgressRequired => progressRequired;
        public float ExamDifficultyScale => examDifficultyScale;
        public float FailProgressKept => failProgressKept;
        public int PassReputation => passReputation;
        public Sprite ReadyIcon => readyIcon;

        // Progress a successful quest of this rank gives an adventurer of that rank.
        public float ProgressFor(GuildRank questRank, GuildRank adventurerRank)
        {
            var difference = (int)questRank - (int)adventurerRank;
            return difference switch
            {
                >= 1 => aboveRankProgress,
                0 => sameRankProgress,
                _ => difference == -1 ? oneBelowProgress : 0f
            };
        }

        public long Fee(GuildRank target) => Math.Max(0L, ByIndex(feeByRank, (int)target, 0L));

        // NOTE: At least 1 day; a short or empty list uses its last value (or 2 days).
        public int ExamDays(GuildRank target) => Mathf.Max(1, ByIndex(examDaysByRank, (int)target, 2));

        private static T ByIndex<T>(T[] values, int index, T fallback) =>
            values == null || values.Length == 0 ? fallback : values[Mathf.Clamp(index, 0, values.Length - 1)];
    }
}
