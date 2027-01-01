// Structs for the Credits system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Credits
    // One credits block: a heading (e.g. "Programming") and the names listed under it.
    [Serializable]
    public struct CreditsSection
    {
        [SerializeField] private string heading;
        [SerializeField] private string[] names;

        public string Heading => heading;

        // Never null, even for a section created with no names.
        public IReadOnlyList<string> Names => names ?? Array.Empty<string>();
    }
    #endregion
}
