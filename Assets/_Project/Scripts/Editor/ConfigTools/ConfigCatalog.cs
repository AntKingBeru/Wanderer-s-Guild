// Every section of the Config Set as window entries, sorted by group then title.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class ConfigCatalog
    {
        private const string RootGroup = "General";
        private const string OutsideGroup = "Other";

        private ConfigCatalog(List<ConfigEntry> entries) => Entries = entries;

        public IReadOnlyList<ConfigEntry> Entries { get; }

        public static ConfigCatalog Empty { get; } = new(new List<ConfigEntry>());

        public static ConfigCatalog Build(ConfigSet set)
        {
            if (!set)
                return Empty;

            var entries = set.Sections.Where(section => section)
                .Select(section => new ConfigEntry(section, GroupOf(AssetDatabase.GetAssetPath(section))))
                .OrderBy(entry => entry.Group, StringComparer.Ordinal).ThenBy(entry => entry.Title, StringComparer.Ordinal)
                .ToList();
            return new ConfigCatalog(entries);
        }

        // "Assets/_Project/Data/Config/Build/BuildSettings.asset" → "Build"; right in Data/Config → "General".
        private static string GroupOf(string assetPath)
        {
            const string prefix = ConfigAssets.Root + "/";
            if (!assetPath.StartsWith(prefix, StringComparison.Ordinal))
                return OutsideGroup;

            var rest = assetPath[prefix.Length..];
            var slash = rest.IndexOf('/');
            return slash < 0 ? RootGroup : rest[..slash];
        }
    }
}