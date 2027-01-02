// Config section for Advancement: its values are the AdvancementSettings asset in Data/Config/Adventurers, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class AdvancementSettings : ConfigSection
    {
        [Tooltip("Trial fee = the promotion fee of the next rank × this.")]
        [SerializeField, Min(0f)] private float feeMultiplier = 1f;

        [Tooltip("In-game days a class trial takes (away, like an exam).")]
        [SerializeField, Min(1)] private int trialDays = 2;

        [Tooltip("Reputation when someone passes a class trial.")]
        [SerializeField] private int passReputation = 1;

        [Tooltip("Roster flag for someone ready for a class advancement trial (gold aside). Empty = a framed \"A\".")]
        [SerializeField] private Sprite readyIcon;

        public float FeeMultiplier => feeMultiplier;
        public int TrialDays => trialDays;
        public int PassReputation => passReputation;
        public Sprite ReadyIcon => readyIcon;
    }
}
