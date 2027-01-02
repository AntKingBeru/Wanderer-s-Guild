// Config section for Bootstrap: its values are the SplashSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class SplashSettings : ConfigSection
    {
        [Tooltip("Match this to Player Settings > Splash Image background for a seamless hand-off.")]
        [SerializeField] private Color backgroundColor = Color.black;

        [SerializeField] private SplashSlide[] slides =
        {
            new("Kobold Brigade", 0.5f, 1f, 1.5f, 1f)
        };

        public Color BackgroundColor => backgroundColor;
        public SplashSlide[] Slides => slides;
    }
}
