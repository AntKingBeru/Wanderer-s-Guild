// The room parts and items a new guild starts with (the office, no guild door) — captured from the design scene by the
// Starting Layout Designer, with one module per room it encloses (the home rooms).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Starting Layout", fileName = "StartingLayout")]
    public class StartingLayoutData : ScriptableObject
    {
        [Tooltip("Written by the Starting Layout Designer's Capture button — edit the design scene, not this list.")]
        [SerializeField] private LayoutPieceEntry[] parts = Array.Empty<LayoutPieceEntry>();

        [Tooltip("One module per room the layout encloses (written by Capture). Those rooms are usable before the guild door " +
                 "exists; rooms are reached from the guild door once it does.")]
        [SerializeField] private Vector2Int[] homeModules = Array.Empty<Vector2Int>();

        [Tooltip("Written by Capture: the room stations, furniture, decorations and lights, hosts before what stands on them.")]
        [SerializeField] private LayoutItemEntry[] items = Array.Empty<LayoutItemEntry>();

        public IReadOnlyList<LayoutPieceEntry> Parts => parts ?? Array.Empty<LayoutPieceEntry>();
        public IReadOnlyList<LayoutItemEntry> Items => items ?? Array.Empty<LayoutItemEntry>();
        public IReadOnlyList<Vector2Int> HomeModules => homeModules ?? Array.Empty<Vector2Int>();

#if UNITY_EDITOR
        // Editor-only: the designer's Capture replaces every list.
        public void SetLayout(LayoutPieceEntry[] pieces, Vector2Int[] homes, LayoutItemEntry[] startItems)
        {
            parts = pieces ?? Array.Empty<LayoutPieceEntry>();
            homeModules = homes ?? Array.Empty<Vector2Int>();
            items = startItems ?? Array.Empty<LayoutItemEntry>();
        }
#endif
    }
}