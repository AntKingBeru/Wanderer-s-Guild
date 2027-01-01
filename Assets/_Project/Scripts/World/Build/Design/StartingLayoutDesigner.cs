// Design-scene helper for the starting layout: room part prefabs placed under Pieces Root are snapped, checked by the
// build rules and captured into a Starting Layout asset (its inspector has the buttons).
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Lives in a design scene only (not the game). Edit-mode tool — it does nothing at runtime.
    public class StartingLayoutDesigner : MonoBehaviour
    {
        [Tooltip("The GameConfig prefab — its Build settings (room parts, area, module size) and Build Views (floor, pillar).")]
        [SerializeField] private GameConfig config;
        [Tooltip("The asset Capture writes.")]
        [SerializeField] private StartingLayoutData target;
        [Tooltip("Same Grid setup as the Game scene: Cell Size 1, Cell Swizzle XZY.")]
        [SerializeField] private Grid grid;
        [Tooltip("Place room part prefab instances (from the room part assets) under this — nothing else.")]
        [SerializeField] private Transform piecesRoot;
        [Tooltip("Capture fills this with the floors and pillars the layout will get (cleared each time).")]
        [SerializeField] private Transform previewRoot;

        public GameConfig Config => config;
        public StartingLayoutData Target => target;
        public Grid Grid => grid;
        public Transform PiecesRoot => piecesRoot;
        public Transform PreviewRoot => previewRoot;
    }
}