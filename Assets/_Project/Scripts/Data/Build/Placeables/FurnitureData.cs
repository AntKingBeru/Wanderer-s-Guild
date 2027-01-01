// Furniture: enhances the room stations it lists when it stands in the same room (each in its own way — defined later), and
// ranks up like them.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Furniture can stand in any room; away from its stations it simply does nothing (FurnitureLinks.Works).
    [CreateAssetMenu(menuName = "Wanderer's Guild/Build/Furniture", fileName = "Furniture")]
    public class FurnitureData : PlaceableData
    {
        [Header("Stations")]
        [Tooltip("The room stations it enhances when it shares their room (behaviours come later).")]
        [SerializeField] private RoomStationData[] stations = Array.Empty<RoomStationData>();

        [Header("Ranks")]
        [Tooltip("Gold for each rank-up, in order (element 0 = its unlock rank → the next). Capped by the guild's rank.")]
        [SerializeField] private long[] rankUpCosts = Array.Empty<long>();

        public override PlaceableKind Kind => PlaceableKind.Furniture;
        public IReadOnlyList<RoomStationData> Stations => stations ?? Array.Empty<RoomStationData>();
        public override IReadOnlyList<long> RankUpCosts => rankUpCosts ?? Array.Empty<long>();

#if UNITY_EDITOR
        // Editor-only: the Build Studio (and the item self-test) writes the furniture's own fields at once.
        public void ApplyFurniture(RoomStationData[] helps, long[] costs)
        {
            stations = helps ?? Array.Empty<RoomStationData>();
            rankUpCosts = costs ?? Array.Empty<long>();
        }
#endif
    }
}