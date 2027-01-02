// Config section for Attention Markers: its values are the AttentionMarkerSettings asset in Data/Config/World, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class AttentionMarkerSettings : ConfigSection
    {
        [Tooltip("The bobbing mark above the reception desk / office while something waits there, drawn 1 sprite pixel = " +
                 "1 UI pixel. Empty = an outlined accent \"!\".")]
        [SerializeField] private Sprite icon;

        [Tooltip("Gap between the object's top and the mark's bottom at its lowest point (UI pixels).")]
        [SerializeField, Min(0f)] private float gapPixels = 3f;

        [Tooltip("How high the mark bobs (whole UI pixels; 0 = still).")]
        [SerializeField, Range(0, 6)] private int bobPixels = 2;

        [Tooltip("Seconds for one bob up and down (real time).")]
        [SerializeField, Min(0.1f)] private float bobPeriod = 1.2f;

        public Sprite Icon => icon;
        public float GapPixels => gapPixels;
        public int BobPixels => bobPixels;
        public float BobPeriod => Mathf.Max(0.1f, bobPeriod);
    }
}
