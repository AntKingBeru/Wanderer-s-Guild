// Config section for Tweening: its values are the TweeningSettings asset in Data/Config/App, edited in the Game Config window.
using DG.Tweening;
using UnityEngine;

namespace WanderersGuild
{
    public class TweeningSettings : ConfigSection
    {
        [SerializeField] private bool useSafeMode = true;
        [SerializeField] private LogBehaviour logBehaviour = LogBehaviour.ErrorsOnly;
        [SerializeField, Min(1)] private int tweenersCapacity = 200;
        [SerializeField, Min(1)] private int sequencesCapacity = 50;

        public bool UseSafeMode => useSafeMode;
        public LogBehaviour LogBehaviour => logBehaviour;
        public int TweenersCapacity => tweenersCapacity;
        public int SequencesCapacity => sequencesCapacity;
    }
}
