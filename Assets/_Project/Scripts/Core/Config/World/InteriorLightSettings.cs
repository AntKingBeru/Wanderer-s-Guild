// Config section for Interior: its values are the InteriorLightSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class InteriorLightSettings : ConfigSection
    {
        [Tooltip("Daylight (0 night … 1 noon) at which interior lights start fading in.")]
        [SerializeField, Range(0f, 1f)] private float fadeStart = 0.5f;

        [Tooltip("Daylight at (and below) which they're fully on.")]
        [SerializeField, Range(0f, 1f)] private float fullOn = 0.2f;

        // 0 = off … 1 = full, smooth-stepped between the two daylight values.
        public float Strength(float daylight)
        {
            var high = Mathf.Max(fadeStart, fullOn + 0.001f);
            return Mathf.SmoothStep(1f, 0f, Mathf.InverseLerp(fullOn, high, daylight));
        }
    }
}
