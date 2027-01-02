// Config section for World: its values are the WorldViewSettings asset in Data/Config/World, edited in the Game Config window.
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
    public class WorldViewSettings : ConfigSection
    {
        [Tooltip("REFERENCE size in UI pixels (320×180 at 16:9): the height sets the framing. The live texture follows the " +
                 "canvas, so any aspect shows the same pixel size — wider screens just see more.")]
        [SerializeField] private Vector2Int renderSize = new(320, 180);

        [Tooltip("World pixels per UI pixel. 1 = as chunky as the UI; 2 = half-size world pixels (finer adventurers and " +
                 "edges). The framing (FOV) stays the same at any value.")]
        [SerializeField, Range(1, 4)] private int renderScale = 2;

        // The reference texture size (UI reference × Render Scale).
        public Vector2Int RenderSize => new(Mathf.Max(16, renderSize.x) * RenderScale, Mathf.Max(16, renderSize.y) * RenderScale);

        // Texture height that gives the reference framing and pixel size (scaled with the texture).
        public int ReferenceHeight => RenderSize.y;

        public int RenderScale => Mathf.Clamp(renderScale, 1, 4);
    }
}
