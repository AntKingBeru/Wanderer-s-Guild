// Code-default stand-ins for sections missing from the Config Set, made and logged once per type so the game still runs.
using System;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class ConfigFallbacks
    {
        private static readonly Dictionary<Type, ConfigSection> Made = new();

        public static T For<T>() where T : ConfigSection
        {
            if (Made.TryGetValue(typeof(T), out var made) && made)
                return (T)made;

            Debug.LogError($"[Config] No {typeof(T).Name} asset in the Config Set — using its code defaults. " +
                           "Tools › Wanderer's Guild › Game Config › Create missing makes it.");

            // NOTE: Hidden and never saved — it's a stand-in, not an asset.
            var instance = ScriptableObject.CreateInstance<T>();
            instance.name = $"{typeof(T).Name} (defaults)";
            instance.hideFlags = HideFlags.HideAndDontSave;
            Made[typeof(T)] = instance;
            return instance;
        }
    }
}