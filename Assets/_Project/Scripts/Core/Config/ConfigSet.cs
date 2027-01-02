// The list of every game config section asset, and where GameConfig (and the editor tools) look a section up by its type.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    [CreateAssetMenu(fileName = "ConfigSet", menuName = "Wanderer's Guild/Config/Config Set")]
    public sealed class ConfigSet : ScriptableObject
    {
        [Tooltip("One asset per section type. Tools › Wanderer's Guild › Game Config lists, searches and edits them.")]
        [SerializeField] private List<ConfigSection> sections = new();

        private ConfigLookup _lookup; // NOTE: Built on first use; dropped whenever the list may have changed.

        public IReadOnlyList<ConfigSection> Sections => sections;

        // The section of type T. NOTE: A missing one logs an error once and returns its code defaults, so nothing breaks.
        public T Get<T>() where T : ConfigSection => Lookup.Get<T>();

        // Like Get, without the defaults: false when the set has no T.
        public bool TryGet<T>(out T section) where T : ConfigSection => Lookup.TryGet(out section);

        private ConfigLookup Lookup => _lookup ??= new ConfigLookup(sections, name);

        private void OnEnable() => _lookup = null;

        private void OnValidate() => _lookup = null; // the list was edited in the inspector

#if UNITY_EDITOR
        // Editor tools only (importer, Game Config window): replaces the list.
        public void SetSections(IEnumerable<ConfigSection> list)
        {
            sections = new List<ConfigSection>(list);
            _lookup = null;
        }
#endif
    }
}