// The pool of every room part asset (hand-made until the Build Studio); finds parts by id.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Room Part Database", fileName = "RoomPartDatabase")]
    public class RoomPartDatabase : ScriptableObject
    {
        [SerializeField] private RoomPartData[] parts = Array.Empty<RoomPartData>();

        public IReadOnlyList<RoomPartData> Parts => parts ?? Array.Empty<RoomPartData>();

        // Usable parts by id. NOTE: Null entries and empty ids are skipped; for duplicate ids the first wins.
        public Dictionary<string, RoomPartData> BuildLookup() => DatabaseLookup.Build(Parts, nameof(RoomPartDatabase));

#if UNITY_EDITOR
        // Editor-only: the Build Studio replaces the list.
        public void SetParts(RoomPartData[] items) => parts = items ?? Array.Empty<RoomPartData>();
#endif
    }
}