// Shows the guild's building in the world: spawns walls, doors, floors and pillars from BuildManager, keeps them in step
// with every layout change (Observer), runs the wall cutaway and fits the camera's bounds.
using UnityEngine;

namespace WanderersGuild
{
    public class BuildWorldPresenter : MonoBehaviour
    {
        [Tooltip("Unity Grid with Cell Size 1 and Cell Swizzle XZY (grid y = world z) — the same grid the rest of the guild uses.")]
        [SerializeField] private Grid grid;
        [SerializeField] private Transform partsParent;
        [SerializeField] private Transform floorsParent;
        [SerializeField] private Transform pillarsParent;
        [Tooltip("Resized to cover the building (the camera's bounds). Optional.")]
        [SerializeField] private CameraBoundsArea cameraBounds;
        [Tooltip("The camera the cutaway follows. Empty = the main camera.")]
        [SerializeField] private Camera viewCamera;

        private BuildViewSettings _settings;
        private BuildWorldView _view;
        private WallCutaway _cutaway;

        // NOTE: 3b-2's tools hide the wall a door ghost would replace through this.
        public BuildWorldView View => _view;

        private void Start()
        {
            if (!BuildManager.HasInstance || !grid)
            {
                Debug.LogError("[BuildWorldPresenter] Needs a BuildManager in the scene and a Grid assigned.", this);
                enabled = false;
                return;
            }

            _settings = GameConfig.Instance.BuildViews;
            var space = new BuildWorldSpace(grid, BuildManager.Instance.Grid);
            _view = new BuildWorldView(space, _settings, Parent(partsParent), Parent(floorsParent), Parent(pillarsParent));
            _cutaway = new WallCutaway(_settings);

            GameEventsRelay.OnRoomsChanged.AddListener(OnRoomsChanged);
            OnRoomsChanged(BuildManager.Instance.Rooms);
        }

        private void OnDestroy() => GameEventsRelay.OnRoomsChanged.RemoveListener(OnRoomsChanged);

        private void LateUpdate()
        {
            var view = viewCamera ? viewCamera : Camera.main;
            if (view)
                _cutaway.Update(view.transform.forward, BuildManager.Instance.Layout, BuildManager.Instance.Rooms, _view);
        }

        private void OnRoomsChanged(RoomMap map)
        {
            var manager = BuildManager.Instance;
            _view.Sync(manager.Layout, map);
            _cutaway.Invalidate();
            BuildCameraBounds.Fit(cameraBounds, manager.Layout, _view.Space, _settings.CameraBoundsPadding);
        }

        private Transform Parent(Transform assigned) => assigned ? assigned : transform;
    }
}