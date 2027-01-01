// Structs for the Bootstrap system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Bootstrap
    // One studio splash slide: what to show and its fade timings (seconds), unscaled).
    [Serializable]
    public struct SplashSlide
    {
        [Tooltip("Logo to display. Leave empty to show the placeholder text instead.")]
        [SerializeField] private Sprite logo;
        [SerializeField] private string placeholderText;
        [SerializeField, Min(0f)] private float delayBefore;
        [SerializeField, Min(0f)] private float fadeInDuration;
        [SerializeField, Min(0f)] private float holdDuration;
        [SerializeField, Min(0f)] private float fadeOutDuration;
        
        public SplashSlide(string placeholderText, float delayBefore, float fadeInDuration, float holdDuration, float fadeOutDuration)
        {
            logo = null;
            this.placeholderText = placeholderText;
            this.delayBefore = delayBefore;
            this.fadeInDuration = fadeInDuration;
            this.holdDuration = holdDuration;
            this.fadeOutDuration = fadeOutDuration;
        }

        public Sprite Logo => logo;
        public string PlaceholderText => placeholderText;
        public float DelayBefore => delayBefore;
        public float FadeInDuration => fadeInDuration;
        public float HoldDuration => holdDuration;
        public float FadeOutDuration => fadeOutDuration;
    }
    #endregion
}
