// Writes the hand-assigned icon on a ClassData / SpeciesData asset through its serialized "icon" field (the importer's
// ApplyImport never touches it), so the runtime classes need no editor setter.
using UnityEditor;
using UnityEngine;

namespace WanderersGuild.EditorTools.Studio
{
    public static class AssetIcon
    {
        // NOTE: The private field name in ClassData and SpeciesData — rename both together.
        private const string IconField = "icon";

        public static void Set(ScriptableObject asset, Sprite icon)
        {
            SerializedObject serialized = new(asset);
            var property = serialized.FindProperty(IconField);
            if (property == null)
            {
                Debug.LogWarning($"[Studio] '{asset.name}' has no '{IconField}' field — the icon wasn't saved.", asset);
                return;
            }

            property.objectReferenceValue = icon;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}