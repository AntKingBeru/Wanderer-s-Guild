// The preview's zoom: Fit picks the largest whole zoom that shows the whole card (updated as the window resizes); otherwise the
// slider sets it. Whole zooms keep every font pixel the same size.
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class PreviewZoomControl
    {
        private readonly VisualElement _preview;
        private readonly Action<int> _apply;
        private readonly Action<bool, int> _onSettingsChanged;
        private readonly ToolbarToggle _fit;
        private readonly SliderInt _slider;
        private readonly Vector2 _cardSize;
        private int _applied = -1;

        // The toggle and slider, for the window's toolbar.
        public VisualElement Root { get; }

        public PreviewZoomControl(VisualElement preview, Vector2 cardSize, bool fit, int zoom, Action<int> apply,
            Action<bool, int> onSettingsChanged)
        {
            _preview = preview;
            _cardSize = cardSize;
            _apply = apply;
            _onSettingsChanged = onSettingsChanged;

            _fit = new ToolbarToggle { text = "Fit", value = fit, tooltip = "Largest whole zoom that shows the whole card." };
            _slider = new SliderInt("Zoom", RequestStudioConfig.MinZoom, RequestStudioConfig.MaxZoom)
            {
                value = zoom,
                style =
                {
                    width = 200
                }
            };

            _fit.RegisterValueChangedCallback(_ => Changed());
            _slider.RegisterValueChangedCallback(_ => Changed());

            // NOTE: The preview's size follows only the window (flex-basis 0), so a zoom change never triggers this again.
            _preview.RegisterCallback<GeometryChangedEvent>(_ =>
            {
                if (_fit.value)
                    Refresh();
            });

            Root = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    alignItems = Align.Center
                }
            };
            Root.Add(_fit);
            Root.Add(_slider);
            Refresh();
        }

        private void Changed()
        {
            Refresh();
            _onSettingsChanged?.Invoke(_fit.value, _slider.value);
        }

        // NOTE: In Fit mode the slider is locked and shows the fitted zoom, so turning Fit off starts from it.
        private void Refresh()
        {
            _slider.SetEnabled(!_fit.value);
            var zoom = _fit.value ? FitZoom() : _slider.value;
            if (_fit.value && _slider.value != zoom)
                _slider.SetValueWithoutNotify(zoom);

            if (zoom == _applied)
                return;
            _applied = zoom;
            _apply(zoom);
        }

        // Before the first layout the size is unknown — keep the slider's zoom until it arrives.
        private int FitZoom()
        {
            var view = _preview.contentRect.size;
            if (float.IsNaN(view.x) || float.IsNaN(view.y) || view.x <= 0f || view.y <= 0f)
                return _slider.value;

            var margins = 2f * RequestStudioConfig.PreviewMargin;
            var fit = Mathf.Min((view.x - margins) / _cardSize.x, (view.y - margins) / _cardSize.y);
            return Mathf.Clamp(Mathf.FloorToInt(fit), RequestStudioConfig.MinZoom, RequestStudioConfig.MaxZoom);
        }
    }
}