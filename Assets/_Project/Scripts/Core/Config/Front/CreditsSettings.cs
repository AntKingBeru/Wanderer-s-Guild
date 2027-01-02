// Config section for Main Menu: its values are the CreditsSettings asset in Data/Config/Front, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class CreditsSettings : ConfigSection
    {
        [Tooltip("UI pixels scrolled per Up/Down press.")]
        [SerializeField, Min(1f)] private float keyScrollStep = 12f;

        [Tooltip("UI pixels scrolled per mouse-wheel notch.")]
        [SerializeField, Min(1f)] private float wheelScrollStep = 12f;

        public float KeyScrollStep => keyScrollStep;
        public float WheelScrollStep => wheelScrollStep;
    }
}
