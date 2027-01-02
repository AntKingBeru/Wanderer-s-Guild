// Config section for Adventurers: its values are the RecruitmentSettings asset in Data/Config/Adventurers, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class RecruitmentSettings : ConfigSection
    {
        [Tooltip("How many applicants can wait at once (later from the Reception Desk's rank, with the effects).")]
        [SerializeField, Range(1, 10)] private int maxWaiting = 3;
        [Tooltip("In-game days an applicant waits in the Guild Hall before leaving.")]
        [SerializeField, Range(1, 30)] private int waitDays = 3;

        [Header("Dismissal")]
        [Tooltip("Reputation lost for dismissing anyone.")]
        [SerializeField, Min(0f)] private float baseReputationLoss = 1f;
        [Tooltip("Extra reputation lost per adventurer rank above F (F = 0, E = 1 …).")]
        [SerializeField, Min(0f)] private float reputationLossPerRank = 1f;
        [Tooltip("Extra reputation lost per level above 1 (their level in their current class).")]
        [SerializeField, Min(0f)] private float reputationLossPerLevel = 0.2f;

        public int MaxWaiting => maxWaiting;
        public long WaitMinutes => (long)waitDays * GameCalendar.MinutesPerDay;
        public float BaseReputationLoss => baseReputationLoss;
        public float ReputationLossPerRank => reputationLossPerRank;
        public float ReputationLossPerLevel => reputationLossPerLevel;
    }
}
