// The pool of every item asset (hand-made until the Build Studio); finds items by id.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Placeable Database", fileName = "PlaceableDatabase")]
    public class PlaceableDatabase : ScriptableObject
    {
        [SerializeField] private PlaceableData[] items = Array.Empty<PlaceableData>();

        public IReadOnlyList<PlaceableData> Items => items ?? Array.Empty<PlaceableData>();

        // Usable items by id. NOTE: Null entries and empty ids are skipped; for duplicate ids the first wins.
        public Dictionary<string, PlaceableData> BuildLookup() => DatabaseLookup.Build(Items, nameof(PlaceableDatabase));

#if UNITY_EDITOR
        // Editor-only: the Build Studio replaces the list.
        public void SetItems(PlaceableData[] list) => items = list ?? Array.Empty<PlaceableData>();
#endif
    }
}