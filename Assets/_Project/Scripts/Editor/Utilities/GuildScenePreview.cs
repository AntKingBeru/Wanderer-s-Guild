// Edit-mode Game-view preview for the Game scene: frame the camera at its start pose; hide/show the panel documents.
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;
using WanderersGuild.EditorTools.ConfigTools;

namespace WanderersGuild.EditorTools.Utilities
{
    public static class GuildScenePreview
    {
        private const string MenuRoot = "Tools/Wanderer's Guild/Preview/";
        private static bool _panelsHidden;

        // NOTE: Uses the same GuildCameraPose maths as Play mode. Undoable; marks the scene dirty (harmless — the rig sets the
        // pose itself at runtime).
        [MenuItem(MenuRoot + "Frame Start View")]
        private static void FrameStartView()
        {
            var rig = Object.FindAnyObjectByType<GuildCameraRig>();
            if (!rig)
            {
                Debug.LogWarning("[Preview] No GuildCameraRig in the open scenes.");
                return;
            }

            if (!TryReadConfig(out var camera, out var renderHeight))
            {
                Debug.LogWarning("[Preview] No Guild Camera Settings asset in the Config Set.");
                return;
            }

            var (position, rotation) = rig.StartPose(camera, renderHeight);
            var cam = rig.GetComponent<Camera>();

            Undo.RecordObjects(new Object[] { rig.transform, cam }, "Frame Start View");
            rig.transform.SetPositionAndRotation(position, rotation);
            cam.fieldOfView = camera.FieldOfView;
            EditorSceneManager.MarkSceneDirty(rig.gameObject.scene);
        }

        // NOTE: An Edit-mode style change only (never saved; a domain reload or Play resets it). The world view and the HUD stay.
        [MenuItem(MenuRoot + "Toggle Panels in Game View")]
        private static void TogglePanels()
        {
            _panelsHidden = !_panelsHidden;

            foreach (var document in Object.FindObjectsByType<UIDocument>())
            {
                var keep = document.GetComponent<WorldViewPresenter>() || document.GetComponent<GuildHudPresenter>();
                if (keep || document.rootVisualElement == null) continue;

                document.rootVisualElement.style.display = _panelsHidden ? DisplayStyle.None : DisplayStyle.Flex;
            }

            Debug.Log(_panelsHidden ? "[Preview] Panels hidden in the Game view." : "[Preview] Panels shown in the Game view.");
        }

        [MenuItem(MenuRoot + "Frame Start View", true)]
        [MenuItem(MenuRoot + "Toggle Panels in Game View", true)]
        private static bool CanPreview() => !EditorApplication.isPlayingOrWillChangePlaymode;

        // NOTE: Straight from the config assets (no scene needed). Render height falls back to 180 without World View Settings.
        private static bool TryReadConfig(out GuildCameraSettings camera, out int renderHeight)
        {
            renderHeight = EditorConfig.TryGet(out WorldViewSettings view) ? view.RenderSize.y : 180;
            return EditorConfig.TryGet(out camera);
        }
    }
}