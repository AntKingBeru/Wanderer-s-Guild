// Config section for Time: its values are the TimeSettings asset in Data/Config/Time, edited in the Game Config window.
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
    public class TimeSettings : ConfigSection
    {
        [Tooltip("Months in calendar order; a year has this many months. Each month belongs to one season.")]
        [SerializeField] private MonthDefinition[] months =
        {
            new("Spring", Season.Spring),
            new("Summer", Season.Summer),
            new("Autumn", Season.Autumn),
            new("Winter", Season.Winter)
        };

        [SerializeField, Min(1)] private int daysPerMonth = 28;

        [Tooltip("Real seconds one in-game day takes at Normal speed (1440 = 24 minutes = 1 real second per in-game minute).")]
        [SerializeField, Min(1f)] private float realSecondsPerDay = 1440f;

        [Tooltip("In-game minutes per simulation tick. Speed changes how often ticks happen, never their size.")]
        [SerializeField, Range(1, 60)] private int minutesPerTick = 1;

        [SerializeField, Min(1f)] private float fastMultiplier = 2f;
        [SerializeField, Min(1f)] private float veryFastMultiplier = 4f;

        [Tooltip("At most this many ticks run in one frame; any larger backlog (after a hitch) is dropped.")]
        [SerializeField, Min(1)] private int maxTicksPerFrame = 8;

        [Tooltip("Start hours of each day phase. Must be ascending: Dawn < Day < Dusk < Night.")]
        [SerializeField, Range(0, 23)] private int dawnHour = 5;
        [SerializeField, Range(0, 23)] private int dayHour = 7;
        [SerializeField, Range(0, 23)] private int duskHour = 18;
        [SerializeField, Range(0, 23)] private int nightHour = 20;

        [Tooltip("Hour a new game (and, until the full game save exists, a loaded game) starts at.")]
        [SerializeField, Range(0, 23)] private int startHour = 8;

        public int MonthsPerYear => Mathf.Max(1, months?.Length ?? 0);
        public int DaysPerMonth => daysPerMonth;
        public int DaysPerYear => MonthsPerYear * daysPerMonth;
        public float RealSecondsPerDay => realSecondsPerDay;
        public int MinutesPerTick => minutesPerTick;
        public int MaxTicksPerFrame => maxTicksPerFrame;
        public int DawnHour => dawnHour;
        public int DayHour => dayHour;
        public int DuskHour => duskHour;
        public int NightHour => nightHour;
        public int StartHour => startHour;
        public bool HasValidPhaseHours => dawnHour < dayHour && dayHour < duskHour && duskHour < nightHour;

        // 1-based month → its name ("M5" when the calendar has no such month).
        public string MonthName(int month) =>
            months != null && month >= 1 && month <= months.Length && !string.IsNullOrEmpty(months[month - 1].Name)
                ? months[month - 1].Name
                : $"M{month}";

        // 1-based month → its season (clamped into the calendar).
        public Season SeasonOf(int month) =>
            months == null || months.Length == 0 ? Season.Spring : months[Mathf.Clamp(month, 1, months.Length) - 1].Season;

        public float Multiplier(GameSpeed speed) => speed switch
        {
            GameSpeed.Normal => 1f,
            GameSpeed.Fast => fastMultiplier,
            GameSpeed.VeryFast => veryFastMultiplier,
            _ => 0f
        };
    }
}
