// Config section for Quests: its values are the QuestPanelSettings asset in Data/Config/Quests, edited in the Game Config window.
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
    public class QuestPanelSettings : ConfigSection
    {
        [Tooltip("12×12 icon per quest category, shown on pinned notes (2× size). Missing icons show the category's first two letters.")]
        [SerializeField] private QuestCategoryIcons categoryIcons;

        [Tooltip("Lifting a note: time, and the scale it grows from.")]
        [SerializeField, Min(0f)] private float liftDuration = 0.15f;
        [SerializeField, Range(0.3f, 1f)] private float liftStartScale = 0.7f;

        [Tooltip("How long a quest-result toast stays fully visible (fades use GameConfig › Save Game › Toast Fade Duration).")]
        [SerializeField, Min(0.5f)] private float resultToastHold = 2.5f;

        public QuestCategoryIcons CategoryIcons => categoryIcons;
        public float LiftDuration => liftDuration;
        public float LiftStartScale => liftStartScale;
        public float ResultToastHold => resultToastHold;
    }
}
