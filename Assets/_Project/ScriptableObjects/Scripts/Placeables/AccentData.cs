// What decorations and lights share: they may also go on top of another item (if this item allows it).
using UnityEngine;

namespace WanderersGuild
{
    public abstract class AccentData : PlaceableData
    {
        [Tooltip("May also stand on another item that can hold items (a candle on a table).")]
        [SerializeField] private bool canGoOnItems;

        public override bool CanGoOnItems => canGoOnItems;

#if UNITY_EDITOR
        // Editor-only: the Build Studio and the item self-test.
        public void SetCanGoOnItems(bool value) => canGoOnItems = value;
#endif
    }
}