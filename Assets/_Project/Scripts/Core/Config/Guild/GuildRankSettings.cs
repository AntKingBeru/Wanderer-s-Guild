// Config section for Guild: its values are the GuildRankSettings asset in Data/Config/Guild, edited in the Game Config window.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public class GuildRankSettings : ConfigSection
    {
        // NOTE: Built-in fallback, used if the configured list is invalid.
        private static readonly RankDefinition[] Defaults =
        {
            new(GuildRank.F, 0, new Color32(150, 150, 150, 255)),
            new(GuildRank.E, 60, new Color32(96, 184, 88, 255)),
            new(GuildRank.D, 200, new Color32(64, 176, 168, 255)),
            new(GuildRank.C, 600, new Color32(72, 120, 216, 255)),
            new(GuildRank.B, 1800, new Color32(152, 88, 200, 255)),
            new(GuildRank.A, 5320, new Color32(232, 136, 56, 255)),
            new(GuildRank.S, 15240, new Color32(232, 200, 72, 255)),
            new(GuildRank.National, 42120, new Color32(200, 40, 56, 255))
        };

        [Tooltip("One entry per rank, F → National, with cumulative points required (F must be 0, strictly ascending) and its colour.")]
        [SerializeField] private RankDefinition[] ranks = (RankDefinition[])Defaults.Clone();

        private RankDefinition[] _validated;

        // The validated rank table (falls back to the defaults, with a warning, if the configured one is invalid).
        public IReadOnlyList<RankDefinition> Ranks => _validated ??= Validate();
        // NOTE: Rebuilt after an inspector edit (ConfigSection calls this on load and after every edit).
        protected override void ClearCaches() => _validated = null;

        public GuildRank Highest => Ranks[^1].Rank;

        public long PointsFor(GuildRank rank) => Ranks[(int)rank].PointsRequired;
        public Color ColorOf(GuildRank rank) => Ranks[(int)rank].Color;

        public bool TryGetNext(GuildRank rank, out GuildRank next)
        {
            var index = (int)rank + 1;
            next = index < Ranks.Count ? Ranks[index].Rank : rank;
            return index < Ranks.Count;
        }

        // NOTE: Entry "i" must be rank "i", F must need 0 points and requirements must strictly rise — the lookup relies on it.
        private RankDefinition[] Validate()
        {
            var count = Enum.GetValues(typeof(GuildRank)).Length;
            var valid = ranks != null && ranks.Length == count && ranks[0].PointsRequired == 0;

            for (var i = 0; valid && i < count; i++)
            {
                valid = (int)ranks[i].Rank == i && (i == 0 || ranks[i].PointsRequired > ranks[i - 1].PointsRequired);
            }

            if (valid)
                return ranks;

            Debug.LogWarning("[GuildRankSettings] The rank table must list every rank F → National in order, F at 0 points, " +
                             "strictly ascending; using the defaults.");
            return Defaults;
        }
    }
}
