// Finds GameConfig's settings sections by reflection: its own serialized fields whose type is a [Serializable] class.
using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ConfigSectionFields
    {
        // NOTE: DeclaredOnly — the Singleton base's fields aren't sections. Arrays, lists and strings are skipped.
        public static IEnumerable<FieldInfo> Of(Type owner)
        {
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            foreach (var field in owner.GetFields(flags))
            {
                var type = field.FieldType;
                var serialized = field.IsPublic || field.IsDefined(typeof(SerializeField), false);
                if (serialized && type.IsClass && !type.IsArray && !type.IsGenericType && type != typeof(string) &&
                    !typeof(UnityEngine.Object).IsAssignableFrom(type) && type.IsDefined(typeof(SerializableAttribute), false))
                    yield return field;
            }
        }
    }
}