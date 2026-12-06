// One tab of the Data Studio window: builds its UI once per window, reports unsaved changes, and reacts to the window's focus,
// project and Play Mode events.
using System;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public interface IStudioTab
    {
        string Title { get; }
        bool IsDirty { get; }

        // What the close prompt names, e.g. "request 'Wolves at Mill'".
        string DirtyLabel { get; }

        // NOTE: Called once per window (again after a script reload). onStateChanged = the dirty state may have changed.
        VisualElement Build(Action onStateChanged);

        void OnFocused();
        void OnProjectChanged();
        void OnPlayModeChanged();

        // Saves the open draft (the window's close prompt). False = invalid or Play Mode — the window stays open.
        bool TrySave();
    }
}