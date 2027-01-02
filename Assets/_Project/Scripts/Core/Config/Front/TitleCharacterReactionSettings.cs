// Config section for Main Menu: its values are the TitleCharacterReactionSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class TitleCharacterReactionSettings : ConfigSection
    {
        [Tooltip("Physics layers the character's click shapes are on.")]
        [SerializeField] private LayerMask clickLayers = ~0;

        [Tooltip("How far a clicked eyebrow rises, in sprite pixels (one pixel per step).")]
        [SerializeField, Range(1, 8)] private int eyebrowRaisePixels = 2;
        [SerializeField, Min(0.01f)] private float eyebrowStepDuration = 0.04f;
        [Tooltip("Time the eyebrow stays fully raised.")]
        [SerializeField, Min(0f)] private float eyebrowHoldDuration = 0.35f;

        [Tooltip("Moustache twitch: whole-pixel offsets shown in order, each for its duration; it returns to rest afterwards.")]
        [SerializeField] private PixelStep[] moustacheTwitch =
        {
            new(new Vector2Int(0, 1), 0.05f),
            new(new Vector2Int(0, 0), 0.05f),
            new(new Vector2Int(1, 0), 0.05f),
            new(new Vector2Int(-1, 0), 0.05f),
            new(new Vector2Int(0, 1), 0.05f)
        };

        public LayerMask ClickLayers => clickLayers;
        public int EyebrowRaisePixels => eyebrowRaisePixels;
        public float EyebrowStepDuration => eyebrowStepDuration;
        public float EyebrowHoldDuration => eyebrowHoldDuration;
        public IReadOnlyList<PixelStep> MoustacheTwitch =>
            moustacheTwitch ?? Array.Empty<PixelStep>();
    }
}
