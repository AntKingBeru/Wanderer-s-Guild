// A picture box on a card (an icon, or a species' base sheet): shows the chosen asset the way its source draws it and opens the
// picker when clicked.
using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class CardPictureBox
    {
        // NOTE: The frame sits outside the picture area, so a 16×16 box shows 16×16 pixels.
        private const float Border = 1f;

        private readonly IPictureSource _source;
        private readonly string _title;
        private Object _item;

        public event Action<Object> Picked;

        public VisualElement Root { get; }

        // The box's full size in UI px (picture area + frame).
        public static Vector2 OuterSize(Vector2Int size) => new(size.x + 2f * Border, size.y + 2f * Border);

        public CardPictureBox(IPictureSource source, string title, CardScaler scaler)
        {
            _source = source;
            _title = title;

            Root = new VisualElement
            {
                tooltip = $"{title} ({source.Size.x}×{source.Size.y}) — click to choose.",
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
                var outer = OuterSize(source.Size);
                Root.style.width = outer.x * zoom;
                Root.style.height = outer.y * zoom;
                var border = Border * zoom;
                Root.style.borderLeftWidth = border;
                Root.style.borderRightWidth = border;
                Root.style.borderTopWidth = border;
                Root.style.borderBottomWidth = border;
            });
            Root.RegisterCallback<ClickEvent>(_ => Open());
        }

        // Shows a choice (null = empty).
        public void SetItem(Object item)
        {
            _item = item;
            var picture = item ? _source.Preview(item) : null;
            Root.style.backgroundImage = picture ? new StyleBackground(picture) : new StyleBackground(StyleKeyword.None);
        }

        private void Open() => PicturePickerWindow.Open(ScreenRect(), _source, _title, _item, item => Picked?.Invoke(item));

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