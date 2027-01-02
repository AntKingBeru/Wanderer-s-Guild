// Config section for Settings: its values are the DisplaySettingsConfig asset in Data/Config/App, edited in the Game Config window.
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
    public class DisplaySettingsConfig : ConfigSection
    {
        [SerializeField] private WindowModeSetting defaultWindowMode = WindowModeSetting.Borderless;
        [SerializeField] private bool defaultVSync = true;

        [Tooltip("FPS limit choices in slider order. 0 = Unlimited.")]
        [SerializeField] private int[] fpsLimits = { 30, 60, 90, 120, 144, 165, 240, 0 };
        [SerializeField, Min(0)] private int defaultFpsLimitIndex = 7;

        [SerializeField, Range(0, 100)] private int defaultBrightness = 50;
        [Tooltip("Brightness slider moves in steps of this much.")]
        [SerializeField, Range(1, 25)] private int brightnessStep = 5;
        [Tooltip("Exposure (EV) at brightness 0 / 100 is minus / plus this. 50 = no change.")]
        [SerializeField, Min(0.1f)] private float maxExposure = 1f;
        [Tooltip("Priority of the global brightness Volume; keep above every scene Volume.")]
        [SerializeField] private float brightnessVolumePriority = 100f;

        [Tooltip("Seconds before a resolution/window/monitor change reverts unless the player keeps it.")]
        [SerializeField, Min(1)] private int keepPromptSeconds = 10;

        [Tooltip("Seconds between FPS counter updates (averaged over that window).")]
        [SerializeField, Min(0.1f)] private float fpsCounterInterval = 0.5f;

        [Tooltip("Keep the game running while its window (or the browser) isn't focused.")]
        [SerializeField] private bool defaultRunInBackground;

        public WindowModeSetting DefaultWindowMode => defaultWindowMode;
        public bool DefaultVSync => defaultVSync;
        public int FpsLimitCount => fpsLimits?.Length ?? 0;
        public int DefaultFpsLimitIndex => Mathf.Clamp(defaultFpsLimitIndex, 0, Mathf.Max(0, FpsLimitCount - 1));
        public int DefaultBrightness => defaultBrightness;
        public int BrightnessStep => brightnessStep;
        public float MaxExposure => maxExposure;
        public float BrightnessVolumePriority => brightnessVolumePriority;
        public int KeepPromptSeconds => keepPromptSeconds;
        public float FpsCounterInterval => fpsCounterInterval;
        public bool DefaultRunInBackground => defaultRunInBackground;

        // The FPS limit at a slider index; 0 means Unlimited.
        public int FpsLimitAt(int index) =>
            FpsLimitCount == 0 ? 0 : fpsLimits[Mathf.Clamp(index, 0, FpsLimitCount - 1)];
    }
}
