// Structs for the Text Limits system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Text Limits
    // A text box measured in characters of the monospace pixel font: the text element's width, how many lines it shows, and
    // the font size it's drawn at (12px unless set).
    public readonly struct TextBox
    {
        public TextBox(string label, float width, int maxLines, float fontSize = TextLimits.BaseFontSize)
        {
            Label = label;
            Width = width;
            MaxLines = Mathf.Max(1, maxLines);
            FontSize = fontSize > 0f ? fontSize : TextLimits.BaseFontSize;
        }

        public string Label { get; }

        // NOTE: The OutlinedText element's width in UI px, its gutter included (what the USS sizes).
        public float Width { get; }
        public int MaxLines { get; }
        public float FontSize { get; }
        public int CharsPerLine => TextFit.CharsPerLine(Width, FontSize);

        // NOTE: The USS max-height that shows MaxLines lines at this font size.
        public float Height => MaxLines * TextFit.LineHeightAt(FontSize);

        // NOTE: One-line boxes never wrap (they clip), so they compare the longest line in characters; the others count
        // wrapped lines. used is in those same units.
        public bool Fits(string text, out int used)
        {
            if (MaxLines == 1)
            {
                used = TextFit.LongestLine(text);
                return used <= CharsPerLine;
            }

            used = TextFit.CountLines(text, CharsPerLine);
            return used <= MaxLines;
        }

        public string Usage(int used) =>
            MaxLines == 1 ? $"{used}/{CharsPerLine} characters" : $"{used}/{MaxLines} lines of {CharsPerLine} characters";
    }
    #endregion
}
