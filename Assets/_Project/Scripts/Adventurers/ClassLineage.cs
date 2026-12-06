// Class lineage (pure): which class each upgraded class comes from, and the rank, level and class growth an arrival of an
// upgraded class should have (as if they had climbed every class before it and just upgraded).
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ClassLineage
    {
        private const int MaxDepth = 8;
        private static bool _warnedCycle;

        // upgraded class id → the class it upgrades from. NOTE: Classes whose "upgrades from" isn't an existing class are left
        // out (they count as base classes).
        public static Dictionary<string, ClassData> PredecessorMap(IReadOnlyList<ClassData> classes)
        {
            Dictionary<string, ClassData> byId = new();
            foreach (var classData in classes)
            {
                if (classData != null && !string.IsNullOrEmpty(classData.Id))
                    byId.TryAdd(classData.Id, classData);
            }

            Dictionary<string, ClassData> map = new();
            foreach (var classData in byId.Values)
            {
                if (!classData.IsBaseClass && byId.TryGetValue(classData.UpgradesFromId, out var from) && from != classData)
                    map[classData.Id] = from;
            }
            return map;
        }

        // Rank, level and class growth for an arrival of this class. A base class: (F, 1, one level of its growth).
        // NOTE: Walks the chain back to its base class (max 8 steps — a loop stops there, warned once), then climbs it: each
        // class from where the previous one stopped up to its max rank's level cap. They arrive at that cap, at the previous
        // class's max rank, with no levels in the arriving class yet.
        public static (GuildRank rank, int level, StatBlock classGrowth) ArrivalProfile(
            ClassData classData, IReadOnlyDictionary<string, ClassData> predecessorOf, AdventurerSettings settings)
        {
            List<ClassData> chain = new() { classData };
            var current = classData;
            while (predecessorOf.TryGetValue(current.Id, out var previous))
            {
                if (chain.Count >= MaxDepth || chain.Contains(previous))
                {
                    if (!_warnedCycle)
                    {
                        _warnedCycle = true;
                        Debug.LogWarning($"[ClassLineage] The upgrade chain leading to '{classData.Id}' loops or is too deep; stopping there.");
                    }
                    break;
                }
                chain.Add(previous);
                current = previous;
            }

            if (chain.Count == 1)
                return (GuildRank.F, 1, classData.Growth);

            chain.Reverse(); // Base class first, the arriving class last.
            StatBlock growth = default;
            var reached = 0;
            for (var i = 0; i < chain.Count - 1; i++)
            {
                var cap = settings.LevelCap(chain[i].MaxRank);
                var levels = Mathf.Max(0, cap - reached); // NOTE: Bad rank data can't give negative levels.
                growth += chain[i].Growth * levels;
                reached = Mathf.Max(reached, cap);
            }

            return (chain[^2].MaxRank, Mathf.Max(1, reached), growth);
        }
    }
}