// The pointer read through the game's world view (its low-resolution render texture shown in the UI) — the Game scene.
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Uses BuildPointer from the old Facilities folder — keep (or move) it when 3f removes the old facility code.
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

        public bool TryRead(Vector2 screen, BuildToolbarView toolbar, out Vector3 floor, out Vector2 panelPosition)
        {
            floor = default;
            panelPosition = default;
            if (_view.IsPointerOverUI(screen) ||
                !BuildPointer.TryFloorPoint(_camera, _view, screen, _floorHeight, out floor, out var viewPixel))
                return false;

            panelPosition = _view.ViewToPanel(viewPixel);
            return toolbar == null || !toolbar.IsOver(panelPosition);
        }
    }
}