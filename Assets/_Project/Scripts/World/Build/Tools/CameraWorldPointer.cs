// The pointer read straight from the camera (the build sandbox — no world-view render texture).
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild
{
    public sealed class CameraWorldPointer : IWorldPointer
    {
        private readonly Camera _camera;
        private readonly float _floorHeight;

        public CameraWorldPointer(Camera camera, float floorHeight)
        {
            _camera = camera;
            _floorHeight = floorHeight;
        }

        // NOTE: Screen space starts bottom-left, panels top-left — hence the flip before ScreenToPanel.
        public bool TryRead(Vector2 screen, BuildToolbarView toolbar, out Vector3 floor, out Vector2 panelPosition)
        {
            floor = default;
            panelPosition = screen;
            var panel = toolbar?.Panel;
            if (panel != null)
            {
                panelPosition = RuntimePanelUtils.ScreenToPanel(panel, new Vector2(screen.x, Screen.height - screen.y));
                if (toolbar.IsOver(panelPosition))
                    return false;
            }

            if (!_camera)
                return false;
            var ray = _camera.ScreenPointToRay(screen);
            var plane = new Plane(Vector3.up, new Vector3(0f, _floorHeight, 0f));
            if (!plane.Raycast(ray, out var distance))
                return false;
            floor = ray.GetPoint(distance);
            return true;
        }
    }
}