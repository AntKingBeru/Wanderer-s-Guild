// Structs for the Lighting system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Lighting
    // The sun's look at one moment of the day (from DayNightCycle).
    public readonly struct SunState
    {
        public SunState(Quaternion rotation, Color color, float intensity, Color ambient, float daylight)
        {
            Rotation = rotation;
            Color = color;
            Intensity = intensity;
            Ambient = ambient;
            Daylight = daylight;
        }

        public Quaternion Rotation { get; }
        public Color Color { get; }
        public float Intensity { get; }
        public Color Ambient { get; }

        // 0 = deepest night … 1 = brightest noon (for interior lights later).
        public float Daylight { get; }
    }
    #endregion
}
