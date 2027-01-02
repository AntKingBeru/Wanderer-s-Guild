// Config section for Saving: its values are the SaveGameSettings asset in Data/Config/App, edited in the Game Config window.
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
    public class SaveGameSettings : ConfigSection
    {
        [Tooltip("Save automatically at the start of every in-game day.")]
        [SerializeField] private bool autosaveAtDayStart = true;

        [Tooltip("Save when the game closes (also when Play Mode stops in the Editor).")]
        [SerializeField] private bool saveOnQuit = true;

        [Tooltip("The game camera is rendered at this size, then box-averaged down to the slot thumbnail size.")]
        [SerializeField] private Vector2Int thumbnailRenderSize = new(320, 180);

        [Tooltip("Fade in/out time of the save toast.")]
        [SerializeField, Min(0f)] private float toastFadeDuration = 0.25f;

        [Tooltip("How long \"Saved\" stays up before fading.")]
        [SerializeField, Min(0f)] private float savedToastDuration = 1.5f;

        [Tooltip("How long \"Save failed\" stays up before fading.")]
        [SerializeField, Min(0f)] private float failedToastDuration = 3f;

        public bool AutosaveAtDayStart => autosaveAtDayStart;
        public bool SaveOnQuit => saveOnQuit;
        public Vector2Int ThumbnailRenderSize => thumbnailRenderSize;
        public float ToastFadeDuration => toastFadeDuration;
        public float SavedToastDuration => savedToastDuration;
        public float FailedToastDuration => failedToastDuration;
    }
}
