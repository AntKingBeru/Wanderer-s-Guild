// Config section for Audio: its values are the AudioMixerSettings asset in Data/Config/App, edited in the Game Config window.
using UnityEngine;
using UnityEngine.Audio;

namespace WanderersGuild
{
    public class AudioMixerSettings : ConfigSection
    {
        [Tooltip("MainMixer with Master › Music, SFX, Character groups.")]
        [SerializeField] private AudioMixer mixer;

        [Tooltip("Exposed volume parameter names (must match the mixer exactly).")]
        [SerializeField] private string masterParameter = "MasterVolume";
        [SerializeField] private string musicParameter = "MusicVolume";
        [SerializeField] private string sfxParameter = "SfxVolume";
        [SerializeField] private string characterParameter = "CharacterVolume";

        public AudioMixer Mixer => mixer;

        public string ParameterFor(AudioChannel channel) => channel switch
        {
            AudioChannel.Master => masterParameter,
            AudioChannel.Music => musicParameter,
            AudioChannel.Sfx => sfxParameter,
            AudioChannel.Character => characterParameter,
            _ => masterParameter
        };
    }
}
