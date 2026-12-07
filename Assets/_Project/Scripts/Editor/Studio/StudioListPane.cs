// The studios' left column: search, New, the asset list (several rows can be selected) and its selection bar. A click that
// leaves one row selected opens it; Delete (button or key) deletes the selected rows. Every typed word must match.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StudioListPane<T> where T : Object
    {
        private const float RowHeight = 20f;

        private readonly Func<T, string> _searchText;
        private readonly Action<T> _onPicked;
        private readonly Action<IReadOnlyList<T>> _onDelete;
        private readonly ListSelectionBar _bar;
        private readonly List<T> _all = new();
        private readonly List<T> _shown = new();
        private readonly ListView _list;
        private string _query = string.Empty;
        private string _selectedId;
        private bool _silent;

        public VisualElement Root { get; }

        public StudioListPane(string pluralNoun, Func<T, string> badge, Func<T, string> title, Func<T, string> searchText,
                              Func<T, string> tooltip, Action<T> onPicked, Action onNew, Action<IReadOnlyList<T>> onDelete,
                              string searchTooltip = null)
        {
            _searchText = searchText;
            _onPicked = onPicked;
            _onDelete = onDelete;
            var rows = new StudioListRow<T>(badge, title, tooltip);
            _bar = new ListSelectionBar(pluralNoun, SelectAllShown, DeleteSelected);

            Root = new VisualElement { style = { flexGrow = 1 } };
            Root.Add(BuildToolbar(onNew, searchTooltip));

            _list = new ListView(_shown, RowHeight, rows.Make, (row, index) => rows.Bind(row, index < _shown.Count ? _shown[index] : null))
            {
                selectionType = SelectionType.Multiple,
                style = { flexGrow = 1 }
            };
            _list.selectionChanged += OnSelectionChanged;
            _list.RegisterCallback<KeyDownEvent>(OnKeyDown);
            Root.Add(_list);
            Root.Add(_bar.Root);
        }

        // The selected rows that still exist, top to bottom.
        public List<T> Selected =>
            _list.selectedIndices.Where(index => index >= 0 && index < _shown.Count).OrderBy(index => index)
                 .Select(index => _shown[index]).Where(item => item).ToList();

        public void SetItems(IReadOnlyList<T> items)
        {
            _all.Clear();
            _all.AddRange(items);
            ApplyFilter();
        }

        // Highlights only the item with this ID, without raising a pick (null = none).
        public void Select(string id)
        {
            _selectedId = id;
            ShowSelection();
        }

        private Toolbar BuildToolbar(Action onNew, string searchTooltip)
        {
            Toolbar toolbar = new();
            ToolbarSearchField search = new()
            {
                tooltip = searchTooltip ?? string.Empty,
                style = { flexGrow = 1, flexShrink = 1, width = StyleKeyword.Auto }
            };
            search.RegisterValueChangedCallback(evt =>
            {
                _query = evt.newValue ?? string.Empty;
                ApplyFilter();
            });
            toolbar.Add(search);
            toolbar.Add(new ToolbarButton(onNew) { text = "New" });
            return toolbar;
        }

        // NOTE: Filtering resets the selection to the open item (a batch is chosen from what's shown).
        private void ApplyFilter()
        {
            _shown.Clear();
            _shown.AddRange(_all.Where(Matches));

            _silent = true;
            _list.RefreshItems();
            _silent = false;

            ShowSelection();
        }

        private bool Matches(T item)
        {
            if (!item)
                return false;
            if (string.IsNullOrWhiteSpace(_query))
                return true;

            var text = $"{item.name} {_searchText(item)}";
            return _query.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                         .All(word => text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0);
        }

        // NOTE: Silent — and silent changes never reach OnSelectionChanged, so the bar is refreshed here too.
        private void ShowSelection()
        {
            var index = string.IsNullOrEmpty(_selectedId) ? -1 : _shown.FindIndex(item => item && item.name == _selectedId);
            if (index >= 0)
            {
                _list.SetSelectionWithoutNotify(new[] { index });
                _list.ScrollToItem(index);
            }
            else
            {
                _list.SetSelectionWithoutNotify(Array.Empty<int>());
            }
            RefreshBar();
        }

        // NOTE: Only a selection of exactly one row opens it — picking several (Ctrl/Cmd/Shift-click, All) opens nothing, so the
        // open card stays while a batch is chosen.
        private void OnSelectionChanged(IEnumerable<object> _)
        {
            RefreshBar();
            if (_silent)
                return;

            var selected = Selected;
            if (selected.Count == 1)
                _onPicked(selected[0]);
        }

        // NOTE: Read on the list only — Delete typed in the search box stays there.
        private void OnKeyDown(KeyDownEvent evt)
        {
            if (evt.keyCode is not (KeyCode.Delete or KeyCode.Backspace))
                return;

            DeleteSelected();
            evt.StopPropagation();
        }

        private void DeleteSelected()
        {
            var selected = Selected;
            if (selected.Count > 0)
                _onDelete(selected);
        }

        // NOTE: There's no public SelectAll on ListView — every shown index is set instead.
        private void SelectAllShown()
        {
            if (_shown.Count > 0)
                _list.SetSelection(Enumerable.Range(0, _shown.Count));
        }

        private void RefreshBar() => _bar.Show(_shown.Count, _all.Count, _list.selectedIndices.Count());
    }
}