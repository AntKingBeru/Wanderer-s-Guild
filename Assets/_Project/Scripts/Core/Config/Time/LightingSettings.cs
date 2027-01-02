// Config section for Lighting: its values are the LightingSettings asset in Data/Config/Time, edited in the Game Config window.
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
    public class LightingSettings : ConfigSection
    {
        [Tooltip("Sun colour over the day (0 = midnight, 0.5 = noon). Night stays a readable moonlit blue.")]
        [SerializeField] private Gradient sunColor = DefaultSunColor();

        [Tooltip("Sun intensity over the day (0 = midnight, 0.5 = noon).")]
        [SerializeField] private AnimationCurve sunIntensity = new(
            new Keyframe(0f, 0.35f), new Keyframe(0.22f, 0.35f), new Keyframe(0.3f, 0.9f), new Keyframe(0.5f, 1.15f),
            new Keyframe(0.7f, 0.9f), new Keyframe(0.8f, 0.35f), new Keyframe(1f, 0.35f));

        [Tooltip("Sun elevation in degrees over the day: low at dawn/dusk, high at noon; the night 'moon' sits mid-high.")]
        [SerializeField] private AnimationCurve sunElevation = new(
            new Keyframe(0f, 40f), new Keyframe(0.22f, 35f), new Keyframe(0.26f, 10f), new Keyframe(0.5f, 60f),
            new Keyframe(0.74f, 10f), new Keyframe(0.78f, 35f), new Keyframe(1f, 40f));

        [Tooltip("Compass direction (yaw) of the sun at noon; it sweeps a full circle per day (east at dawn, west at dusk).")]
        [SerializeField] private float noonYaw = 180f;

        [Tooltip("Ambient light colour over the day (URP ambient mode Flat).")]
        [SerializeField] private Gradient ambientColor = DefaultAmbient();

        [Tooltip("Hard shadows keep edges on the pixel grid; Soft blurs them.")]
        [SerializeField] private LightShadows shadows = LightShadows.Hard;

        public Gradient SunColor => sunColor;
        public AnimationCurve SunIntensity => sunIntensity;
        public AnimationCurve SunElevation => sunElevation;
        public float NoonYaw => noonYaw;
        public Gradient AmbientColor => ambientColor;
        public LightShadows Shadows => shadows;

        // NOTE: Gradients take at most 8 color keys.
        private static Gradient DefaultSunColor()
        {
            Gradient gradient = new();
            gradient.SetKeys(new[]
            {
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0f),
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0.22f),
                new GradientColorKey(new Color(1.00f, 0.60f, 0.40f), 0.27f),
                new GradientColorKey(new Color(1.00f, 0.92f, 0.80f), 0.35f),
                new GradientColorKey(new Color(1.00f, 0.98f, 0.94f), 0.50f),
                new GradientColorKey(new Color(1.00f, 0.90f, 0.75f), 0.68f),
                new GradientColorKey(new Color(1.00f, 0.55f, 0.35f), 0.76f),
                new GradientColorKey(new Color(0.40f, 0.50f, 0.85f), 0.83f)
            }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }

        private static Gradient DefaultAmbient()
        {
            Gradient gradient = new();
            gradient.SetKeys(new[]
            {
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0f),
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0.22f),
                new GradientColorKey(new Color(0.32f, 0.25f, 0.24f), 0.28f),
                new GradientColorKey(new Color(0.42f, 0.42f, 0.45f), 0.40f),
                new GradientColorKey(new Color(0.42f, 0.42f, 0.45f), 0.62f),
                new GradientColorKey(new Color(0.32f, 0.23f, 0.22f), 0.76f),
                new GradientColorKey(new Color(0.16f, 0.19f, 0.32f), 0.83f)
            }, new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });
            return gradient;
        }
    }
}
