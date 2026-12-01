// Builders for the studio forms — page, titled sections, captions, labeled text / enum / sprite fields — and value setters
// that don't raise change events (used when a draft is shown).
using System;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public static class StudioForm
    {
        // NOTE: Unity's class names for a field's label and input box.
        private const string LabelClass = "unity-base-field__label";
        private const string InputClass = "unity-base-field__input";

        public static VisualElement Page()
        {
            VisualElement page = new();
            var padding = DataStudioConfig.FormPadding;
            page.style.paddingLeft = padding;
            page.style.paddingRight = padding;
            page.style.paddingTop = padding;
            page.style.paddingBottom = padding;
            return page;
        }

        public static Foldout Section(string title, params VisualElement[] children)
        {
            Foldout section = new()
            {
                text = title, value = true,
                style =
                {
                    marginBottom = 6
                }
            };
            foreach (var child in children)
                section.Add(child);
            return section;
        }

        // A small heading inside a section.
        public static Label Caption(string text)
        {
            Label caption = new(text)
            {
                style =
                {
                    marginTop = 4,
                    marginLeft = 3,
                    whiteSpace = WhiteSpace.Normal
                }
            };
            return caption;
        }

        // A faint, wrapping line the window fills in (e.g. "Base class — …").
        public static Label Note()
        {
            Label note = new()
            {
                style =
                {
                    marginTop = 4,
                    marginLeft = 3,
                    whiteSpace = WhiteSpace.Normal,
                    color = DataStudioConfig.FaintText
                }
            };
            return note;
        }

        public static TextField TextInput(string label, bool multiline, Action<string> onChanged)
        {
            TextField field = new(label) { multiline = multiline };
            AlignLabel(field);
            if (multiline)
            {
                field.style.whiteSpace = WhiteSpace.Normal;
                var input = field.Q(className: InputClass);
                if (input != null)
                {
                    input.style.whiteSpace = WhiteSpace.Normal;
                    input.style.minHeight = DataStudioConfig.DescriptionHeight;
                }
            }
            field.RegisterValueChangedCallback(evt => onChanged(evt.newValue ?? string.Empty));
            return field;
        }

        public static EnumField Choice<TEnum>(string label, TEnum initial, Action<TEnum> onChanged) where TEnum : struct, Enum
        {
            EnumField field = new(label, initial);
            AlignLabel(field);
            field.RegisterValueChangedCallback(evt =>
            {
                if (evt.newValue is TEnum value)
                    onChanged(value);
            });
            return field;
        }

        public static ObjectField SpriteField(string label, Action<Sprite> onChanged)
        {
            ObjectField field = new(label) { objectType = typeof(Sprite), allowSceneObjects = false };
            AlignLabel(field);
            field.RegisterValueChangedCallback(evt => onChanged(evt.newValue as Sprite));
            return field;
        }

        public static void Set<TValue>(BaseField<TValue> field, TValue value)
        {
            if (!EqualityComparer<TValue>.Default.Equals(field.value, value))
                field.SetValueWithoutNotify(value);
        }

        public static void SetSprite(ObjectField field, Sprite sprite)
        {
            if (field.value != sprite)
                field.SetValueWithoutNotify(sprite);
        }

        public static void SetChoice(EnumField field, Enum value)
        {
            if (!Equals(field.value, value))
                field.SetValueWithoutNotify(value);
        }

        // Gives a field's label the form's fixed width, so every field's input starts at the same x.
        public static void AlignLabel(VisualElement field)
        {
            var label = field.Q<Label>(className: LabelClass);
            if (label == null)
                return;
            label.style.minWidth = DataStudioConfig.FieldLabelWidth;
            label.style.width = DataStudioConfig.FieldLabelWidth;
        }
    }
}