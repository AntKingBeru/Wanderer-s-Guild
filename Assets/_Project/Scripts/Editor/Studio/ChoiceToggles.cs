// Toggles for picking several items (affinities, upgrades, starting gear). A chosen key that isn't offered anymore (e.g. a
// deleted class) stays listed — ticked and marked — so it can be unticked.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ChoiceToggles<TKey>
    {
        private static readonly EqualityComparer<TKey> Comparer = EqualityComparer<TKey>.Default;

        private readonly VisualElement _list;
        private readonly Label _empty;
        private readonly Action<List<TKey>> _onChanged;
        private readonly List<TKey> _keys = new();
        private readonly List<Toggle> _toggles = new();

        public VisualElement Root { get; }

        public ChoiceToggles(string emptyText, Action<List<TKey>> onChanged)
        {
            _onChanged = onChanged;

            Root = new VisualElement();
            _list = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                    flexWrap = Wrap.Wrap
                }
            };
            _empty = new Label(emptyText)
            {
                style =
                {
                    marginLeft = 3,
                    color = DataStudioConfig.FaintText
                }
            };
            Root.Add(_list);
            Root.Add(_empty);
        }

        // NOTE: Rebuilt only when a draft is shown — ticking doesn't rebuild, so focus and order stay put while editing.
        public void Show(IReadOnlyList<(TKey Key, string Label)> offered, IReadOnlyList<TKey> chosen, Func<TKey, string> missingLabel)
        {
            _list.Clear();
            _keys.Clear();
            _toggles.Clear();

            foreach (var (key, label) in offered)
                Add(key, label, Contains(chosen, key), false);

            foreach (var key in chosen)
            {
                if (!Offers(offered, key))
                    Add(key, missingLabel(key), true, true);
            }

            _empty.style.display = _toggles.Count == 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }

        private void Add(TKey key, string label, bool on, bool missing)
        {
            Toggle toggle = new()
            {
                text = label, value = on,
                style =
                {
                    minWidth = DataStudioConfig.ChoiceWidth,
                    marginRight = 8
                }
            };
            if (missing)
                toggle.tooltip = "Not in the database any more — untick to remove it.";
            toggle.RegisterValueChangedCallback(_ => _onChanged(Chosen()));

            _list.Add(toggle);
            _keys.Add(key);
            _toggles.Add(toggle);
        }

        private List<TKey> Chosen()
        {
            List<TKey> chosen = new();
            for (var i = 0; i < _toggles.Count; i++)
            {
                if (_toggles[i].value)
                    chosen.Add(_keys[i]);
            }
            return chosen;
        }

        private static bool Contains(IReadOnlyList<TKey> keys, TKey key) => keys.Any(item => Comparer.Equals(item, key));

        private static bool Offers(IReadOnlyList<(TKey Key, string Label)> offered, TKey key) => offered.Any(choice => Comparer.Equals(choice.Key, key));
    }
}