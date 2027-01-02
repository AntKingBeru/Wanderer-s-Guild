// Config section for Main Menu: its values are the CameraPanSettings asset in Data/Config/Front, edited in the Game Config window.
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
    public class CameraPanSettings : ConfigSection
    {
        [SerializeField, Min(0f)] private float duration = 2.5f;
        [SerializeField] private Ease ease = Ease.InOutSine;

        public float Duration => duration;
        public Ease Ease => ease;
    }
}
