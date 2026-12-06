// A square sprite box on a card (an icon, or the species sprite): shows the chosen sprite and opens the sprite picker when clicked.
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardSpriteBox
    {
        // NOTE: The frame sits outside the sprite area, so a 16×16 box shows 16×16 sprite pixels.
        private const float Border = 1f;

        private readonly int _size;
        private readonly string _folder;
        private readonly string _title;
        private Sprite _sprite;

        public event Action<Sprite> Picked;

        public VisualElement Root { get; }

        // The box's full size in UI px (sprite area + frame).
        public static float OuterSize(int size) => size + 2f * Border;

        public CardSpriteBox(int size, string folder, string title, CardScaler scaler)
        {
            _size = size;
            _folder = folder;
            _title = title;

            Root = new VisualElement
            {
                tooltip = $"{title} ({size}×{size}) — click to choose.",
                style =
                {
                    flexShrink = 0,
                    backgroundSize = new BackgroundSize(BackgroundSizeType.Contain),
                    borderLeftColor = RequestStudioConfig.PaperEdge,
                    borderRightColor = RequestStudioConfig.PaperEdge,
                    borderTopColor = RequestStudioConfig.PaperEdge,
                    borderBottomColor = RequestStudioConfig.PaperEdge
                }
            };
            scaler.Add(zoom =>
            {
                Root.style.width = OuterSize(size) * zoom;
                Root.style.height = OuterSize(size) * zoom;
                var border = Border * zoom;
                Root.style.borderLeftWidth = border;
                Root.style.borderRightWidth = border;
                Root.style.borderTopWidth = border;
                Root.style.borderBottomWidth = border;
            });
            Root.RegisterCallback<ClickEvent>(_ => Open());
        }

        public void SetSprite(Sprite sprite)
        {
            _sprite = sprite;
            Root.style.backgroundImage = sprite ? new StyleBackground(sprite) : new StyleBackground(StyleKeyword.None);
        }

        private void Open() =>
            SpritePickerWindow.Open(ScreenRect(), _folder, _size, _title, _sprite, sprite => Picked?.Invoke(sprite));

        // NOTE: There's no IMGUI context here for GUIToScreenRect, so the screen rect is the studio window's position + the box's
        // panel bounds (on a docked window the picker may sit a few pixels low).
        private Rect ScreenRect()
        {
            var bound = Root.worldBound;
            var host = EditorWindow.focusedWindow;
            return host ? new Rect(host.position.position + bound.position, bound.size) : bound;
        }
    }
}