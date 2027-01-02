// Base of every game config section: one asset per section in Data/Config/<Group>/, found by GameConfig through its type.
using UnityEngine;

namespace WanderersGuild
{
    public abstract class ConfigSection : ScriptableObject
    {
        // NOTE: Sections that cache values built from their fields clear them here. An asset outlives Play Mode (the old
        // component didn't), so without this an inspector edit wouldn't show until the next script reload.
        protected virtual void ClearCaches() { }

        protected virtual void OnEnable() => ClearCaches();

        // Editor only: after every inspector edit and undo.
        protected virtual void OnValidate() => ClearCaches();
    }
}