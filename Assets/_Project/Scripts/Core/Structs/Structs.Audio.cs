// Structs for the Audio system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Audio
    // Maps a MusicTrackId to its clip, a per-track loudness balance, and whether it loops.
    [Serializable]
    public struct MusicTrackEntry
    {
        [SerializeField] private MusicTrackId id;
        [Tooltip("Leave empty until the track exists; the game stays silent for this id.")]
        [SerializeField] private AudioClip clip;
        [Tooltip("Per-track loudness balance (0–1), applied before the mixer.")]
        [SerializeField, Range(0f, 1f)] private float volume;
        [Tooltip("Play the clip once instead of looping (e.g. the splash).")]
        [SerializeField] private bool playOnce; // NOTE: false = loop, so entries saved before this field existed keep looping.

        public MusicTrackEntry(MusicTrackId id, float volume, bool playOnce = false)
        {
            this.id = id;
            clip = null;
            this.volume = volume;
            this.playOnce = playOnce;
        }

        public MusicTrackId Id => id;
        public AudioClip Clip => clip;
        public float Volume => volume;
        public bool PlayOnce => playOnce;
    }
    
    // A UI sound: an optional clip plus its playback volume. A missing clip simply plays nothing.
    [Serializable]
    public struct UISoundClip
    {
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume;

        public UISoundClip(float volume)
        {
            clip = null;
            this.volume = volume;
        }

        public AudioClip Clip => clip;
        public float Volume => volume;
    }
    #endregion
}
