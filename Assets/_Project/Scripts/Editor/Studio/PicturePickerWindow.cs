// A drop-down grid of a picture source's choices — the right size unless "All sizes" is on — with search and a None tile;
// clicking one picks it and closes.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class PicturePickerWindow : EditorWindow
    {
        private const float TileSize = 40f;
        private const float TileMargin = 2f;
        private static readonly Vector2 WindowSize = new(372f, 320f);
        private static readonly Color CurrentOutline = new(0.95f, 0.75f, 0.3f);

        private List<Object> _items = new();
        private IPictureSource _source;
        private Object _current;
        private Action<Object> _onPicked;
        private string _query = string.Empty;
        private bool _allSizes;
        private VisualElement _grid;
        private Label _empty;

        // NOTE: Closes by itself when it loses focus (a drop-down). After a script reload the source and callback are gone, so the
        // grid is empty and a pick does nothing.
        public static void Open(Rect anchor, IPictureSource source, string title, Object current, Action<Object> onPicked)
        {
            var window = CreateInstance<PicturePickerWindow>();
            window.titleContent = new GUIContent(title);
            window._source = source;
            window._current = current;
            window._onPicked = onPicked;
            window._items = source.Load();
            window.ShowAsDropDown(anchor, WindowSize);
        }

        private void CreateGUI()
        {
            Toolbar toolbar = new();
            ToolbarSearchField search = new() { style = { flexGrow = 1, flexShrink = 1, width = StyleKeyword.Auto } };
            search.RegisterValueChangedCallback(evt =>
            {
                _query = evt.newValue ?? string.Empty;
                Refresh();
            });
            ToolbarToggle allSizes = new()
            {
                text = "All sizes",
                value = _allSizes,
                tooltip = _source != null ? $"Show everything in the folder, not only {_source.SizeLabel}." : string.Empty
            };
            allSizes.RegisterValueChangedCallback(evt =>
            {
                _allSizes = evt.newValue;
                Refresh();
            });
            toolbar.Add(search);
            toolbar.Add(allSizes);
            rootVisualElement.Add(toolbar);

            ScrollView scroll = new(ScrollViewMode.Vertical) { style = { flexGrow = 1 } };
            _grid = new VisualElement { style = { flexDirection = FlexDirection.Row, flexWrap = Wrap.Wrap, paddingLeft = 2, paddingTop = 2 } };
            _empty = new Label { style = { whiteSpace = WhiteSpace.Normal, paddingLeft = 6, paddingTop = 4, color = DataStudioConfig.FaintText } };
            scroll.Add(_grid);
            scroll.Add(_empty);
            rootVisualElement.Add(scroll);

            Refresh();
            search.Focus();
        }

        private void Refresh()
        {
            if (_grid == null || _source == null)
                return;

            _grid.Clear();
            _grid.Add(Tile(null));

            var shown = 0;
            foreach (var item in _items.Where(Matches))
            {
                _grid.Add(Tile(item));
                shown++;
            }

            _empty.text = shown > 0 ? string.Empty
                : !AssetDatabase.IsValidFolder(_source.Folder) ? $"Folder not found: {_source.Folder}"
                : _allSizes ? "Nothing matches."
                : $"No {_source.SizeLabel} in {_source.Folder} match — try All sizes.";
            _empty.style.display = shown > 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private bool Matches(Object item) =>
            item && (_allSizes || _source.IsRightSize(item)) &&
            (_query.Length == 0 || item.name.IndexOf(_query, StringComparison.OrdinalIgnoreCase) >= 0);

        // NOTE: The current choice is outlined. None is a tile too, so a picture can be cleared.
        private Button Tile(Object item)
        {
            var picture = item ? _source.Preview(item) : null;
            Button tile = new(() => Pick(item))
            {
                text = item ? (picture ? string.Empty : "?") : "None",
                tooltip = item ? item.name : "Nothing",
                style =
                {
                    width = TileSize,
                    height = TileSize,
                    marginLeft = TileMargin,
                    marginRight = TileMargin,
                    marginTop = TileMargin,
                    marginBottom = TileMargin,
                    paddingLeft = 0,
                    paddingRight = 0,
                    paddingTop = 0,
                    paddingBottom = 0,
                    backgroundSize = new BackgroundSize(BackgroundSizeType.Contain)
                }
            };
            if (picture)
                tile.style.backgroundImage = new StyleBackground(picture);

            if (item == _current)
            {
                tile.style.borderLeftColor = CurrentOutline;
                tile.style.borderRightColor = CurrentOutline;
                tile.style.borderTopColor = CurrentOutline;
                tile.style.borderBottomColor = CurrentOutline;
                tile.style.borderLeftWidth = 2;
                tile.style.borderRightWidth = 2;
                tile.style.borderTopWidth = 2;
                tile.style.borderBottomWidth = 2;
            }
            return tile;
        }

        private void Pick(Object item)
        {
            _onPicked?.Invoke(item);
            Close();
        }
    }
}