// Config section for UI: its values are the UIScaleSettings asset in Data/Config/App, edited in the Game Config window.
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
    public class UIScaleSettings : ConfigSection
    {
        [Tooltip("Base pixel resolution of all UI art. Panels scale by the largest whole number that fits the screen.")]
        [SerializeField] private Vector2Int referenceResolution = new(320, 180);

        [Tooltip("Panel Settings that render pixel-art UI. Each must use Scale Mode: Constant Pixel Size.")]
        [SerializeField] private PanelSettings[] pixelPanels = Array.Empty<PanelSettings>();

        public Vector2Int ReferenceResolution => referenceResolution;
        public PanelSettings[] PixelPanels => pixelPanels;
    }
}
