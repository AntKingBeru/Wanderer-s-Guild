// Creates new adventurers — random arrivals (base classes + unlocked upgraded classes) and the fixed starting party — with
// name, level, class growth, wealth and their class's starter gear.
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace WanderersGuild
{
    public sealed class AdventurerFactory
    {
        private readonly AdventurerSettings _settings;
        private readonly IReadOnlyList<SpeciesData> _species;
        private readonly IReadOnlyList<ClassData> _baseClasses;
        private readonly IReadOnlyList<ClassData> _allClasses;
        private readonly Dictionary<string, ClassData> _predecessorOf;
        private readonly Func<string, bool> _isUnlocked;
        private readonly IReadOnlyDictionary<string, EquipmentData> _equipment;
        private readonly AdventurerNameGenerator _names;
        private readonly List<ClassData> _eligible = new();
        
        public AdventurerFactory(AdventurerSettings settings, IReadOnlyList<SpeciesData> species, IReadOnlyList<ClassData> baseClasses,
                                 IReadOnlyList<ClassData> allClasses, Func<string, bool> isUnlocked,
                                 IReadOnlyDictionary<string, EquipmentData> equipment)
        {
            _settings = settings;
            _species = species;
            _baseClasses = baseClasses;
            _allClasses = allClasses;
            _predecessorOf = ClassLineage.PredecessorMap(allClasses);
            _isUnlocked = isUnlocked;
            _equipment = equipment;
            _names = new AdventurerNameGenerator(settings.NameList, settings.MaxNameLength, settings.RecentNameMemory);
        }

        // A random arrival: random species, a random eligible class (each gated by its min rank, all equally likely). Base
        // classes arrive at rank F with a level by reputation; upgraded classes as if they had just upgraded (ClassLineage).
        // False when no species or no class qualifies.
        public bool TryCreate(int id, GuildRank guildRank, ReputationLevel reputation, long nowMinutes,
                              ICollection<string> takenNames, out Adventurer adventurer)
        {
            adventurer = null;
            FillEligible(guildRank);
            if (_species.Count == 0 || _eligible.Count == 0)
                return false;

            var species = _species[Random.Range(0, _species.Count)];
            var chosen = _eligible[Random.Range(0, _eligible.Count)];

            GuildRank rank;
            int level;
            StatBlock growth;
            if (_predecessorOf.ContainsKey(chosen.Id))
            {
                (rank, level, growth) = ClassLineage.ArrivalProfile(chosen, _predecessorOf, _settings);
            }
            else
            {
                rank = GuildRank.F;
                level = Random.Range(1, _settings.MaxArrivalLevel(reputation) + 1);
                growth = chosen.Growth * level;
            }

            adventurer = Build(id, _names.Next(species, takenNames), species, chosen, level, nowMinutes, rank, growth);
            return true;
        }

        // One of the new guild's starting adventurers (rank F, every level in the given class). False if the spec has no species
        // or class.
        public bool TryCreateStarting(int id, StartingAdventurerSpec spec, long nowMinutes, ICollection<string> takenNames,
                                      out Adventurer adventurer)
        {
            adventurer = null;
            if (!spec.IsValid)
                return false;

            var name = !string.IsNullOrWhiteSpace(spec.Name) && !takenNames.Contains(spec.Name.Trim())
                ? spec.Name.Trim()
                : _names.Next(spec.Species, takenNames);
            var level = Mathf.Clamp(spec.Level, 1, _settings.LevelCap(GuildRank.F));

            adventurer = Build(id, name, spec.Species, spec.Class, level, nowMinutes, GuildRank.F, spec.Class.Growth * level);
            return true;
        }

        // NOTE: Base classes are always in the pool; an upgraded class only once it's unlocked (someone upgraded into it).
        private void FillEligible(GuildRank guildRank)
        {
            _eligible.Clear();
            foreach (var classData in _baseClasses)
            {
                if (classData != null && classData.MinRank <= guildRank)
                    _eligible.Add(classData);
            }

            foreach (var classData in _allClasses)
            {
                if (classData == null || !_predecessorOf.ContainsKey(classData.Id))
                    continue;
                if (classData.MinRank <= guildRank && _isUnlocked != null && _isUnlocked(classData.Id))
                    _eligible.Add(classData);
            }
        }

        private Adventurer Build(int id, string name, SpeciesData species, ClassData classData, int level, long nowMinutes,
                                 GuildRank rank, StatBlock growth)
        {
            var wealthRange = _settings.WealthPerLevel;
            var wealth = Random.Range(wealthRange.x, wealthRange.y + 1) * level;
            var experience = _settings.Experience.ThresholdFor(level);
            var gear = StarterGear.For(classData, _equipment.Values).ToArray();

            return new Adventurer(id, name, species, classData, experience, rank, wealth, AdventurerStatus.Idle,
                                  nowMinutes, growth, _settings, equipment: gear);
        }
    }
}