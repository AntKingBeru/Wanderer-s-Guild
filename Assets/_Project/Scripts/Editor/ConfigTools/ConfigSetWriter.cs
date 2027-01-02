// Changes the Config Set's list from the editor: adds sections (kept sorted by asset path, so groups stay together), finds
// the section types it lacks, and saves it.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public static class ConfigSetWriter
    {
        // The set at ConfigAssets.SetPath, made (empty) when there's none.
        public static ConfigSet LoadOrCreate()
        {
            var set = AssetDatabase.LoadAssetAtPath<ConfigSet>(ConfigAssets.SetPath);
            return set ? set : ConfigAssets.Save(ScriptableObject.CreateInstance<ConfigSet>(), ConfigAssets.SetPath);
        }

        public static void Add(ConfigSet set, IEnumerable<ConfigSection> added)
        {
            var sections = set.Sections.Concat(added).Where(section => section).Distinct()
                .OrderBy(AssetDatabase.GetAssetPath, StringComparer.Ordinal).ToList();

            Undo.RecordObject(set, "Add Config Sections");
            set.SetSections(sections);
            EditorUtility.SetDirty(set);
            AssetDatabase.SaveAssetIfDirty(set);
        }

        // NOTE: Every concrete ConfigSection type the set has no asset for (e.g. a section added in code later).
        public static List<Type> MissingTypes(ConfigSet set)
        {
            var present = new HashSet<Type>(set.Sections.Where(section => section).Select(section => section.GetType()));
            return TypeCache.GetTypesDerivedFrom<ConfigSection>()
                .Where(type => !type.IsAbstract && !type.IsGenericTypeDefinition && !present.Contains(type))
                .OrderBy(type => type.Name, StringComparer.Ordinal).ToList();
        }

        // Adds an asset for each missing type (an existing one at its path, else code defaults). Returns how many were added.
        public static int CreateMissing(ConfigSet set)
        {
            var made = MissingTypes(set).Select(ConfigAssets.LoadOrCreate).ToList();
            if (made.Count > 0)
                Add(set, made);
            return made.Count;
        }
    }
}