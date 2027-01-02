// Config section for Navigation: its values are the NavigationSettings asset in Data/Config/World, edited in the Game Config window.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public class NavigationSettings : ConfigSection
    {
        [Tooltip("Extra path cost for stepping onto a cell near a wall, another room or item: element 0 = touching, element 1 " +
                 "= one cell further, … Keeps avatars off the walls. Empty = no preference.")]
        [SerializeField] private float[] clearanceCosts = { 0.8f, 0.3f };

        [Tooltip("Straighten paths: skip waypoints while the straight line stays clear of walls and items.")]
        [SerializeField] private bool smoothPaths = true;

        public IReadOnlyList<float> ClearanceCosts => clearanceCosts ?? Array.Empty<float>();
        public bool SmoothPaths => smoothPaths;
    }
}
