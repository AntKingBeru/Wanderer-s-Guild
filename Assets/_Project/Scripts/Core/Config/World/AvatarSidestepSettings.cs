// Config section for Avatar Sidestep: its values are the AvatarSidestepSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class AvatarSidestepSettings : ConfigSection
    {
        [Tooltip("Walkers ease aside to pass each other and anyone standing in the way (off = they walk through, as before).")]
        [SerializeField] private bool enabled = true;

        [Tooltip("How far a walker eases aside (units; a cell is 1).")]
        [SerializeField, Range(0.1f, 0.8f)] private float sideDistance = 0.5f;

        [Tooltip("Extra room checked beyond the offset — about half a figure's width — so nobody leans into furniture or walls.")]
        [SerializeField, Range(0f, 0.5f)] private float clearance = 0.25f;

        [Tooltip("How far ahead (units) someone counts as in the way.")]
        [SerializeField, Min(0.5f)] private float lookAhead = 2.5f;

        [Tooltip("Someone closer than this to the walker's line (units) is in the way.")]
        [SerializeField, Min(0.1f)] private float passWidth = 1f;

        [Tooltip("Stay aside until the other is this far behind (units).")]
        [SerializeField, Min(0f)] private float keepBehind = 0.6f;

        [Tooltip("Within this distance of the route's end (units), ease back onto the line — the step onto a spot stays exact.")]
        [SerializeField, Min(0f)] private float settleDistance = 1f;

        [Tooltip("How fast the offset eases, in units per second at Normal speed (game speed scales it, like walking).")]
        [SerializeField, Min(0.1f)] private float easeSpeed = 2.5f;

        public bool Enabled => enabled;
        public float SideDistance => sideDistance;
        public float Clearance => clearance;
        public float LookAhead => lookAhead;
        public float PassWidth => passWidth;
        public float KeepBehind => keepBehind;
        public float SettleDistance => settleDistance;
        public float EaseSpeed => easeSpeed;
    }
}
