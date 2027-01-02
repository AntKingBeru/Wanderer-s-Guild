// Config section for Guild: its values are the GuildHudSettings asset in Data/Config/Guild, edited in the Game Config window.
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
    public class GuildHudSettings : ConfigSection
    {
        [Tooltip("Gold number colour for a moment after a gain / a loss.")]
        [SerializeField] private Color goldGainColor = new Color32(96, 184, 88, 255);
        [SerializeField] private Color goldLossColor = new Color32(224, 112, 96, 255);
        [SerializeField, Min(0f)] private float goldFlashDuration = 0.4f;

        [Tooltip("Counter shake on every change (gold and adventurers): whole UI pixels, alternating left/right, one step per interval.")]
        [SerializeField, Range(1, 4)] private int goldShakePixels = 1;
        [SerializeField, Range(1, 12)] private int goldShakeSteps = 6;
        [SerializeField, Min(0.01f)] private float goldShakeStepDuration = 0.04f;

        [Tooltip("Adventurer count colour while the guild is full.")]
        [SerializeField] private Color adventurersFullColor = new Color32(232, 176, 64, 255);

        [Header("Floating numbers")]
        [Tooltip("Colour of a gain / a loss.")]
        [SerializeField] private Color floatGainColor = new Color32(96, 184, 88, 255);
        [SerializeField] private Color floatLossColor = new Color32(224, 112, 96, 255);
        [Tooltip("Life time, and how far it drifts (x = left, y = down) in UI pixels.")]
        [SerializeField, Min(0.1f)] private float floatDuration = 0.9f;
        [SerializeField] private Vector2 floatDrift = new(10f, 8f);
        [Tooltip("Gap between a float and its counter's left edge; rows for changes that arrive together.")]
        [SerializeField, Min(0f)] private float floatGapPixels = 2f;
        [SerializeField, Min(0f)] private float floatStackPixels = 8f;
        [SerializeField, Min(0f)] private float floatStackWindow = 0.35f;
        [SerializeField, Range(1, 5)] private int floatStackRows = 3;
        [SerializeField, Range(2, 16)] private int floatPoolSize = 6;

        [Tooltip("Time for the rank bar to fill to a new value.")]
        [SerializeField, Min(0f)] private float rankFillDuration = 0.4f;

        [Tooltip("Reputation bar: fade in/out time, fill animation time, and how long it stays after a change.")]
        [SerializeField, Min(0f)] private float reputationFadeDuration = 0.2f;
        [SerializeField, Min(0f)] private float reputationFillDuration = 0.3f;
        [SerializeField, Min(0f)] private float reputationShowDuration = 2f;

        [Tooltip("Rank-up banner: on-screen time, fade time, and UI pixels it slides down from.")]
        [SerializeField, Min(0f)] private float bannerDuration = 3f;
        [SerializeField, Min(0f)] private float bannerFadeDuration = 0.3f;
        [SerializeField, Min(0f)] private float bannerSlidePixels = 6f;

        public Color GoldGainColor => goldGainColor;
        public Color GoldLossColor => goldLossColor;
        public float GoldFlashDuration => goldFlashDuration;
        public int GoldShakePixels => goldShakePixels;
        public int GoldShakeSteps => goldShakeSteps;
        public float GoldShakeStepDuration => goldShakeStepDuration;
        public Color AdventurersFullColor => adventurersFullColor;
        public Color FloatGainColor => floatGainColor;
        public Color FloatLossColor => floatLossColor;
        public float FloatDuration => floatDuration;
        public Vector2 FloatDrift => floatDrift;
        public float FloatGapPixels => floatGapPixels;
        public float FloatStackPixels => floatStackPixels;
        public float FloatStackWindow => floatStackWindow;
        public int FloatStackRows => floatStackRows;
        public int FloatPoolSize => floatPoolSize;
        public float RankFillDuration => rankFillDuration;
        public float ReputationFadeDuration => reputationFadeDuration;
        public float ReputationFillDuration => reputationFillDuration;
        public float ReputationShowDuration => reputationShowDuration;
        public float BannerDuration => bannerDuration;
        public float BannerFadeDuration => bannerFadeDuration;
        public float BannerSlidePixels => bannerSlidePixels;
    }
}
