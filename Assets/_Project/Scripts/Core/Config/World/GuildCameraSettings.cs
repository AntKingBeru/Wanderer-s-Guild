// Config section for World: its values are the GuildCameraSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class GuildCameraSettings : ConfigSection
    {
        [Tooltip("Vertical field of view (degrees).")]
        [SerializeField, Range(10f, 60f)] private float fieldOfView = 30f;

        [Tooltip("Distance from the focus point: zoomed out (far) and zoomed in (near). With 320×180 and 16 px/unit, ~21 units " +
                 "is 1 texel ≈ 1 pixel; farther than that, texels get smaller than a pixel (raise Render Size if it shimmers).")]
        [SerializeField, Min(1f)] private float farDistance = 30f;
        [SerializeField, Min(1f)] private float nearDistance = 21f;

        [Tooltip("Downward tilt (degrees): zoomed out and zoomed in (a few degrees flatter when close).")]
        [SerializeField, Range(10f, 89f)] private float farPitch = 55f;
        [SerializeField, Range(10f, 89f)] private float nearPitch = 45f;

        [Tooltip("Starting zoom (0 = far, 1 = near) and yaw (degrees). 45° = isometric; rotation steps keep the 45° offset.")]
        [SerializeField, Range(0f, 1f)] private float startZoom;
        [SerializeField] private float startYaw = 45f;

        [Tooltip("Zoom per wheel notch (0–1 range) and smoothing time.")]
        [SerializeField, Range(0.05f, 1f)] private float zoomStep = 0.2f;
        [SerializeField, Min(0f)] private float zoomSmoothTime = 0.12f;

        [Tooltip("Degrees per Q/E press and smoothing time.")]
        [SerializeField] private float rotationStep = 90f;
        [SerializeField, Min(0f)] private float rotationSmoothTime = 0.15f;

        [Tooltip("Keyboard pan speed (units/second at the far zoom; slower when zoomed in) and smoothing time.")]
        [SerializeField, Min(0f)] private float panSpeed = 12f;
        [SerializeField, Min(0f)] private float panSmoothTime = 0.08f;

        [Tooltip("How far inside the bounds box the focus point must stay.")]
        [SerializeField, Min(0f)] private float boundsPadding = 1f;

        [Tooltip("The zoomed-out distance grows with the guild: far enough to see the whole footprint (the camera bounds) × this " +
                 "margin, never closer than Far Distance and never farther than Max Far Distance.")]
        [SerializeField, Min(1f)] private float footprintFitMargin = 1.1f;
        [Tooltip("Furthest zoom out (units). Keep it under URP Shadows › Max Distance, or rooms at the back lose their shadows.")]
        [SerializeField, Min(1f)] private float maxFarDistance = 150f;
        [Tooltip("Seconds the zoom range takes to follow a grown (or shrunk) guild.")]
        [SerializeField, Min(0f)] private float footprintZoomSmoothTime = 0.6f;

        [Tooltip("Snap the camera to the render-pixel grid (at the focus distance) so textures don't crawl while panning.")]
        [SerializeField] private bool pixelSnap = true;

        public float FieldOfView => fieldOfView;
        public float FarDistance => Mathf.Max(farDistance, nearDistance);
        public float NearDistance => Mathf.Min(farDistance, nearDistance);
        public float FarPitch => farPitch;
        public float NearPitch => nearPitch;
        public float StartZoom => startZoom;
        public float StartYaw => startYaw;
        public float ZoomStep => zoomStep;
        public float ZoomSmoothTime => zoomSmoothTime;
        public float RotationStep => rotationStep;
        public float RotationSmoothTime => rotationSmoothTime;
        public float PanSpeed => panSpeed;
        public float PanSmoothTime => panSmoothTime;
        public float BoundsPadding => boundsPadding;
        public float FootprintFitMargin => footprintFitMargin;
        public float MaxFarDistance => Mathf.Max(maxFarDistance, FarDistance);
        public float FootprintZoomSmoothTime => footprintZoomSmoothTime;
        public bool PixelSnap => pixelSnap;
    }
}
