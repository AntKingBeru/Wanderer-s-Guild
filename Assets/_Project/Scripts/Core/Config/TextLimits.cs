// Moved out of GameConfig.cs with the config split (Text Limits) — unchanged.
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
    // NOTE: Constants, not inspector values: they mirror the font and the USS box sizes, so the editor's text validator and the
    // studios read them without a scene. When a box's USS size changes, change its width here (each comment names the rule).
    public static class TextLimits
    {
        // monogram-extended at 12px (BaseFontSize): every character advances 4.5 UI px, a line is 9.49 UI px tall (× lines = a
        // box's USS max-height), and every OutlinedText adds a 2px gutter on each side. Other sizes scale both (8px: 3 / 6.33).
        public const float BaseFontSize = 12f;
        public const float SmallFontSize = 8f;
        public const float CharAdvance = 4.5f;
        public const float LineHeight = 9.49f;
        public const float Gutter = 4f;

        // Request card (the request UI remodel; previewed in the Requests Studio): name 12 characters at 12px; description 4
        // lines of 24 at 8px; "Category · Origin" 28 characters at 8px (the longest pair, "Investigation · Organization").
        // NOTE: The current board and lifted note (149px at 12px) are wider, so anything within these limits fits there too.
        public static readonly TextBox RequestTitle = new("Name", 59f, 1);
        public static readonly TextBox RequestObjective = new("Description", 77f, 4, SmallFontSize);
        public static readonly TextBox RequestMeta = new("Category · origin", 89f, 1, SmallFontSize);

        // Class and species names: 10 and 8 characters, spaces included (Class / Species Studio, Validate Text Lengths).
        // NOTE: No UI box yet — sized for 12px like the request name. When their UI exists, set these to its box widths (or
        // pass its font size).
        public static readonly TextBox ClassName = new("Class name", 50f, 1);
        public static readonly TextBox SpeciesName = new("Species name", 50f, 1);
        public static readonly TextBox EquipmentName = new("Equipment name", 80f, 1);

        // Lifted note's party column (QuestBoard.uss › .note-col--party, 119px): "Name · Lv 12".
        public static readonly TextBox NoteMember = new("Quest note member line", 119f, 1);
    }
}
