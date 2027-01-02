// Config section for Main Menu: its values are the MenuEntranceSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class MenuEntranceSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float logoDuration = 0.6f;

        [Tooltip("UI pixels the logo settles down from.")]
        [SerializeField, Min(0f)] private float logoDrop = 6f;
        [SerializeField] private Ease logoEase = Ease.OutCubic;

        [Tooltip("Pause after the logo before the first column item starts.")]
        [SerializeField, Min(0f)] private float delayBeforeItems = 0.1f;

        [Tooltip("UI pixels each column item slides in from (from the left).")]
        [SerializeField, Min(0f)] private float itemSlide = 24f;
        [SerializeField, Min(0f)] private float itemDuration = 0.35f;
        [SerializeField, Min(0f)] private float itemStagger = 0.06f;
        [SerializeField] private Ease itemEase = Ease.OutCubic;

        public float LogoDuration => logoDuration;
        public float LogoDrop => logoDrop;
        public Ease LogoEase => logoEase;
        public float DelayBeforeItems => delayBeforeItems;
        public float ItemSlide => itemSlide;
        public float ItemDuration => itemDuration;
        public float ItemStagger => itemStagger;
        public Ease ItemEase => itemEase;
    }
}
