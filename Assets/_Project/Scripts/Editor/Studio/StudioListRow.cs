// One row of a studio list — optional badge · name · ID (faint) — built once and re-bound to items as the list scrolls.
using System;
using UnityEngine;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class StudioListRow<T> where T : Object
    {
        private const string BadgeName = "badge";
        private const string TitleName = "title";
        private const string IdName = "id";

        private readonly Func<T, string> _badge;
        private readonly Func<T, string> _title;
        private readonly Func<T, string> _tooltip;

        public StudioListRow(Func<T, string> badge, Func<T, string> title, Func<T, string> tooltip)
        {
            _badge = badge;
            _title = title;
            _tooltip = tooltip;
        }

        public VisualElement Make()
        {
            VisualElement row = new()
            {
                style = { flexDirection = FlexDirection.Row, alignItems = Align.Center, paddingLeft = 4, paddingRight = 4 }
            };

            row.Add(new Label { name = BadgeName, style = { width = 18, unityFontStyleAndWeight = FontStyle.Bold } });
            row.Add(new Label
            {
                name = TitleName,
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    overflow = Overflow.Hidden,
                    textOverflow = TextOverflow.Ellipsis,
                    whiteSpace = WhiteSpace.NoWrap
                }
            });
            row.Add(new Label
            {
                name = IdName,
                style =
                {
                    color = DataStudioConfig.FaintText,
                    flexShrink = 1,
                    maxWidth = Length.Percent(45),
                    overflow = Overflow.Hidden,
                    textOverflow = TextOverflow.Ellipsis,
                    whiteSpace = WhiteSpace.NoWrap
                }
            });
            return row;
        }

        // NOTE: An asset deleted since the last reload is a Unity-null reference — shown blank until the list refreshes.
        public void Bind(VisualElement row, T item)
        {
            bool alive = item;
            var badgeText = alive ? _badge?.Invoke(item) : null;

            var badge = row.Q<Label>(BadgeName);
            badge.text = badgeText ?? string.Empty;
            badge.style.display = string.IsNullOrEmpty(badgeText) ? DisplayStyle.None : DisplayStyle.Flex;
            row.Q<Label>(TitleName).text = alive ? _title(item) : string.Empty;
            row.Q<Label>(IdName).text = alive ? item.name : string.Empty;
            row.tooltip = alive ? _tooltip?.Invoke(item) ?? string.Empty : string.Empty;
        }
    }
}