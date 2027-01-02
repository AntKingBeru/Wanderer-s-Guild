// Config section for Audio: its values are the UISoundSettings asset in Data/Config/App, edited in the Game Config window.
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
    public class UISoundSettings : ConfigSection
    {
        [Tooltip("Mixer group UI sounds play through (MainMixer › SFX).")]
        [SerializeField] private AudioMixerGroup outputGroup;

        [SerializeField] private UISoundClip hover = new(1f);
        [SerializeField] private UISoundClip click = new(1f);
        [SerializeField] private UISoundClip panelOpen = new(1f);
        [SerializeField] private UISoundClip panelClose = new(1f);

        [Tooltip("Minimum seconds between hover sounds, so sweeping the mouse doesn't machine-gun them.")]
        [SerializeField, Min(0f)] private float hoverCooldown = 0.04f;

        public AudioMixerGroup OutputGroup => outputGroup;
        public UISoundClip Hover => hover;
        public UISoundClip Click => click;
        public UISoundClip PanelOpen => panelOpen;
        public UISoundClip PanelClose => panelClose;
        public float HoverCooldown => hoverCooldown;
    }
}
