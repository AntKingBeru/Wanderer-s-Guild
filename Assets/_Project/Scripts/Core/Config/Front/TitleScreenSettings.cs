// Config section for Main Menu: its values are the TitleScreenSettings asset in Data/Config/Front, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class TitleScreenSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float promptFadeOutDuration = 0.4f;

        public float PromptFadeOutDuration => promptFadeOutDuration;
    }
}
