// Config section for Parties: its values are the PartySettings asset in Data/Config/Adventurers, edited in the Game Config window.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public class PartySettings : ConfigSection
    {
        [Tooltip("Successes the same group (none in a party) needs together to form a party.")]
        [SerializeField, Min(1)] private int formationSuccesses = 2;
        [SerializeField, Min(2)] private int minimumSize = 2;

        [Tooltip("Power bonus per success together after forming, capped below.")]
        [SerializeField, Range(0f, 0.2f)] private float teamworkPerSuccess = 0.02f;
        [SerializeField, Range(0f, 1f)] private float teamworkCap = 0.10f;

        [Tooltip("Failures in a row that break a party up.")]
        [SerializeField, Min(1)] private int disbandAfterFailures = 2;

        [Tooltip("Party names are 'The <adjective> <noun>'.")]
        [SerializeField] private string[] nameAdjectives = { "Iron", "Silver", "Crimson", "Wandering", "Golden", "Ashen", "Swift", "Stout", "Merry", "Grim" };
        [SerializeField] private string[] nameNouns = { "Wolves", "Lanterns", "Blades", "Ravens", "Oaks", "Foxes", "Shields", "Stags", "Embers", "Badgers" };

        public int FormationSuccesses => formationSuccesses;
        public int MinimumSize => minimumSize;
        public int DisbandAfterFailures => disbandAfterFailures;
        public IReadOnlyList<string> NameAdjectives => nameAdjectives ?? Array.Empty<string>();
        public IReadOnlyList<string> NameNouns => nameNouns ?? Array.Empty<string>();

        public float Teamwork(int sharedSuccesses) => Mathf.Min(teamworkCap, teamworkPerSuccess * Mathf.Max(0, sharedSuccesses));
    }
}
