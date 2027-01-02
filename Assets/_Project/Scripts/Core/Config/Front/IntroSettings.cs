// Config section for Intro: its values are the IntroSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class IntroSettings : ConfigSection
    {
        [Tooltip("Narration typing speed.")]
        [SerializeField, Min(1f)] private float charactersPerSecond = 40f;

        [SerializeField, Min(0f)] private float slideCrossfadeDuration = 0.6f;

        [Tooltip("Fade of the whole cutscene to black once it ends or is skipped.")]
        [SerializeField, Min(0f)] private float endFadeDuration = 0.6f;

        [Tooltip("Seconds the skip key must be held to skip.")]
        [SerializeField, Min(0.1f)] private float skipHoldDuration = 1f;

        [Tooltip("How much faster the skip bar drains than it fills after releasing.")]
        [SerializeField, Min(1f)] private float skipDrainMultiplier = 2f;

        [Tooltip("On/off time of the blinking continue arrow.")]
        [SerializeField, Min(0.05f)] private float promptBlinkInterval = 0.5f;

        [Tooltip("UI pixels the narration box scrolls per mouse-wheel notch.")]
        [SerializeField, Min(1f)] private float textScrollStep = 10f;

        [Tooltip("Fade-in of the guild-naming panel after the cutscene.")]
        [SerializeField, Min(0f)] private float namingFadeDuration = 0.4f;

        public float CharactersPerSecond => charactersPerSecond;
        public float SlideCrossfadeDuration => slideCrossfadeDuration;
        public float EndFadeDuration => endFadeDuration;
        public float SkipHoldDuration => skipHoldDuration;
        public float SkipDrainMultiplier => skipDrainMultiplier;
        public float PromptBlinkInterval => promptBlinkInterval;
        public float TextScrollStep => textScrollStep;
        public float NamingFadeDuration => namingFadeDuration;
    }
}
