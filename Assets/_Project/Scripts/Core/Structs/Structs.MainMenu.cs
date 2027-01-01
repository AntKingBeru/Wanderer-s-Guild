// Structs for the MainMenu system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region MainMenu
    // One frame of a pixel-step animation: a whole-pixel offset from rest, shown for a duration (seconds).
    [Serializable]
    public struct PixelStep
    {
        [SerializeField] private Vector2Int offset;
        [SerializeField, Min(0.01f)] private float duration;

        public PixelStep(Vector2Int offset, float duration)
        {
            this.offset = offset;
            this.duration = duration;
        }

        public Vector2Int Offset => offset;
        public float Duration => duration;
    }
    #endregion
}
