// Shows the guild's items in the world: spawns their models from ItemManager, keeps them in step with every item change
// (Observer), and hides wall items on walls the cutaway takes down.
using UnityEngine;

namespace WanderersGuild
{
    public class ItemWorldPresenter : MonoBehaviour
    {
        [Tooltip("Unity Grid with Cell Size 1 and Cell Swizzle XZY — the same grid the build presenter uses.")]
        [SerializeField] private Grid grid;
        [Tooltip("Spawned item models go under this. Empty = this object.")]
        [SerializeField] private Transform itemsParent;
        [Tooltip("The camera the cutaway follows. Empty = the main camera.")]
        [SerializeField] private Camera viewCamera;

        private ItemWorldView _view;
        private ItemCutaway _cutaway;

        // NOTE: The tools hide the model of the item being moved through this.
        public ItemWorldView View => _view;

        private void Start()
        {
            if (!ItemManager.HasInstance || !BuildManager.HasInstance || !grid)
            {
                Debug.LogError("[ItemWorldPresenter] Needs an ItemManager and a BuildManager in the scene and a Grid assigned.", this);
                enabled = false;
                return;
            }

            var settings = GameConfig.Instance.BuildViews;
            var space = new BuildWorldSpace(grid, BuildManager.Instance.Grid);
            _view = new ItemWorldView(new ItemSpawner(space, settings), itemsParent ? itemsParent : transform);
            _cutaway = new ItemCutaway(settings);

            GameEventsRelay.OnItemPlaced.AddListener(OnItemChanged);
            GameEventsRelay.OnItemMoved.AddListener(OnItemChanged);
            GameEventsRelay.OnItemRemoved.AddListener(OnItemChanged);
            GameEventsRelay.OnRoomsChanged.AddListener(OnRoomsChanged);
            Refresh();
        }

        private void OnDestroy()
        {
            GameEventsRelay.OnItemPlaced.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemMoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemRemoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnRoomsChanged.RemoveListener(OnRoomsChanged);
        }

        private void LateUpdate()
        {
            var view = viewCamera ? viewCamera : Camera.main;
            if (!view)
                return;
            var build = BuildManager.Instance;
            _cutaway.Update(view.transform.forward, build.Layout, build.Rooms, ItemManager.Instance.Items, _view);
        }

        // NOTE: A move raises one event per item carried along — syncing again is a no-op for models already right.
        private void OnItemChanged(PlacedItem _) => Refresh();

        private void OnRoomsChanged(RoomMap _) => _cutaway.Invalidate();

        private void Refresh()
        {
            _view.Sync(ItemManager.Instance.Items);
            _cutaway.Invalidate();
        }
    }
}