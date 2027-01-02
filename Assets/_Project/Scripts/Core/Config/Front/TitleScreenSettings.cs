// Config section for Main Menu: its values are the TitleScreenSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class TitleScreenSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float promptFadeOutDuration = 0.4f;

        public float PromptFadeOutDuration => promptFadeOutDuration;
    }
}
