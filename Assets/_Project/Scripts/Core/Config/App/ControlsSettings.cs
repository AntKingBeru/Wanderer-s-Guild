// Config section for Input: its values are the ControlsSettings asset in Data/Config/App, edited in the Game Config window.
using System;
using System.Linq;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UIElements;
using UnityEngine.InputSystem;

namespace WanderersGuild
{
    public class ControlsSettings : ConfigSection
    {
        [Tooltip("The Options › Controls list, top to bottom.")]
        [SerializeField] private ControlEntry[] entries = Array.Empty<ControlEntry>();

        public IReadOnlyList<ControlEntry> Entries => entries ?? Array.Empty<ControlEntry>();

        // The entries on one tutorial controls card, in list order (blank labels skipped).
        public void EntriesIn(ControlGroup group, List<ControlEntry> into)
        {
            into.Clear();
            into.AddRange(Entries.Where(entry => entry.Group == group && !string.IsNullOrWhiteSpace(entry.Label)));
        }
    }
}
