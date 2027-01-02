// Config section for Speech: its values are the SpeechSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class SpeechSettings : ConfigSection
    {
        [Tooltip("The lines adventurers say (Create › Wanderer's Guild › Speech Library — created filled with defaults). " +
                 "Empty = no bubbles.")]
        [SerializeField] private SpeechLibrary library;

        [Header("When")]
        [Tooltip("Chance per in-game hour that an adventurer at the guild says something idle (at a random minute of the hour).")]
        [SerializeField, Range(0f, 1f)] private float chatterChance = 0.1f;
        [Tooltip("Chance a Happy / Unhappy adventurer's chatter is about their mood (never while asleep).")]
        [SerializeField, Range(0f, 1f)] private float moodChatterChance = 0.5f;
        [Tooltip("In-game minutes a line waits for its speaker to come home (quest results, level-ups, injuries).")]
        [SerializeField, Min(1)] private int arrivalWaitMinutes = 120;
        [Tooltip("In-game minutes any other line may wait to be shown (busy speaker, too many bubbles) before it's dropped.")]
        [SerializeField, Min(1)] private int lineWaitMinutes = 30;

        [Header("Limits")]
        [Tooltip("Lines one adventurer may have waiting (the least important is dropped).")]
        [SerializeField, Min(1)] private int maxQueued = 2;
        [Tooltip("Most bubbles on screen at once (the pool size).")]
        [SerializeField, Min(1)] private int maxVisible = 5;
        [Tooltip("How many of those may be idle chatter.")]
        [SerializeField, Min(0)] private int maxChatterVisible = 2;

        [Header("Reading time (real seconds — frozen while paused, the same at every game speed)")]
        [SerializeField, Min(0.1f)] private float baseSeconds = 1.5f;
        [SerializeField, Min(0f)] private float secondsPerCharacter = 0.05f;
        [SerializeField, Min(0.1f)] private float maxSeconds = 4f;
        [Tooltip("Pause between two bubbles from the same adventurer.")]
        [SerializeField, Min(0f)] private float gapSeconds = 0.4f;
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.08f;
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.25f;

        [Header("Placement")]
        [Tooltip("UI pixels between the head and the tail's tip.")]
        [SerializeField, Min(0f)] private float headGapPixels = 2f;

        public SpeechLibrary Library => library;
        public float ChatterChance => chatterChance;
        public float MoodChatterChance => moodChatterChance;
        public int ArrivalWaitMinutes => arrivalWaitMinutes;
        public int LineWaitMinutes => lineWaitMinutes;
        public int MaxQueued => maxQueued;
        public int MaxVisible => maxVisible;
        public int MaxChatterVisible => Mathf.Min(maxChatterVisible, maxVisible);
        public float GapSeconds => gapSeconds;
        public float FadeInSeconds => fadeInSeconds;
        public float FadeOutSeconds => fadeOutSeconds;
        public float HeadGapPixels => headGapPixels;

        // Seconds a line stays up: base + per character, capped.
        public float ReadingSeconds(int characters) =>
            Mathf.Clamp(baseSeconds + secondsPerCharacter * characters, baseSeconds, Mathf.Max(baseSeconds, maxSeconds));
    }
}
