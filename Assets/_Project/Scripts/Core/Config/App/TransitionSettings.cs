// Config section for Transitions: its values are the TransitionSettings asset in Data/Config/App, edited in the Game Config window.
using DG.Tweening;
using UnityEngine;

namespace WanderersGuild
{
    public class TransitionSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float fadeOutDuration = 0.5f;
        [SerializeField, Min(0f)] private float fadeInDuration = 0.75f;
        [SerializeField] private Ease fadeEase = Ease.InOutSine;

        public float FadeOutDuration => fadeOutDuration;
        public float FadeInDuration => fadeInDuration;
        public Ease FadeEase => fadeEase;
    }
}
