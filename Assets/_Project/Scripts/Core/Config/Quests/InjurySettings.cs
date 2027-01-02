// Config section for Risks: its values are the InjurySettings asset in Data/Config/Quests, edited in the Game Config window.
using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    public class InjurySettings : ConfigSection
    {
        [Header("Failure")]
        [Tooltip("Injury chance per member on a failed quest, plus the next value × how outmatched (1 − power ÷ difficulty).")]
        [SerializeField, Range(0f, 1f)] private float failureInjuryChance = 0.4f;
        [SerializeField, Range(0f, 1f)] private float failureInjuryPerOutmatch = 0.4f;

        [Tooltip("Deaths only happen when party power ÷ difficulty is below this.")]
        [SerializeField, Range(0f, 1f)] private float deathRatioThreshold = 0.6f;
        [Tooltip("Death chance per member = (threshold − ratio) × this, capped below.")]
        [SerializeField, Min(0f)] private float deathChancePerDeficit = 0.5f;
        [SerializeField, Range(0f, 1f)] private float maxDeathChance = 0.25f;

        [Header("Success")]
        [Tooltip("Chance per member of a Light injury on a successful quest.")]
        [SerializeField, Range(0f, 1f)] private float successInjuryChance = 0.05f;

        [Header("Severity (weights Light, Serious, Grave)")]
        [Tooltip("At an even fight (ratio ≥ 1).")]
        [SerializeField] private Vector3 evenWeights = new(60f, 30f, 10f);
        [Tooltip("Fully outmatched (ratio 0); in between, the weights blend.")]
        [SerializeField] private Vector3 outmatchedWeights = new(20f, 40f, 40f);

        [Header("Recovery (in-game days, inclusive)")]
        [SerializeField] private Vector2Int lightDays = new(1, 2);
        [SerializeField] private Vector2Int seriousDays = new(3, 5);
        [SerializeField] private Vector2Int graveDays = new(6, 10);

        [Header("Death")]
        [SerializeField] private int deathReputation = -3;

        public float FailureInjuryChance => failureInjuryChance;
        public float FailureInjuryPerOutmatch => failureInjuryPerOutmatch;
        public float DeathRatioThreshold => deathRatioThreshold;
        public float DeathChancePerDeficit => deathChancePerDeficit;
        public float MaxDeathChance => maxDeathChance;
        public float SuccessInjuryChance => successInjuryChance;
        public Vector3 EvenWeights => evenWeights;
        public Vector3 OutmatchedWeights => outmatchedWeights;
        public int DeathReputation => deathReputation;

        public Vector2Int RecoveryDays(InjurySeverity severity)
        {
            var range = severity switch
            {
                InjurySeverity.Light => lightDays,
                InjurySeverity.Serious => seriousDays,
                InjurySeverity.Grave => graveDays,
                _ => Vector2Int.zero
            };
            return new Vector2Int(Mathf.Max(0, range.x), Mathf.Max(range.x, range.y));
        }
    }
}
