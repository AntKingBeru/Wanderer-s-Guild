// Shows the guild's items in the world: spawns their models from ItemManager, keeps them in step with every item change
// (Observer), hides wall items the cutaway takes down and items the build tools hide, and outlines the items asked for.
using System.Collections.Generic;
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

        private readonly HashSet<int> _hidden = new();
        private readonly ItemOutlinePainter _outlines = new();
        private ItemWorldView _view;
        private ItemCutaway _cutaway;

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
            GameEventsRelay.OnItemRankChanged.AddListener(OnItemChanged);
            GameEventsRelay.OnRoomsChanged.AddListener(OnRoomsChanged);
            Refresh();
        }

        private void OnDestroy()
        {
            GameEventsRelay.OnItemPlaced.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemMoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemRemoved.RemoveListener(OnItemChanged);
            GameEventsRelay.OnItemRankChanged.RemoveListener(OnItemChanged);
            GameEventsRelay.OnRoomsChanged.RemoveListener(OnRoomsChanged);
            _outlines.Clear();
        }

        // NOTE: Outlines (ItemHighlights — e.g. a member's bed) follow the models every frame, so a model made again after a
        // move or a rank-up gets its outline back at once.
        private void LateUpdate()
        {
            Repaint();
            _outlines.Update(_view, ItemManager.Instance.Items);
        }

        // Hides these items' models until the next SetHidden / ClearHidden (the item picked up and what's on it, or the item
        // the Remove tool points at). Applied at once — no frame with both the model and its ghost.
        public void SetHidden(IEnumerable<int> itemIds)
        {
            _hidden.Clear();
            foreach (var id in itemIds)
                _hidden.Add(id);
            _cutaway?.Invalidate();
            Repaint();
        }

        public void ClearHidden()
        {
            if (_hidden.Count == 0)
                return;
            _hidden.Clear();
            _cutaway?.Invalidate();
            Repaint();
        }

        // NOTE: A move raises one event per item carried along — syncing again is a no-op for models already right. A rank-up
        // makes a new item object, so its model is made again (ready for rank-specific models later).
        private void OnItemChanged(PlacedItem _) => Refresh();

        private void OnRoomsChanged(RoomMap _) => _cutaway.Invalidate();

        private void Refresh()
        {
            _view.Sync(ItemManager.Instance.Items);
            _cutaway.Invalidate();
        }

        private void Repaint()
        {
            if (_view == null)
                return;
            var view = viewCamera ? viewCamera : Camera.main;
            if (!view)
                return;
            var build = BuildManager.Instance;
            _cutaway.Update(view.transform.forward, build.Layout, build.Rooms, ItemManager.Instance.Items, _view, _hidden);
        }
    }
}