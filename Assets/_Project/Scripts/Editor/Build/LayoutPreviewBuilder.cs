// Fills the designer's preview root with the floors and pillars a starting layout will get in the game.
using UnityEditor.SceneManagement;
using UnityEngine;

namespace WanderersGuild.EditorTools.Build
{
    public static class LayoutPreviewBuilder
    {
        // NOTE: Uses the game's own BuildWorldView (parts excluded — they're the designer's pieces), so the preview matches.
        public static void Rebuild(StartingLayoutDesigner designer, BuildWorldSpace space, BuildViewSettings settings,
            BuildingLayout layout, RoomMap map)
        {
            var root = designer.PreviewRoot;
            if (!root)
                return;

            for (var i = root.childCount - 1; i >= 0; i--)
                Object.DestroyImmediate(root.GetChild(i).gameObject);

            var view = new BuildWorldView(space, settings, root, root, root);
            view.Sync(layout, map, withParts: false);
            EditorSceneManager.MarkSceneDirty(designer.gameObject.scene);
        }
    }
}