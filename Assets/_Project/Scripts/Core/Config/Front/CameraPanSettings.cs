// Config section for Main Menu: its values are the CameraPanSettings asset in Data/Config/Front, edited in the Game Config window.
using DG.Tweening;
using UnityEngine;

namespace WanderersGuild
{
    public class CameraPanSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float duration = 2.5f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        public float Duration => duration;
        public Ease Ease => ease;
    }
}
