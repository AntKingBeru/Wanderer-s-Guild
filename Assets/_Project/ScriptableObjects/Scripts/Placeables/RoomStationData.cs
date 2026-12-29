// A room station (the heart of a room — the room's type comes from it): its room type, room size limits and rank-up costs.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: The room type is for code and editor tools only — the player never sees it; they just find that a station of
    // another type can't join a room that already has one.
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Room Station", fileName = "RoomStation")]
    public class RoomStationData : PlaceableData
    {
        [Header("Room")]
        [Tooltip("The kind of room it makes. Stations share a room only when they share this.")]
        [SerializeField] private RoomType roomType = RoomType.None;
        [SerializeField] private bool hasMinRoomSize;
        [Tooltip("Smallest room (width × depth in cells, either way round) it works in.")]
        [SerializeField] private Vector2Int minRoomSize = new Vector2Int(4, 4);
        [SerializeField] private bool hasMaxRoomSize;
        [Tooltip("Largest room (width × depth in cells, either way round) it works in.")]
        [SerializeField] private Vector2Int maxRoomSize = new Vector2Int(12, 12);

        [Header("Ranks")]
        [Tooltip("Gold for each rank-up, in order (element 0 = its unlock rank → the next). Capped by the guild's rank.")]
        [SerializeField] private long[] rankUpCosts = Array.Empty<long>();

        public override PlaceableKind Kind => PlaceableKind.RoomStation;
        public RoomType RoomType => roomType;
        public bool HasMinRoomSize => hasMinRoomSize;
        public Vector2Int MinRoomSize => minRoomSize;
        public bool HasMaxRoomSize => hasMaxRoomSize;
        public Vector2Int MaxRoomSize => maxRoomSize;
        public override IReadOnlyList<long> RankUpCosts => rankUpCosts ?? Array.Empty<long>();

#if UNITY_EDITOR
        // Editor-only: the Build Studio (and the item self-test) writes the station's own fields at once.
        public void ApplyStation(RoomType type, bool hasMin, Vector2Int min, bool hasMax, Vector2Int max, long[] costs)
        {
            roomType = type;
            hasMinRoomSize = hasMin;
            minRoomSize = min;
            hasMaxRoomSize = hasMax;
            maxRoomSize = max;
            rankUpCosts = costs ?? Array.Empty<long>();
        }
#endif
    }
}