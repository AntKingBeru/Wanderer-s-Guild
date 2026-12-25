// The item menu (UI Toolkit, temporary until the UI overhaul): a panel above the toolbar with one tab per item kind and a
// list of item buttons (name and cost, or the rank that unlocks it). Picking one hands it to the Place Item tool.
using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    public sealed class BuildItemMenuView
    {
        private const string TabSelectedClass = "items-tab--selected";
        private const string EntryClass = "items-entry";
        private const string EntrySelectedClass = "items-entry--selected";
        private const string EntryLockedClass = "items-entry--locked";

        private static readonly (PlaceableKind kind, string name)[] TabNames =
        {
            (PlaceableKind.RoomStation, "items-tab-stations"),
            (PlaceableKind.Furniture, "items-tab-furniture"),
            (PlaceableKind.Decoration, "items-tab-decorations"),
            (PlaceableKind.Light, "items-tab-lights")
        };

        private readonly VisualElement _panel;
        private readonly ScrollView _list;
        private readonly OutlinedText _empty;
        private readonly Action<PlaceableData> _onPick;
        private readonly Dictionary<PlaceableKind, Button> _tabs = new();
        private readonly List<(PlaceableData item, Button button)> _entries = new();
        private IEnumerable<PlaceableData> _catalog = Array.Empty<PlaceableData>();
        private GuildRank _rank;
        private PlaceableKind _kind = PlaceableKind.RoomStation;
        private PlaceableData _selected;

        private BuildItemMenuView(VisualElement panel, ScrollView list, OutlinedText empty, Action<PlaceableData> onPick)
        {
            _panel = panel;
            _list = list;
            _empty = empty;
            _onPick = onPick;
        }

        // The panel (the pointer doesn't reach the world through it while it's open).
        public VisualElement Panel => _panel;

        // NOTE: Its own flag — resolvedStyle only catches up after the next layout pass.
        public bool IsOpen { get; private set; }

        // Null (logged by the caller) when an element is missing from BuildTools.uxml.
        public static BuildItemMenuView Bind(VisualElement documentRoot, Action<PlaceableData> onPick)
        {
            var panel = documentRoot?.Q("tools-items");
            var list = panel?.Q<ScrollView>("items-list");
            var empty = panel?.Q<OutlinedText>("items-empty");
            if (panel == null || list == null || empty == null)
                return null;

            var view = new BuildItemMenuView(panel, list, empty, onPick);
            foreach (var (kind, name) in TabNames)
            {
                var tab = panel.Q<Button>(name);
                if (tab == null)
                    return null;
                tab.clicked += () => view.ShowTab(kind);
                view._tabs[kind] = tab;
            }
            view.Close();
            return view;
        }

        // NOTE: The list is rebuilt on every open — the catalogue and the guild's rank are read fresh then.
        public void Open(IEnumerable<PlaceableData> catalog, GuildRank rank)
        {
            _catalog = catalog ?? Array.Empty<PlaceableData>();
            _rank = rank;
            _panel.style.display = DisplayStyle.Flex;
            IsOpen = true;
            ShowTab(_kind);
        }

        public void Close()
        {
            _panel.style.display = DisplayStyle.None;
            IsOpen = false;
        }

        // Marks the item in hand (null: none).
        public void SetSelected(PlaceableData item)
        {
            _selected = item;
            foreach (var (entry, button) in _entries)
                button.EnableInClassList(EntrySelectedClass, entry == item);
        }

        private void ShowTab(PlaceableKind kind)
        {
            _kind = kind;
            foreach (var pair in _tabs)
                pair.Value.EnableInClassList(TabSelectedClass, pair.Key == kind);

            _list.Clear();
            _entries.Clear();
            foreach (var item in ItemMenuCatalog.For(_catalog, kind))
                _entries.Add((item, AddEntry(item)));
            _empty.style.display = _entries.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
            SetSelected(_selected);
        }

        private Button AddEntry(PlaceableData item)
        {
            var unlocked = ItemMenuCatalog.IsUnlocked(item, _rank);
            var button = new Button(() => _onPick?.Invoke(item));
            button.AddToClassList("pixel-button");
            button.AddToClassList(EntryClass);
            button.EnableInClassList(EntryLockedClass, !unlocked);
            button.SetEnabled(unlocked);
            button.Add(new OutlinedText { Text = BuildToolLabels.Item(item, unlocked), pickingMode = PickingMode.Ignore });
            _list.Add(button);
            return button;
        }
    }
}