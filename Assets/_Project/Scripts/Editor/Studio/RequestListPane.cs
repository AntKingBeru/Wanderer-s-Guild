using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class RequestListPane
    {
        private const float RowHeight = 20f;
        private const string BadgeName = "badge";
        private const string TitleName = "title";
        private const string IdName = "id";
        private static readonly Color Faint = new(0.6f, 0.6f, 0.6f);

        private readonly List<RequestData> _all = new();
        private readonly List<RequestData> _shown = new();
        private readonly ListView _list;
        private readonly Label _count;
        private string _query = string.Empty;
        private string _selectedId;
        private bool _silent;

        public VisualElement Root { get; }

        public RequestListPane(Action<RequestData> onPicked, Action onNew)
        {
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
                tooltip = "Matches ID, name, description, category, origin and rank.",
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
            toolbar.Add(new ToolbarButton(onNew) { text = "New", tooltip = "Start a new request." });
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
                    if (item is RequestData data)
                        onPicked(data);
                    return;
                }
            };
            Root.Add(_list);

            _count = new Label
            {
                style =
                {
                    color = Faint,
                    paddingLeft = 4,
                    paddingTop = 2,
                    paddingBottom = 2
                }
            };
            Root.Add(_count);
        }

        public void SetRequests(IReadOnlyList<RequestData> requests)
        {
            _all.Clear();
            foreach (var request in requests)
                _all.Add(request);
            ApplyFilter();
        }

        // Highlights the request with this ID without raising a pick (null = none).
        public void Select(string id)
        {
            _selectedId = id;
            ShowSelection();
        }

        private void ApplyFilter()
        {
            _shown.Clear();
            foreach (var request in _all.Where(request => RequestSearch.Matches(request, _query)))
            {
                _shown.Add(request);
            }

            _silent = true;
            _list.RefreshItems();
            _silent = false;

            ShowSelection();
            _count.text = $"{_shown.Count} of {_all.Count} requests";
        }

        private void ShowSelection()
        {
            var index = string.IsNullOrEmpty(_selectedId) ? -1 : _shown.FindIndex(request => request != null && request.name == _selectedId);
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
                    color = Faint,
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
            var data = index < _shown.Count ? _shown[index] : null;
            row.Q<Label>(BadgeName).text = data ? RankFormatter.BadgeLabel(data.RecommendedRank) : string.Empty;
            row.Q<Label>(TitleName).text = data ? data.DisplayName : string.Empty;
            row.Q<Label>(IdName).text = data ? data.name : string.Empty;
            row.tooltip = data ? data.Objective : string.Empty;
        }
    }
}