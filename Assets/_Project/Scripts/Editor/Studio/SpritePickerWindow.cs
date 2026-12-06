// A drop-down grid of the sprites in one folder (sprite sheets included) — one size unless "All sizes" is on — with search and a
// None tile; clicking one picks it and closes.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class SpritePickerWindow : EditorWindow
    {
        private const float TileSize = 40f;
        private const float TileMargin = 2f;
        private static readonly Vector2 WindowSize = new(372f, 320f);
        private static readonly Color CurrentOutline = new(0.95f, 0.75f, 0.3f);

        private readonly List<Sprite> _sprites = new();
        private string _folder;
        private int _size;
        private Sprite _current;
        private Action<Sprite> _onPicked;
        private string _query = string.Empty;
        private bool _allSizes;
        private VisualElement _grid;
        private Label _empty;

        // NOTE: Closes by itself when it loses focus (a drop-down). After a script reload the callback is gone, so a pick does nothing.
        public static void Open(Rect anchor, string folder, int size, string title, Sprite current, Action<Sprite> onPicked)
        {
            var window = CreateInstance<SpritePickerWindow>();
            window.titleContent = new GUIContent(title);
            window._folder = folder;
            window._size = size;
            window._current = current;
            window._onPicked = onPicked;
            window.LoadSprites();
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
                tooltip = $"Show sprites of every size, not only {_size}×{_size}."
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

        // Every sprite under the folder by name (one texture can hold many sprites).
        private void LoadSprites()
        {
            _sprites.Clear();
            if (!AssetDatabase.IsValidFolder(_folder))
                return;

            foreach (var path in AssetDatabase.FindAssets("t:Sprite", new[] { _folder }).Select(AssetDatabase.GUIDToAssetPath).Distinct())
                _sprites.AddRange(AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>());
            _sprites.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
        }

        private void Refresh()
        {
            if (_grid == null)
                return;

            _grid.Clear();
            _grid.Add(Tile(null));

            var shown = 0;
            foreach (var sprite in _sprites.Where(Matches))
            {
                _grid.Add(Tile(sprite));
                shown++;
            }

            _empty.text = shown > 0 ? string.Empty
                : !AssetDatabase.IsValidFolder(_folder) ? $"Folder not found: {_folder}"
                : _allSizes ? "No sprites match."
                : $"No {_size}×{_size} sprites in {_folder} match — try All sizes.";
            _empty.style.display = shown > 0 ? DisplayStyle.None : DisplayStyle.Flex;
        }

        private bool Matches(Sprite sprite) =>
            (_allSizes || (Mathf.RoundToInt(sprite.rect.width) == _size && Mathf.RoundToInt(sprite.rect.height) == _size)) &&
            (_query.Length == 0 || sprite.name.IndexOf(_query, StringComparison.OrdinalIgnoreCase) >= 0);

        // NOTE: The current choice is outlined. None is a tile too, so a sprite can be cleared.
        private Button Tile(Sprite sprite)
        {
            Button tile = new(() => Pick(sprite))
            {
                text = sprite ? string.Empty : "None",
                tooltip = sprite ? sprite.name : "No sprite",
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
            if (sprite)
                tile.style.backgroundImage = new StyleBackground(sprite);

            if (sprite == _current)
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

        private void Pick(Sprite sprite)
        {
            _onPicked?.Invoke(sprite);
            Close();
        }
    }
}