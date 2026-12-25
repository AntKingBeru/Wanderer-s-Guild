// The build tools' UI (UI Toolkit): the toolbar along the bottom (Wall, Door, Guild Door, Remove, Items + hint line) and the
// cost / reason label beside the cursor.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    public sealed class BuildToolbarView
    {
        private const string SelectedClass = "tool-button--selected";
        private const string InvalidClass = "tools-cursor--invalid";

        private readonly VisualElement _root;
        private readonly VisualElement _bar;
        private readonly VisualElement _cursor;
        private readonly OutlinedText _cursorText;
        private readonly OutlinedText _hint;
        private readonly Dictionary<BuildToolKind, (Button button, OutlinedText text)> _buttons = new();
        private readonly List<VisualElement> _blockers = new();
        private Button _itemsButton;

        private BuildToolbarView(VisualElement root, VisualElement bar, VisualElement cursor, OutlinedText cursorText,
            OutlinedText hint)
        {
            _root = root;
            _bar = bar;
            _cursor = cursor;
            _cursorText = cursorText;
            _hint = hint;
        }

        public IPanel Panel => _root.panel;

        // Null (logged by the caller) when an element is missing from BuildTools.uxml.
        // onItems: the Items button (opens / closes the item menu — not a tool).
        public static BuildToolbarView Bind(VisualElement documentRoot, Action<BuildToolKind> onPick, Action onItems)
        {
            var root = documentRoot?.Q("tools-root");
            var bar = root?.Q("tools-bar");
            var cursor = root?.Q("tools-cursor");
            var cursorText = root?.Q<OutlinedText>("tools-cursor-text");
            var hint = root?.Q<OutlinedText>("tools-hint");
            if (root == null || bar == null || cursor == null || cursorText == null || hint == null)
                return null;

            var view = new BuildToolbarView(root, bar, cursor, cursorText, hint)
            {
                _itemsButton = root.Q<Button>("tool-items")
            };
            if (view._itemsButton == null)
                return null;
            view._itemsButton.clicked += () => onItems?.Invoke();
            return view.BindButton(BuildToolKind.Wall, "tool-wall", onPick) &&
                   view.BindButton(BuildToolKind.Door, "tool-door", onPick) &&
                   view.BindButton(BuildToolKind.GuildDoor, "tool-guild-door", onPick) &&
                   view.BindButton(BuildToolKind.Remove, "tool-remove", onPick)
                ? view
                : null;
        }

        public void Show() => _root.style.display = DisplayStyle.Flex;

        public void Hide()
        {
            HideCursor();
            _root.style.display = DisplayStyle.None;
        }

        // Another panel that keeps the pointer from the world while it shows (the item menu).
        public void AddBlocker(VisualElement element)
        {
            if (element != null && !_blockers.Contains(element))
                _blockers.Add(element);
        }

        // NOTE: The bar and the blockers take the pointer (the label ignores it).
        public bool IsOver(Vector2 panelPosition)
        {
            if (_root.resolvedStyle.display != DisplayStyle.Flex)
                return false;
            return _bar.worldBound.Contains(panelPosition) || _blockers.Any(blocker =>
                blocker.resolvedStyle.display == DisplayStyle.Flex && blocker.worldBound.Contains(panelPosition));
        }

        public void SetItemsOpen(bool open) => _itemsButton.EnableInClassList(SelectedClass, open);

        public void SetSelected(BuildToolKind tool)
        {
            foreach (var pair in _buttons)
                pair.Value.button.EnableInClassList(SelectedClass, pair.Key == tool);
        }

        public void SetButtonText(BuildToolKind tool, string text)
        {
            if (_buttons.TryGetValue(tool, out var entry))
                entry.text.Text = text;
        }

        public void SetHint(string text) => _hint.Text = text;

        public void ShowCursor(string text, bool valid, Vector2 panelPosition)
        {
            _cursorText.Text = text;
            _cursor.EnableInClassList(InvalidClass, !valid);
            _cursor.style.left = Mathf.Round(panelPosition.x);
            _cursor.style.top = Mathf.Round(panelPosition.y);
            _cursor.style.display = DisplayStyle.Flex;
        }

        public void HideCursor() => _cursor.style.display = DisplayStyle.None;

        private bool BindButton(BuildToolKind tool, string name, Action<BuildToolKind> onPick)
        {
            var button = _root.Q<Button>(name);
            var text = button?.Q<OutlinedText>();
            if (button == null || text == null)
                return false;
            button.clicked += () => onPick?.Invoke(tool);
            _buttons[tool] = (button, text);
            return true;
        }
    }
}