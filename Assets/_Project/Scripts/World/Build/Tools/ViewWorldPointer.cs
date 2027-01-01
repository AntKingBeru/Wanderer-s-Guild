// The pointer read through the game's world view (its low-resolution render texture shown in the UI) — the Game scene.
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ViewWorldPointer : IWorldPointer
    {
        private readonly Camera _camera;
        private readonly WorldViewPresenter _view;
        private readonly float _floorHeight;

        public ViewWorldPointer(Camera camera, WorldViewPresenter view, float floorHeight)
        {
            _camera = camera;
            _view = view;
            _floorHeight = floorHeight;
        }

        // NOTE: UI over the view (or the toolbar) wins; the view pixel is turned into a viewport ray (view pixels start
        // top-left, viewports bottom-left — hence the flip).
        public bool TryRead(Vector2 screen, BuildToolbarView toolbar, out Vector3 floor, out Vector2 panelPosition)
        {
            floor = default;
            panelPosition = default;
            if (!_camera || !_view || _view.IsPointerOverUI(screen) ||
                !_view.TryScreenToView(screen, out var viewPixel))
                return false;

            var size = _view.RenderSize;
            var ray = _camera.ViewportPointToRay(new Vector3(viewPixel.x / size.x, 1f - viewPixel.y / size.y, 0f));
            var plane = new Plane(Vector3.up, new Vector3(0f, _floorHeight, 0f));
            if (!plane.Raycast(ray, out var distance))
                return false;
            floor = ray.GetPoint(distance);

            panelPosition = _view.ViewToPanel(viewPixel);
            return toolbar == null || !toolbar.IsOver(panelPosition);
        }
    }
}