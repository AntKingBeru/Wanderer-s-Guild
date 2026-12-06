// The dark, scrollable area a studio's preview card sits in, centred; shared by every card tab.
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public static class CardBackdrop
    {
        // NOTE: flex-basis 0 → the preview's size follows only the window, never the card (Fit zoom relies on that). The content is
        // at least the view's size, so the card sits in its center and scrolls only when bigger.
        public static ScrollView Build(out VisualElement content)
        {
            ScrollView backdrop = new(ScrollViewMode.VerticalAndHorizontal)
            {
                style =
                {
                    flexGrow = 1,
                    flexShrink = 1,
                    flexBasis = 0,
                    minHeight = 0,
                    backgroundColor = RequestStudioConfig.Backdrop
                }
            };

            content = backdrop.contentContainer;
            content.style.minWidth = Length.Percent(100);
            content.style.minHeight = Length.Percent(100);
            content.style.alignItems = Align.Center;
            content.style.justifyContent = Justify.Center;
            var margin = RequestStudioConfig.PreviewMargin;
            content.style.paddingLeft = margin;
            content.style.paddingRight = margin;
            content.style.paddingTop = margin;
            content.style.paddingBottom = margin;
            return backdrop;
        }
    }
}