// Structs for the Guild system (Core/Structs/ holds one file per system).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    #region Guild
    // One guild rank's cumulative rank-point requirement and its display color.
    [Serializable]
    public struct RankDefinition
    {
        [SerializeField] private GuildRank rank;
        [SerializeField, Min(0)] private long pointsRequired;
        [SerializeField] private Color color;

        public RankDefinition(GuildRank rank, long pointsRequired, Color color)
        {
            this.rank = rank;
            this.pointsRequired = pointsRequired;
            this.color = color;
        }

        public GuildRank Rank => rank;
        public long PointsRequired => pointsRequired;
        public Color Color => color;
    }
    
    // One reputation level: the lowest value that counts as this level, and its display color.
    [Serializable]
    public struct ReputationLevelDefinition
    {
        [SerializeField] private ReputationLevel level;
        [SerializeField] private int minimumValue;
        [SerializeField] private Color color;

        public ReputationLevelDefinition(ReputationLevel level, int minimumValue, Color color)
        {
            this.level = level;
            this.minimumValue = minimumValue;
            this.color = color;
        }

        public ReputationLevel Level => level;
        public int MinimumValue => minimumValue;
        public Color Color => color;
    }
    #endregion
}
