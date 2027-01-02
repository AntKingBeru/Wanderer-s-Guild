// Config section for Log Book: its values are the LogBookSettings asset in Data/Config/LogBook, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class LogBookSettings : ConfigSection
    {
        [Tooltip("In-game days an entry stays in the office log book.")]
        [SerializeField, Min(1)] private int retentionDays = 60;

        [Tooltip("Safety cap: past this many entries, the oldest are dropped even if they're recent.")]
        [SerializeField, Min(50)] private int maxEntries = 1500;

        public int RetentionDays => Mathf.Max(1, retentionDays);
        public int MaxEntries => Mathf.Max(50, maxEntries);
    }
}
