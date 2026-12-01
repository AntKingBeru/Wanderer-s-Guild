// Shared dressing for editor fields drawn as card text (font, ink, no chrome, caret colors), plus the fixed-size text field
// used for the name and description. Dropdowns and the reward number are CardDropdown and CardNumber.
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public static class CardFieldStyle
    {
        // NOTE: Unity's class name for a field's input box.
        public const string InputClass = "unity-base-field__input";

        // NOTE: The RequestStudio.uss class that sets the caret and selection colors.
        private const string CaretClass = "request-card-field";

        private static StyleSheet _sheet;
        private static bool _sheetSearched;

        // Fixed width (the box minus its gutter — the line adds that) and height (lines × line height); wraps only when
        // multi-line, so the preview breaks lines exactly where TextFit counts them (centring doesn't move the breaks).
        public static VisualElement TextInput(TextField field, TextBox box, CardScaler scaler)
        {
            var input = field.Q(className: InputClass) ?? field;
            var multiLine = box.MaxLines > 1;
            Dress(field, input, input.Q<TextElement>(), box.FontSize, multiLine ? WhiteSpace.Normal : WhiteSpace.NoWrap,
                  multiLine ? RequestStudioConfig.MultiLineTextAlign : RequestStudioConfig.SingleLineTextAlign, scaler);
            Caret(field);
            input.style.overflow = Overflow.Hidden;
            scaler.Add(zoom =>
            {
                field.style.width = (box.Width - TextLimits.Gutter) * zoom;
                field.style.height = box.Height * zoom;
            });
            return input;
        }

        // NOTE: Editor styles set color, font, sizes and alignment on the input box and its text directly (no inheritance),
        // so each part is overridden inline.
        public static void Dress(VisualElement field, VisualElement input, VisualElement text, float fontSize, WhiteSpace wrap,
                                 TextAnchor align, CardScaler scaler)
        {
            field.style.flexGrow = 0;
            field.style.flexShrink = 0;
            foreach (var part in new[] { field, input, text })
            {
                if (part == null)
                    continue;

                CardStyle.Bare(part);
                part.style.whiteSpace = wrap;
                part.style.unityTextAlign = align;
                CardStyle.Ink(part, fontSize, RequestStudioConfig.Ink, scaler);
            }
        }

        // Ink-colored caret and selection via RequestStudio.uss (custom properties have no inline C# API).
        public static void Caret(VisualElement field)
        {
            var sheet = Sheet;
            if (sheet && !field.styleSheets.Contains(sheet))
                field.styleSheets.Add(sheet);
            field.AddToClassList(CaretClass);
        }

        // NOTE: Found by file name (not path), once per domain; missing → the editor's caret colors, with one warning.
        private static StyleSheet Sheet
        {
            get
            {
                if (_sheetSearched)
                    return _sheet;

                _sheetSearched = true;
                foreach (var guid in AssetDatabase.FindAssets($"{RequestStudioConfig.StyleSheetName} t:StyleSheet"))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (Path.GetFileNameWithoutExtension(path) != RequestStudioConfig.StyleSheetName)
                        continue;

                    _sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(path);
                    break;
                }

                if (!_sheet)
                    Debug.LogWarning($"[Requests Studio] No {RequestStudioConfig.StyleSheetName}.uss found — the card uses the editor's caret colours.");
                return _sheet;
            }
        }
    }
}