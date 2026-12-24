// The room parts a new guild starts with (the office, no guild door) — captured from the design scene by the Starting
// Layout Designer, with one module per room it encloses (the home rooms).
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

        public IReadOnlyList<LayoutPieceEntry> Parts => parts ?? Array.Empty<LayoutPieceEntry>();
        public IReadOnlyList<Vector2Int> HomeModules => homeModules ?? Array.Empty<Vector2Int>();

#if UNITY_EDITOR
        // Editor-only: the designer's Capture replaces both lists.
        public void SetLayout(LayoutPieceEntry[] items, Vector2Int[] homes)
        {
            parts = items ?? Array.Empty<LayoutPieceEntry>();
            homeModules = homes ?? Array.Empty<Vector2Int>();
        }
#endif
    }
}