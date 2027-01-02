// Config section for Quests: its values are the QuestClipboardSettings asset in Data/Config/Quests, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class QuestClipboardSettings : ConfigSection
    {
        [Tooltip("Slide up/down time and distance (UI pixels it starts below its resting place).")]
        [SerializeField, Min(0f)] private float slideDuration = 0.3f;
        [SerializeField, Min(0f)] private float slideDistance = 180f;

        [Tooltip("POSTED stamp: land time, starting scale, and how long it stays before the clipboard slides away.")]
        [SerializeField, Min(0f)] private float stampDuration = 0.15f;
        [SerializeField, Min(1f)] private float stampStartScale = 1.6f;
        [SerializeField, Min(0f)] private float stampHold = 0.45f;

        public float SlideDuration => slideDuration;
        public float SlideDistance => slideDistance;
        public float StampDuration => stampDuration;
        public float StampStartScale => stampStartScale;
        public float StampHold => stampHold;
    }
}
