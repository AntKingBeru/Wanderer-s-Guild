// A room station (the heart of a room — its type and name come from it): room size limits and rank-up costs.
using System;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: The room rules these fields drive (type, name, size limits, rank-ups) come in 3e.
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Room Station", fileName = "RoomStation")]
    public class RoomStationData : PlaceableData
    {
        [Header("Room")]
        [Tooltip("The room it makes (stations can share a room only if they share this name).")]
        [SerializeField] private string roomName;
        [SerializeField] private bool hasMinRoomSize;
        [Tooltip("Smallest room (width × depth in cells) it works in.")]
        [SerializeField] private Vector2Int minRoomSize = new(4, 4);
        [SerializeField] private bool hasMaxRoomSize;
        [Tooltip("Largest room (width × depth in cells) it works in.")]
        [SerializeField] private Vector2Int maxRoomSize = new(12, 12);

        [Header("Ranks")]
        [Tooltip("Gold for each rank-up, in order (element 0 = rank 1 → 2). Capped by the guild's rank.")]
        [SerializeField] private long[] rankUpCosts = Array.Empty<long>();

        public override PlaceableKind Kind => PlaceableKind.RoomStation;
        public string RoomName => roomName;
        public bool HasMinRoomSize => hasMinRoomSize;
        public Vector2Int MinRoomSize => minRoomSize;
        public bool HasMaxRoomSize => hasMaxRoomSize;
        public Vector2Int MaxRoomSize => maxRoomSize;
        public long[] RankUpCosts => rankUpCosts ?? Array.Empty<long>();
    }
}