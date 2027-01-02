// Config section for Processions: its values are the ProcessionSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class ProcessionSettings : ConfigSection
    {
        [Tooltip("Longest a departing party waits for everyone to reach the entrance (seconds at Normal speed; game speed scales " +
                 "every value here, like walking).")]
        [SerializeField, Min(0f)] private float maxGatherSeconds = 15f;
        [Tooltip("Seconds the gathered party stands together before heading out.")]
        [SerializeField, Min(0f)] private float huddleSeconds = 0.8f;
        [Tooltip("Seconds between party members walking out the door.")]
        [SerializeField, Min(0f)] private float fileGapSeconds = 0.4f;
        [Tooltip("Seconds between adventurers appearing at the entrance — a returning party comes in as a line.")]
        [SerializeField, Min(0f)] private float arrivalGapSeconds = 0.4f;

        public float MaxGatherSeconds => maxGatherSeconds;
        public float HuddleSeconds => huddleSeconds;
        public float FileGapSeconds => fileGapSeconds;
        public float ArrivalGapSeconds => arrivalGapSeconds;
    }
}
