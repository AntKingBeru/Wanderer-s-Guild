// Structs for the Time system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Time
    // An in-game calendar date (1-based). Calendar rules (month/season lengths) come with the time system.
    [Serializable]
    public struct GameDateStamp
    {
        [SerializeField] private int year;
        [SerializeField] private int month;
        [SerializeField] private int day;

        public GameDateStamp(int year, int month, int day)
        {
            this.year = year;
            this.month = month;
            this.day = day;
        }

        public int Year => year;
        public int Month => month;
        public int Day => day;
        public bool IsValid => year >= 1 && month >= 1 && day >= 1;
    }
    
    // One calendar month: its display name and the season it belongs to.
    [Serializable]
    public struct MonthDefinition
    {
        [SerializeField] private string name;
        [SerializeField] private Season season;

        public MonthDefinition(string name, Season season)
        {
            this.name = name;
            this.season = season;
        }

        public string Name => name;
        public Season Season => season;
    }
    
    // A moment of in-game time, fully broken down. TotalMinutes is the source of truth.
    public readonly struct GameDateTime : IEquatable<GameDateTime>
    {
        public GameDateTime(long totalMinutes, int year, int month, int day, int hour, int minute, Season season, DayPhase phase)
        {
            TotalMinutes = totalMinutes;
            Year = year;
            Month = month;
            Day = day;
            Hour = hour;
            Minute = minute;
            Season = season;
            Phase = phase;
        }

        // Minutes since Year 1, Month 1, Day 1, 00:00.
        public long TotalMinutes { get; }
        public int Year { get; }
        public int Month { get; }
        public int Day { get; }
        public int Hour { get; }
        public int Minute { get; }
        public Season Season { get; }
        public DayPhase Phase { get; }

        public GameDateStamp Date => new(Year, Month, Day);

        public bool Equals(GameDateTime other) => TotalMinutes == other.TotalMinutes;
        public override bool Equals(object obj) => obj is GameDateTime other && Equals(other);
        public override int GetHashCode() => TotalMinutes.GetHashCode();
    }
    #endregion
}
