// Edit-Mode access to the game config for editor tools: finds the Config Set asset (GameConfig has no instance outside
// Play Mode) and reads sections from it.
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public static class EditorConfig
    {
        private static ConfigSet _set;

        // NOTE: Found once, then cached until it's deleted (or Refind is called).
        public static ConfigSet Set => _set ? _set : _set = Find();

        // The section of type T, or its code defaults (logged once) when there's no set or no such asset.
        public static T Get<T>() where T : ConfigSection => Set ? Set.Get<T>() : ConfigFallbacks.For<T>();

        // False (nothing logged) when there's no set or no such asset.
        public static bool TryGet<T>(out T section) where T : ConfigSection
        {
            section = null;
            return Set && Set.TryGet(out section);
        }

        // Drops the cache and looks again (the Game Config window's Reload).
        public static ConfigSet Refind()
        {
            _set = null;
            return Set;
        }

        private static ConfigSet Find()
        {
            var guids = AssetDatabase.FindAssets("t:ConfigSet");
            if (guids.Length == 0)
                return null;

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            if (guids.Length > 1)
                Debug.LogWarning($"[Config] {guids.Length} Config Set assets found — the editor tools use {path}.");
            return AssetDatabase.LoadAssetAtPath<ConfigSet>(path);
        }
    }
}