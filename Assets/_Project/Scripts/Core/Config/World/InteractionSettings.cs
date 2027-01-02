// Config section for World: its values are the InteractionSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class InteractionSettings : ConfigSection
    {
        [Tooltip("Physics layer the interactables' colliders are put on (hover rays only hit this layer).")]
        [SerializeField, Range(0, 31)] private int interactableLayer = 8;

        [Tooltip("Rendering-layer bit switched on while hovered. MUST match the PixelOutline renderer feature's bit.")]
        [SerializeField, Range(0, 31)] private int outlineRenderingLayer = 7;

        [Tooltip("Hover outline thickness in UI pixels (× World View › Render Scale texels), so it matches the UI at any scale.")]
        [SerializeField, Range(1, 3)] private int outlineWidth = 1;

        [Tooltip("Longest hover ray (units).")]
        [SerializeField, Min(1f)] private float maxRayDistance = 200f;

        [Tooltip("Gap between the object's top and its name label (render pixels).")]
        [SerializeField, Min(0f)] private float labelGap = 2f;

        public int InteractableLayer => interactableLayer;
        public int InteractableMask => 1 << interactableLayer;
        public uint OutlineBit => 1u << outlineRenderingLayer;
        public int OutlineWidth => Mathf.Clamp(outlineWidth, 1, 3);
        public float MaxRayDistance => maxRayDistance;
        public float LabelGap => labelGap;
    }
}
