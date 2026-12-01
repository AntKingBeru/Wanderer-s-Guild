// Shows where the card can be edited: a resting tint (dropdowns, or empty text fields), stronger while hovered or focused.
using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class EditableTint
    {
        private readonly VisualElement _painted;
        private readonly Color _rest;
        private readonly Func<bool> _isEmpty;
        private bool _hovered;
        private bool _focused;
        
        public EditableTint(VisualElement field, VisualElement painted, Color rest, Func<bool> isEmpty = null)
        {
            _painted = painted;
            _rest = rest;
            _isEmpty = isEmpty;

            field.RegisterCallback<PointerEnterEvent>(_ => { _hovered = true; Refresh(); });
            field.RegisterCallback<PointerLeaveEvent>(_ => { _hovered = false; Refresh(); });
            field.RegisterCallback<FocusInEvent>(_ => { _focused = true; Refresh(); });
            field.RegisterCallback<FocusOutEvent>(_ => { _focused = false; Refresh(); });
            Refresh();
        }

        public void Refresh() =>
            _painted.style.backgroundColor = _focused ? RequestStudioConfig.FocusTint
                : _hovered ? RequestStudioConfig.HoverTint
                : _isEmpty != null && _isEmpty() ? RequestStudioConfig.EmptyTint
                : _rest;
    }
}