// Tools › Wanderer's Guild › Game Config: every config section in one window — search by section or field name on the left,
// edit the chosen section on the right. Offers to make the section assets the Config Set lacks.
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.ConfigTools
{
    public sealed class GameConfigWindow : EditorWindow
    {
        private const float RowHeight = 18f;
        private const float ListWidth = 280f;

        private readonly List<ConfigRow> _rows = new();
        private ConfigCatalog _catalog = ConfigCatalog.Empty;
        private ToolbarSearchField _search;
        private ListView _list;
        private ConfigSectionPane _pane;
        private HelpBox _notice;
        private Button _createMissing;
        private HelpBox _playModeNote;

        [MenuItem("Tools/Wanderer's Guild/Game Config")]
        public static void Open() => GetWindow<GameConfigWindow>("Game Config");

        private void OnEnable() => EditorApplication.playModeStateChanged += OnPlayModeChanged;

        private void OnDisable() => EditorApplication.playModeStateChanged -= OnPlayModeChanged;

        private void CreateGUI()
        {
            var toolbar = new Toolbar();
            _search = new ToolbarSearchField { style = { flexGrow = 1, width = StyleKeyword.Auto } };
            _search.RegisterValueChangedCallback(_ => RefreshRows());
            toolbar.Add(_search);
            toolbar.Add(new ToolbarButton(Reload) { text = "Reload" });

            _notice = new HelpBox(string.Empty, HelpBoxMessageType.Warning);
            _createMissing = new Button(CreateMissing) { text = "Create missing" };
            _notice.Add(_createMissing);
            _playModeNote = new HelpBox("Play Mode: edits change the assets themselves and stay after you stop.", HelpBoxMessageType.Info);

            _list = new ListView(_rows, RowHeight, () => new Label(), BindRow)
            {
                selectionType = SelectionType.Single,
                style = { flexGrow = 1 }
            };
            _list.selectionChanged += OnSelectionChanged;

            // NOTE: TwoPaneSplitView takes exactly two children.
            var left = new VisualElement { style = { flexGrow = 1, minWidth = 160 } };
            left.Add(_list);
            _pane = new ConfigSectionPane { style = { minWidth = 240 } };
            var split = new TwoPaneSplitView(0, ListWidth, TwoPaneSplitViewOrientation.Horizontal) { style = { flexGrow = 1 } };
            split.Add(left);
            split.Add(_pane);

            rootVisualElement.Add(toolbar);
            rootVisualElement.Add(_notice);
            rootVisualElement.Add(_playModeNote);
            rootVisualElement.Add(split);

            Reload();
            rootVisualElement.schedule.Execute(() => _search.Focus());
        }

        // NOTE: Finds the Config Set again and rebuilds everything (after assets were added, moved or renamed).
        private void Reload()
        {
            var set = EditorConfig.Refind();
            _catalog = ConfigCatalog.Build(set);
            UpdateNotices(set);
            RefreshRows();
            _pane.Show(null, null);
        }

        private void RefreshRows()
        {
            _rows.Clear();
            _rows.AddRange(ConfigSearch.Rows(_catalog, _search.value));
            _list.ClearSelection();
            _list.Rebuild();
        }

        private void UpdateNotices(ConfigSet set)
        {
            var missing = set ? ConfigSetWriter.MissingTypes(set).Count : 0;
            if (!set)
                _notice.text = "No Config Set found. Run Tools › Wanderer's Guild › Cleanup › Import Game Config (Session C2).";
            else if (missing > 0)
                _notice.text = $"The Config Set has no asset for {missing} section type(s) — the game uses their code defaults.";

            Display(_notice, !set || missing > 0);
            Display(_createMissing, set && missing > 0);
            Display(_playModeNote, EditorApplication.isPlaying);
        }

        private void CreateMissing()
        {
            var set = EditorConfig.Set;
            if (!set)
                return;

            var made = ConfigSetWriter.CreateMissing(set);
            Debug.Log($"[Config] Added {made} section asset(s) to {AssetDatabase.GetAssetPath(set)}.");
            Reload();
        }

        private void BindRow(VisualElement element, int index)
        {
            var label = (Label)element;
            var row = _rows[index];
            label.text = row.Text;
            label.style.paddingLeft = row.Indent;
            label.style.unityTextAlign = TextAnchor.MiddleLeft;
            label.style.unityFontStyleAndWeight = row.IsGroup ? FontStyle.Bold : FontStyle.Normal;
        }

        // NOTE: A group heading shows nothing; a field row opens its section scrolled to it.
        private void OnSelectionChanged(IEnumerable<object> selected)
        {
            if (selected.FirstOrDefault() is ConfigRow { IsGroup: false } row)
                _pane.Show(row.Entry, row.Field?.Path);
        }

        private void OnPlayModeChanged(PlayModeStateChange change)
        {
            if (_playModeNote != null)
                Display(_playModeNote, change == PlayModeStateChange.EnteredPlayMode);
        }

        private static void Display(VisualElement element, bool visible) =>
            element.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
    }
}