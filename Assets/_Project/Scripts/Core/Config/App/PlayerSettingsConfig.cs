// Config section for Settings: its values are the PlayerSettingsConfig asset in Data/Config/App, edited in the Game Config window.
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
    // NOTE: "Player settings" = the player's own Options choices (not Unity's PlayerSettings).
    public class PlayerSettingsConfig : ConfigSection
    {
        [Tooltip("Settings file name inside Application.persistentDataPath.")]
        [SerializeField] private string fileName = "settings.json";

        [Tooltip("Volume sliders move in steps of this many percent.")]
        [SerializeField, Range(1, 25)] private int volumeStep = 5;

        [SerializeField, Range(0, 100)] private int defaultMasterVolume = 100;
        [SerializeField, Range(0, 100)] private int defaultMusicVolume = 80;
        [SerializeField, Range(0, 100)] private int defaultSfxVolume = 80;
        [SerializeField, Range(0, 100)] private int defaultCharacterVolume = 80;

        [Tooltip("Keep the audio playing while the game isn't focused (only matters while it keeps running — Run Unfocused).")]
        [SerializeField] private bool defaultPlayInBackground = true;

        public string FileName => fileName;
        public int VolumeStep => volumeStep;
        public bool DefaultPlayInBackground => defaultPlayInBackground;

        public int DefaultVolume(AudioChannel channel) => channel switch
        {
            AudioChannel.Master => defaultMasterVolume,
            AudioChannel.Music => defaultMusicVolume,
            AudioChannel.Sfx => defaultSfxVolume,
            AudioChannel.Character => defaultCharacterVolume,
            _ => 100
        };
    }
}
