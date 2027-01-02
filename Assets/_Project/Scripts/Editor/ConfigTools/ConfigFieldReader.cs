// Lists a config section's fields for the search: every visible serialized property, nested classes included, arrays
// as one field (their elements aren't listed).
using System.Collections.Generic;
using UnityEditor;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public static class ConfigFieldReader
    {
        private const string ScriptField = "m_Script";
        private const int MaxDepth = 8;

        public static List<ConfigField> Read(Object section)
        {
            var fields = new List<ConfigField>();
            var labels = new string[MaxDepth + 1]; // NOTE: labels[d] = the last label seen at depth d, for "Parent › Child".

            using var serialized = new SerializedObject(section);
            var property = serialized.GetIterator();
            var enterChildren = true;

            while (property.NextVisible(enterChildren))
            {
                // NOTE: Step into nested classes/structs on the next call; never into arrays, strings or Unity types.
                enterChildren = property.propertyType == SerializedPropertyType.Generic && !property.isArray &&
                                property.depth < MaxDepth;

                if (property.propertyPath == ScriptField)
                    continue;

                var depth = property.depth;
                labels[depth] = property.displayName;
                fields.Add(new ConfigField(property.propertyPath, property.displayName, Parents(labels, depth)));
            }
            return fields;
        }

        private static string Parents(string[] labels, int depth) =>
            depth == 0 ? string.Empty : string.Join(" › ", labels, 0, depth);
    }
}