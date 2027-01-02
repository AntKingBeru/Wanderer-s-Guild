// Config section for Main Menu: its values are the MenuButtonSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class MenuButtonSettings : ConfigSection
    {
        [Tooltip("Scale while selected (hover or keyboard focus). 1.08 = 8% larger.")]
        [SerializeField, Min(1f)] private float popScale = 1.08f;
        [SerializeField, Min(0f)] private float popDuration = 0.12f;
        [SerializeField] private Ease popEase = Ease.OutBack;

        [Tooltip("Return-to-normal timing when the button loses selection.")]
        [SerializeField, Min(0f)] private float settleDuration = 0.1f;
        [SerializeField] private Ease settleEase = Ease.OutQuad;

        public float PopScale => popScale;
        public float PopDuration => popDuration;
        public Ease PopEase => popEase;
        public float SettleDuration => settleDuration;
        public Ease SettleEase => settleEase;
    }
}
