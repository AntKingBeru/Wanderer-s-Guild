// Config section for Equipment: its values are the EquipmentSettings asset in Data/Config/Equipment, edited in the Game Config window.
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
    public class EquipmentSettings : ConfigSection
    {
        [Tooltip("EquipmentDatabase (the Data Studio's Equipment tab writes it).")]
        [SerializeField] private EquipmentDatabase database;

        [Tooltip("Share of a replaced item's price the guild pays back to the adventurer.")]
        [SerializeField, Range(0f, 1f)] private float sellBackFraction = 0.25f;

        [Header("Stat budget")]
        [Tooltip("Most stat points one item may give in all, by its rank F → National (no stat below 0).")]
        [SerializeField] private int[] statBudgetByRank = { 3, 5, 8, 12, 16, 21, 27, 34 };

        [Tooltip("A two-handed item's budget is its rank's budget × this (rounded half up) — it takes both hands.")]
        [SerializeField, Range(1f, 3f)] private float twoHandedBudgetMultiplier = 1.5f;

        public EquipmentDatabase Database => database;
        public float SellBackFraction => sellBackFraction;

        // The rank's stat budget (the last entry covers any rank past the list; an empty list gives 0), × the two-handed multiplier
        // for two-handed items. NOTE: Rounded half up — Mathf.RoundToInt would round 4.5 down to 4.
        public int StatBudget(GuildRank rank, bool twoHanded)
        {
            var budget = statBudgetByRank is { Length: > 0 }
                ? Mathf.Max(0, statBudgetByRank[Mathf.Clamp((int)rank, 0, statBudgetByRank.Length - 1)])
                : 0;
            return twoHanded ? (int)Math.Round(budget * twoHandedBudgetMultiplier, MidpointRounding.AwayFromZero) : budget;
        }
    }
}
