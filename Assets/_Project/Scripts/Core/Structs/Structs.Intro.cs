// Structs for the Intro system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Intro
    // One cutscene slide: an image (or a placeholder color until art exists) and its narration line(s).
    [Serializable]
    public struct CutsceneSlide
    {
        [Tooltip("320×180 pixel-art image. Leave empty to show the placeholder colour.")]
        [SerializeField] private Sprite image;
        [SerializeField] private Color placeholderColor;

        [Tooltip("Plain text — press Enter in this field for a line break. Rich-text tags or a stray '<' would break the typewriter.")]
        [SerializeField, TextArea(3, 10)] private string text;

        public Sprite Image => image;
        public Color PlaceholderColor => placeholderColor;

        // NOTE: Pasted text may carry Windows line endings; the typewriter counts characters, so they become '\n'.
        public string Text => string.IsNullOrEmpty(text) ? string.Empty : text.Replace("\r\n", "\n").Replace('\r', '\n');
    }
    #endregion
}
