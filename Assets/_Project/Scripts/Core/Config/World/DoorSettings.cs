// Config section for Doors: its values are the DoorSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class DoorSettings : ConfigSection
    {
        [Tooltip("A door opens while an adventurer is within this many units (flat distance) of it.")]
        [SerializeField, Min(0.1f)] private float openRadius = 1.6f;

        [Tooltip("Degrees per second a door leaf swings.")]
        [SerializeField, Min(1f)] private float swingSpeed = 300f;

        public float OpenRadius => openRadius;
        public float SwingSpeed => swingSpeed;
    }
}
