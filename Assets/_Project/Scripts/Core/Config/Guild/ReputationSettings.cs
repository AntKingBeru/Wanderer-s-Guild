// Config section for Guild: its values are the ReputationSettings asset in Data/Config/Guild, edited in the Game Config window.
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
    public class ReputationSettings : ConfigSection
    {
        [SerializeField] private int minimum = -100;
        [SerializeField] private int maximum = 100;
        [SerializeField] private int starting;

        [Tooltip("Each level's lowest value (inclusive), worst → best. The worst level should start at Minimum.")]
        [SerializeField] private ReputationLevelDefinition[] levels =
        {
            new(ReputationLevel.Despised, -100, new Color32(176, 40, 40, 255)),
            new(ReputationLevel.Distrusted, -59, new Color32(224, 128, 56, 255)),
            new(ReputationLevel.Neutral, -19, new Color32(200, 196, 184, 255)),
            new(ReputationLevel.Respected, 20, new Color32(96, 184, 88, 255)),
            new(ReputationLevel.Renowned, 60, new Color32(232, 200, 72, 255))
        };

        public int Minimum => Mathf.Min(minimum, maximum);
        public int Maximum => Mathf.Max(minimum, maximum);
        public int Starting => Mathf.Clamp(starting, Minimum, Maximum);

        // The best level whose minimum the value reaches (the worst level if none).
        public ReputationLevel LevelOf(int value)
        {
            if (levels == null || levels.Length == 0)
                return ReputationLevel.Neutral;

            var best = levels[0];
            foreach (var definition in levels)
            {
                if (value >= definition.MinimumValue && definition.MinimumValue >= best.MinimumValue)
                    best = definition;
            }
            return best.Level;
        }

        public Color ColorOf(ReputationLevel level)
        {
            if (levels != null)
            {
                foreach (var definition in levels)
                {
                    if (definition.Level == level)
                        return definition.Color;
                }
            }
            return Color.white;
        }
    }
}
