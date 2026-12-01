// The studios' left column: search box, New, and the asset list (optional badge · name · ID); clicking a row asks the window to
// open it. Every typed word must appear in the item's ID or search text.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StudioListPane<T> where T : Object
    {
        private const float RowHeight = 20f;
        private const string BadgeName = "badge";
        private const string TitleName = "title";
        private const string IdName = "id";

        private readonly string _pluralNoun;
        private readonly Func<T, string> _badge;
        private readonly Func<T, string> _title;
        private readonly Func<T, string> _searchText;
        private readonly Func<T, string> _tooltip;
        private readonly List<T> _all = new();
        private readonly List<T> _shown = new();
        private readonly ListView _list;
        private readonly Label _count;
        private string _query = string.Empty;
        private string _selectedId;
        private bool _silent;

        public VisualElement Root { get; }
        
        public StudioListPane(string pluralNoun, Func<T, string> badge, Func<T, string> title, Func<T, string> searchText,
                              Func<T, string> tooltip, Action<T> onPicked, Action onNew)
        {
            _pluralNoun = pluralNoun;
            _badge = badge;
            _title = title;
            _searchText = searchText;
            _tooltip = tooltip;

            Root = new VisualElement
            {
                style =
                {
                    flexGrow = 1
                }
            };

            Toolbar toolbar = new();
            ToolbarSearchField search = new()
            {
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    width = StyleKeyword.Auto
                }
            };
            search.RegisterValueChangedCallback(evt =>
            {
                _query = evt.newValue ?? string.Empty;
                ApplyFilter();
            });
            toolbar.Add(search);
            toolbar.Add(new ToolbarButton(onNew) { text = "New" });
            Root.Add(toolbar);

            _list = new ListView(_shown, RowHeight, MakeRow, BindRow)
            {
                selectionType = SelectionType.Single,
                style =
                {
                    flexGrow = 1
                }
            };

            // NOTE: Only clicks raise picks — the pane's own selection changes (filtering, Select) are silent.
            _list.selectionChanged += items =>
            {
                if (_silent)
                    return;
                foreach (var item in items)
                {
                    if (item is T asset)
                        onPicked(asset);
                    return;
                }
            };
            Root.Add(_list);

            _count = new Label
            {
                style =
                {
                    color = DataStudioConfig.FaintText,
                    paddingLeft = 4,
                    paddingTop = 2,
                    paddingBottom = 2
                }
            };
            Root.Add(_count);
        }

        public void SetItems(IReadOnlyList<T> items)
        {
            _all.Clear();
            foreach (var item in items)
                _all.Add(item);
            ApplyFilter();
        }

        // Highlights the item with this ID without raising a pick (null = none).
        public void Select(string id)
        {
            _selectedId = id;
            ShowSelection();
        }

        private void ApplyFilter()
        {
            _shown.Clear();
            foreach (var item in _all.Where(Matches))
            {
                _shown.Add(item);
            }

            _silent = true;
            _list.RefreshItems();
            _silent = false;

            ShowSelection();
            _count.text = $"{_shown.Count} of {_all.Count} {_pluralNoun}";
        }

        private bool Matches(T item)
        {
            if (!item)
                return false;
            if (string.IsNullOrWhiteSpace(_query))
                return true;

            var text = $"{item.name} {_searchText(item)}";
            return _query.Split(' ', StringSplitOptions.RemoveEmptyEntries).All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private void ShowSelection()
        {
            var index = string.IsNullOrEmpty(_selectedId) ? -1 : _shown.FindIndex(item => item != null && item.name == _selectedId);
            if (index >= 0)
            {
                _list.SetSelectionWithoutNotify(new[] { index });
                _list.ScrollToItem(index);
            }
            else
            {
                _list.SetSelectionWithoutNotify(Array.Empty<int>());
            }
        }

        private static VisualElement MakeRow()
        {
            VisualElement row = new()
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center,
                    paddingLeft = 4,
                    paddingRight = 4
                }
            };

            Label badge = new()
            {
                name = BadgeName,
                style =
                {
                    width = 18,
                    unityFontStyleAndWeight = FontStyle.Bold
                }
            };

            Label title = new()
            {
                name = TitleName,
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    overflow = Overflow.Hidden,
                    textOverflow = TextOverflow.Ellipsis,
                    whiteSpace = WhiteSpace.NoWrap
                }
            };

            Label id = new()
            {
                name = IdName,
                style =
                {
                    color = DataStudioConfig.FaintText,
                    flexShrink = 1,
                    maxWidth = Length.Percent(45),
                    overflow = Overflow.Hidden,
                    textOverflow = TextOverflow.Ellipsis,
                    whiteSpace = WhiteSpace.NoWrap
                }
            };

            row.Add(badge);
            row.Add(title);
            row.Add(id);
            return row;
        }

        // NOTE: An asset deleted since the last reload is a Unity-null reference — shown blank until the list refreshes.
        private void BindRow(VisualElement row, int index)
        {
            var item = index < _shown.Count ? _shown[index] : null;
            var alive = item;
            var badgeText = alive ? _badge?.Invoke(item) : null;

            var badge = row.Q<Label>(BadgeName);
            badge.text = badgeText ?? string.Empty;
            badge.style.display = string.IsNullOrEmpty(badgeText) ? DisplayStyle.None : DisplayStyle.Flex;
            row.Q<Label>(TitleName).text = alive ? _title(item) : string.Empty;
            row.Q<Label>(IdName).text = alive ? item.name : string.Empty;
            row.tooltip = alive ? _tooltip(item) : string.Empty;
        }
    }
}