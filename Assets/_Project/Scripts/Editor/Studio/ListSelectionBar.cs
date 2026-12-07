// A studio list's bottom line: "12 of 40 classes · 3 selected", All (select every row shown) and Delete (the selected rows).
using System;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ListSelectionBar
    {
        private readonly string _pluralNoun;
        private readonly Label _count;
        private readonly ToolbarButton _all;
        private readonly ToolbarButton _delete;

        public VisualElement Root { get; }

        public ListSelectionBar(string pluralNoun, Action selectAll, Action deleteSelected)
        {
            _pluralNoun = pluralNoun;
            _count = new Label
            {
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    paddingLeft = 4,
                    color = DataStudioConfig.FaintText,
                    unityTextAlign = TextAnchor.MiddleLeft,
                    overflow = Overflow.Hidden,
                    textOverflow = TextOverflow.Ellipsis,
                    whiteSpace = WhiteSpace.NoWrap
                }
            };
            _all = new ToolbarButton(selectAll)
            {
                text = "All",
                tooltip = "Select every row shown (search first to narrow it). Ctrl/Cmd- or Shift-click picks rows by hand."
            };
            _delete = new ToolbarButton(deleteSelected) { text = "Delete", tooltip = "Delete the selected rows (or press Delete)." };

            Toolbar bar = new();
            bar.Add(_count);
            bar.Add(_all);
            bar.Add(_delete);
            Root = bar;
        }

        public void Show(int shown, int total, int selected)
        {
            _count.text = selected > 1 ? $"{shown} of {total} {_pluralNoun} · {selected} selected" : $"{shown} of {total} {_pluralNoun}";
            _delete.text = selected > 1 ? $"Delete {selected}" : "Delete";
            _delete.SetEnabled(selected > 0);
            _all.SetEnabled(shown > 0);
        }
    }
}