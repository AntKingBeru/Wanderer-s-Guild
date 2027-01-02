// Config section for Quests: its values are the ApplicationSettings asset in Data/Config/Quests, edited in the Game Config window.
using UnityEngine;

namespace WanderersGuild
{
    public class ApplicationSettings : ConfigSection
    {
        [Tooltip("In-game hours a declined adventurer must wait before applying to the same quest again (other quests: next sign-up).")]
        [SerializeField, Range(0, 168)] private int reapplyCooldownHours = 24;

        public long ReapplyCooldownMinutes => (long)reapplyCooldownHours * GameCalendar.MinutesPerHour;
    }
}
