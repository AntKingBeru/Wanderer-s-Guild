// Config section for Main Menu: its values are the ParallaxSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class ParallaxSettings : ConfigSection
    {
        [Tooltip("World-unit shift of a depth-1 (back-most) layer at the screen edge. Layers get this much overhang.")]
        [SerializeField] private Vector2 maxShift = new(0.4f, 0.25f);

        [Tooltip("Higher = snappier follow. Frame-rate independent.")]
        [SerializeField, Min(0.01f)] private float smoothing = 6f;

        [Tooltip("On: layers move opposite the pointer (looking-around feel). Off: layers follow the pointer.")]
        [SerializeField] private bool moveAgainstPointer = true;

        [Tooltip("On: every layer in a group shares the largest required scale (uniform pixel size, more crop on ultrawide).\n" +
                 "Off: only layers that need it scale up further (less crop, slightly larger pixels on those layers).")]
        [SerializeField] private bool uniformLayerScale = true;

        [Tooltip("How much layers follow the camera during pans (× depth). 0 = flat pan; higher = stronger depth.")]
        [SerializeField, Range(0f, 0.9f)] private float panStrength = 0.3f;

        [Tooltip("Character groups: pointer shift relative to the background (0.5 = half as far).")]
        [SerializeField, Range(0f, 1f)] private float characterPointerStrength = 0.5f;

        [Tooltip("Character groups: follow speed (lower than Smoothing = lazier).")]
        [SerializeField, Min(0.01f)] private float characterSmoothing = 3f;

        [Tooltip("Pan joints: how many sprite pixels the upper layer's edge sinks into the lower one (hides hairline seams).")]
        [SerializeField, Range(0f, 4f)] private float panJointOverlapPixels = 1f;

        public Vector2 MaxShift => maxShift;
        public float Smoothing => smoothing;
        public bool MoveAgainstPointer => moveAgainstPointer;
        public bool UniformLayerScale => uniformLayerScale;
        public float PanStrength => panStrength;
        public float PanJointOverlapPixels => panJointOverlapPixels;

        public float PointerStrength(ParallaxMotion motion) => motion == ParallaxMotion.Character ? characterPointerStrength : 1f;
        public float SmoothingFor(ParallaxMotion motion) => motion == ParallaxMotion.Character ? characterSmoothing : smoothing;
    }
}
