// Config section for Main Menu: its values are the PupilFollowSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class PupilFollowSettings : ConfigSection
    {
        [Tooltip("Furthest a pupil moves from its rest centre, in sprite pixels (x = sideways, y = up/down).")]
        [SerializeField] private Vector2 maxOffsetPixels = new(2f, 1f);

        [Tooltip("Cursor distance (sprite pixels) from an eye's centre at which its pupil reaches the max offset. " +
                 "Keep at or below half the distance between the pupils, so a cursor between the eyes crosses them inward.")]
        [SerializeField, Min(1f)] private float reachPixels = 8f;

        [Tooltip("Higher = snappier eye movement. Frame-rate independent.")]
        [SerializeField, Min(0.01f)] private float smoothing = 12f;

        public Vector2 MaxOffsetPixels => maxOffsetPixels;
        public float ReachPixels => reachPixels;
        public float Smoothing => smoothing;
    }
}
