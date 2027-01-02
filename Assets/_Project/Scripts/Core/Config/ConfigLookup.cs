// Finds a config section by its type: a dictionary built once from the set's list, with code defaults standing in for
// a missing section.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class ConfigLookup
    {
        private readonly Dictionary<Type, ConfigSection> _byType = new();

        public ConfigLookup(IEnumerable<ConfigSection> sections, string owner)
        {
            foreach (var section in sections)
            {
                if (!section)
                    continue;

                var type = section.GetType();
                if (!_byType.TryAdd(type, section))
                    Debug.LogWarning($"[Config] {owner} lists two {type.Name} assets — using {_byType[type].name}.", section);
            }
        }

        public T Get<T>() where T : ConfigSection => TryGet(out T section) ? section : ConfigFallbacks.For<T>();

        // NOTE: Exact type only. A section asset deleted while the editor runs counts as missing.
        public bool TryGet<T>(out T section) where T : ConfigSection
        {
            if (_byType.TryGetValue(typeof(T), out var found) && found)
            {
                section = (T)found;
                return true;
            }

            section = null;
            return false;
        }
    }
}