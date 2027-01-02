// Config section for Main Menu: its values are the PanelTransitionSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class PanelTransitionSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float openDuration = 0.25f;
        [SerializeField, Min(0f)] private float closeDuration = 0.18f;

        [Tooltip("UI pixels the panel window rises from while opening (and sinks by while closing).")]
        [SerializeField, Min(0f)] private float windowSlide = 8f;
        [SerializeField] private Ease openEase = Ease.OutCubic;
        [SerializeField] private Ease closeEase = Ease.InCubic;

        [Tooltip("How long the menu column and logo take to fade away when a menu-hiding panel opens.")]
        [SerializeField, Min(0f)] private float menuHideDuration = 0.2f;
        [SerializeField] private Ease menuHideEase = Ease.InCubic;

        [Tooltip("Speed of the menu's return animation after a panel closes (1 = the original entrance speed).")]
        [SerializeField, Min(0.1f)] private float menuReturnSpeed = 2f;

        public float OpenDuration => openDuration;
        public float CloseDuration => closeDuration;
        public float WindowSlide => windowSlide;
        public Ease OpenEase => openEase;
        public Ease CloseEase => closeEase;
        public float MenuHideDuration => menuHideDuration;
        public Ease MenuHideEase => menuHideEase;
        public float MenuReturnSpeed => menuReturnSpeed;
    }
}
