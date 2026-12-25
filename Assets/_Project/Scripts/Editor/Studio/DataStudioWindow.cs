// The Data Studio (Tools › Wanderer's Guild › Data Studio): one window with a tab per data type — Requests now; Classes, Species
// and Equipment join as they're built. Each tab keeps its own draft while you switch.
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    // NOTE: Composite — the window owns the tabs and passes its events (focus, project / Play Mode changes, the close prompt) on.
    // Tabs are [Serializable] fields so their drafts survive script reloads; add a field + a line in AllTabs per new studio.
    public sealed class DataStudioWindow : EditorWindow
    {
        [SerializeField] private RequestStudioTab requests = new();
        [SerializeField] private ClassStudioTab classes = new();
        [SerializeField] private SpeciesStudioTab species = new();
        [SerializeField] private EquipmentStudioTab equipment = new();
        [SerializeField] private int selectedTab;

        private readonly List<IStudioTab> _tabs = new();
        private readonly List<ToolbarToggle> _toggles = new();
        private readonly List<VisualElement> _pages = new();

        [MenuItem(DataStudioConfig.MenuPath)]
        private static void Open() => GetWindow<DataStudioWindow>("Data Studio");

        private void OnEnable()
        {
            EditorApplication.projectChanged += OnProjectChanged;
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private void OnDisable()
        {
            EditorApplication.projectChanged -= OnProjectChanged;
            EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        }

        // The tabs in toolbar order.
        private IEnumerable<IStudioTab> AllTabs()
        {
            yield return requests ??= new RequestStudioTab();
            yield return classes ??= new ClassStudioTab();
            yield return species ??= new SpeciesStudioTab();
            yield return equipment ??= new EquipmentStudioTab();
        }

        private void CreateGUI()
        {
            _tabs.Clear();
            _toggles.Clear();
            _pages.Clear();
            _tabs.AddRange(AllTabs());

            Toolbar bar = new();
            VisualElement pages = new() { style = { flexGrow = 1 } };
            for (var i = 0; i < _tabs.Count; i++)
            {
                var index = i;
                ToolbarToggle toggle = new() { text = _tabs[i].Title };
                toggle.RegisterValueChangedCallback(evt => OnToggled(index, evt.newValue));
                bar.Add(toggle);
                _toggles.Add(toggle);

                var page = _tabs[i].Build(RefreshState);
                page.style.flexGrow = 1;
                pages.Add(page);
                _pages.Add(page);
            }

            rootVisualElement.Add(bar);
            rootVisualElement.Add(pages);
            Select(Mathf.Clamp(selectedTab, 0, _tabs.Count - 1));
            RefreshState();
        }

        // NOTE: Only the open tab is told — the others refresh when they're shown (Select).
        private void OnFocus()
        {
            if (selectedTab >= 0 && selectedTab < _pages.Count)
                _tabs[selectedTab].OnFocused();
        }

        // Unity's close prompt → Save every tab with changes. NOTE: If any can't save (invalid, Play Mode), the window stays open.
        public override void SaveChanges()
        {
            var allSaved = true;
            foreach (var tab in _tabs)
            {
                if (tab.IsDirty)
                    allSaved &= tab.TrySave();
            }

            RefreshState();
            if (allSaved)
                base.SaveChanges();
        }

        private void OnToggled(int index, bool on)
        {
            if (on)
                Select(index);
            else if (index == selectedTab)
                _toggles[index].SetValueWithoutNotify(true); // NOTE: The open tab can't be switched off.
        }

        private void Select(int index)
        {
            if (index < 0 || index >= _pages.Count)
                return;

            selectedTab = index;
            for (var i = 0; i < _pages.Count; i++)
            {
                _pages[i].style.display = i == index ? DisplayStyle.Flex : DisplayStyle.None;
                _toggles[i].SetValueWithoutNotify(i == index);
            }
            _tabs[index].OnFocused();
        }

        // Tab labels get " *" while they have unsaved changes; the close prompt lists them all.
        // NOTE: Tabs call this while being built, before every toggle exists — only existing toggles are labeled.
        private void RefreshState()
        {
            List<string> dirty = new();
            for (var i = 0; i < _tabs.Count; i++)
            {
                var isDirty = _tabs[i].IsDirty;
                if (isDirty)
                    dirty.Add(_tabs[i].DirtyLabel);
                if (i < _toggles.Count)
                    _toggles[i].text = isDirty ? $"{_tabs[i].Title} *" : _tabs[i].Title;
            }

            hasUnsavedChanges = dirty.Count > 0;
            saveChangesMessage = $"Unsaved changes: {string.Join(", ", dirty)}. Save them?";
        }

        private void OnProjectChanged()
        {
            foreach (var tab in _tabs)
                tab.OnProjectChanged();
            RefreshState();
        }

        private void OnPlayModeChanged(PlayModeStateChange _)
        {
            foreach (var tab in _tabs)
                tab.OnPlayModeChanged();
            RefreshState();
        }
    }
}