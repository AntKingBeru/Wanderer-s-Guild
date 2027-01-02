// Moved out of GameConfig.cs with the config split (Adventurers) — unchanged.
using System;
using UnityEngine;

namespace WanderersGuild
{
    // Cumulative XP needed for each level (index 0 = level 1 = 0 XP). Default: the D&D 5e table, cap 20.
    [Serializable]
    public class ExperienceTable
    {
        [Tooltip("XP from level 1 to 2. Each later level costs Growth times the one before (rounded to 10).")]
        [SerializeField, Min(1)] private long firstLevelXp = 100;
        [SerializeField, Range(1f, 1.2f)] private float growth = 1.055f;
        [Tooltip("The highest level (each rank's cap is in Adventurers › Level Cap By Rank).")]
        [SerializeField, Range(2, 200)] private int maxLevel = 99;

        // NOTE: Built once from the values above; AdventurerSettings clears it after an inspector edit.
        [NonSerialized] private long[] _table;

        private long[] Table => _table ??= Build();
        
        // Drops the built table (called by AdventurerSettings.ClearCaches).
        public void ClearCache() => _table = null;

        public int MaxLevel => Table.Length;

        // Total XP at which the level starts (clamped to 1…MaxLevel).
        public long ThresholdFor(int level) => Table[Mathf.Clamp(level, 1, MaxLevel) - 1];

        // The highest level whose threshold the XP reaches.
        public int LevelFor(long experience)
        {
            var table = Table;
            var level = 1;
            while (level < table.Length && experience >= table[level])
                level++;
            return level;
        }

        // Progress from this level's threshold to the next (0–1); 1 at the highest level.
        public float Progress(long experience)
        {
            var level = LevelFor(experience);
            if (level >= MaxLevel)
                return 1f;

            var from = ThresholdFor(level);
            var to = ThresholdFor(level + 1);
            return Mathf.Clamp01((float)(experience - from) / (to - from));
        }

        // Level 1 at 0 XP, then + round10(first × growth^(level − 1)) per level (at least 10).
        private long[] Build()
        {
            var count = Mathf.Max(2, maxLevel);
            var table = new long[count];
            for (var level = 1; level < count; level++)
            {
                var step = Math.Round(Math.Max(1L, firstLevelXp) * Math.Pow(growth, level - 1) / 10d) * 10d;
                table[level] = table[level - 1] + Math.Max(10L, (long)step);
            }
            return table;
        }
    }
}
