// Config section for Quest Recall: its values are the QuestRecallSettings asset in Data/Config/Quests, edited in the Game Config window.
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
    public class QuestRecallSettings : ConfigSection
    {
        [Tooltip("Reputation change when the player recalls a party mid-quest (the only penalty).")]
        [SerializeField] private int reputation = -2;

        [Tooltip("Share of the quest's remaining time the party needs to get back (0.5 = half, rounded up).")]
        [SerializeField, Range(0f, 1f)] private float returnFraction = 0.5f;

        public int Reputation => reputation;
        public float ReturnFraction => returnFraction;
    }
}
