// Config section for Avatars: its values are the AvatarSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class AvatarSettings : ConfigSection
    {
        [Tooltip("Lit, alpha-clipped material for avatar quads (URP Simple Lit: Alpha Clipping on, Render Face Both). The " +
                 "sheet texture and frame are set per avatar with a property block.")]
        [SerializeField] private Material material;

        [Tooltip("Which sheet each species + class combination uses (most specific entry wins).")]
        [SerializeField] private AvatarSheetCatalog catalog;

        [Tooltip("Pixel size of one frame in every sheet (sheets are frame width × columns by frame height × 4).")]
        [SerializeField] private Vector2Int frameSize = new(48, 52);

        [Tooltip("Height of a character in world units (one unit = one grid cell); the width follows the frame's aspect.")]
        [SerializeField, Min(0.1f)] private float worldHeight = 2.5f;

        [Tooltip("Walking speed in world units per second at Normal speed (Fast/Very Fast scale it).")]
        [SerializeField, Min(0.1f)] private float walkSpeed = 3f;

        [Tooltip("Leisure: in-game minutes before picking something else (random in this range).")]
        [SerializeField] private Vector2Int dwellMinutes = new(30, 120);

        [Tooltip("Leisure: chance to go sit on a free Seat instead of wandering.")]
        [SerializeField, Range(0f, 1f)] private float seatChance = 0.5f;

        [Header("Schedule")]
        [Tooltip("Sleep from this hour (wraps past midnight)…")]
        [SerializeField, Range(0, 23)] private int sleepStartHour = 22;
        [Tooltip("…until this hour.")]
        [SerializeField, Range(0, 23)] private int sleepEndHour = 6;

        [Header("World")]
        [Tooltip("Height of the floor avatars stand on.")]
        [SerializeField] private float floorHeight;

        [Tooltip("Most cells A* may visit before giving up (keeps a broken layout from stalling a frame).")]
        [SerializeField, Min(100)] private int maxPathNodes = 5000;

        [Header("Card")]
        [Tooltip("The floating card's offset from the avatar's label anchor (render pixels; +x = right).")]
        [SerializeField] private Vector2 cardOffset = new(8f, -10f);
        [Tooltip("Keep the card at least this far below the top of the view (clears the HUD bar).")]
        [SerializeField, Min(0f)] private float cardTopMargin = 26f;

        [Header("Poses (faked from the walk sheet)")]
        [Tooltip("Share of the FIGURE (measured per sheet, not the frame) hidden from the bottom when sitting — the legs — so " +
                 "short and tall species lose the same proportion. Rounded to whole sheet pixels.")]
        [SerializeField, Range(0f, 0.7f)] private float sitLegShare = 0.45f;
        [Tooltip("World units above the Seat / Table spot the bottom of a sitting sprite sits (0 = on the spot — put the spot on " +
                 "the seat surface).")]
        [SerializeField] private float sitOffset;
        [Tooltip("World units above the Bed spot a sleeping sprite lies.")]
        [SerializeField] private float sleepOffset = 0.02f;
        [Tooltip("Size of a sleeping sprite relative to standing.")]
        [SerializeField, Range(0.3f, 1.2f)] private float sleepScale = 0.8f;
        [Tooltip("Longest a sleeping figure may be, in world units (the bed's length); taller species are scaled down to fit. " +
                 "0 = no limit.")]
        [SerializeField, Min(0f)] private float maxSleepLength = 1.8f;

        public Material Material => material;
        public AvatarSheetCatalog Catalog => catalog;
        public Vector2Int FrameSize => new(Mathf.Max(1, frameSize.x), Mathf.Max(1, frameSize.y));
        public float WorldHeight => worldHeight;
        public float WalkSpeed => walkSpeed;
        public Vector2Int DwellMinutes => new(Mathf.Max(1, dwellMinutes.x), Mathf.Max(dwellMinutes.x, dwellMinutes.y));
        public float SeatChance => seatChance;
        public int SleepStartHour => sleepStartHour;
        public int SleepEndHour => sleepEndHour;
        public float FloorHeight => floorHeight;
        public int MaxPathNodes => maxPathNodes;
        public Vector2 CardOffset => cardOffset;
        public float CardTopMargin => cardTopMargin;
        public float SitLegShare => sitLegShare;
        public float SitOffset => sitOffset;
        public float SleepOffset => sleepOffset;
        public float SleepScale => sleepScale;
        public float MaxSleepLength => maxSleepLength;
    }
}
