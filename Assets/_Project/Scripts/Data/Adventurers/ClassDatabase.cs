// The pool of every ClassData (written by the Data Studio): finds classes by id, lists the base classes and a class's upgrades.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(menuName = "Wanderer's Guild/Class Database", fileName = "ClassDatabase")]
    public class ClassDatabase : ScriptableObject
    {
        [SerializeField] private ClassData[] classes = Array.Empty<ClassData>();

        public IReadOnlyList<ClassData> Classes => classes ?? Array.Empty<ClassData>();

        // Usable classes by id. NOTE: Null entries and empty ids are skipped; for duplicate ids the first wins.
        public Dictionary<string, ClassData> BuildLookup() => DatabaseLookup.Build(Classes, nameof(ClassDatabase));

        // Classes adventurers can arrive as. NOTE: A class whose "upgrades from" names no existing class counts as a base class
        // (otherwise nobody could ever reach it).
        public List<ClassData> BaseClasses(IReadOnlyDictionary<string, ClassData> lookup) =>
            lookup.Values.Where(data => data.IsBaseClass || !lookup.ContainsKey(data.UpgradesFromId)).ToList();

        // The classes that upgrade from this one, by name.
        public static List<ClassData> UpgradesOf(string classId, IEnumerable<ClassData> classes) =>
            classes.Where(data => data != null && !data.IsBaseClass && data.UpgradesFromId == classId)
                .OrderBy(data => data.DisplayName, StringComparer.OrdinalIgnoreCase).ToList();

#if UNITY_EDITOR
        // Editor-only: the Data Studio replaces the list after each save.
        public void SetClasses(ClassData[] items) => classes = items ?? Array.Empty<ClassData>();
#endif
    }
}