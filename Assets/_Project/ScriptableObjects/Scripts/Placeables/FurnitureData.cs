// Furniture: enhances room stations (each in its own way — defined later) and ranks up like them.
using System;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Furniture", fileName = "Furniture")]
    public class FurnitureData : PlaceableData
    {
        [Header("Stations")]
        [Tooltip("The room stations it enhances (behaviours come later).")]
        [SerializeField] private RoomStationData[] stations = Array.Empty<RoomStationData>();

        [Header("Ranks")]
        [Tooltip("Gold for each rank-up, in order (element 0 = rank 1 → 2). Capped by the guild's rank.")]
        [SerializeField] private long[] rankUpCosts = Array.Empty<long>();

        public override PlaceableKind Kind => PlaceableKind.Furniture;
        public RoomStationData[] Stations => stations ?? Array.Empty<RoomStationData>();
        public long[] RankUpCosts => rankUpCosts ?? Array.Empty<long>();
    }
}