using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WanderersGuild.EditorTools.Studio
{
    public static class TextLimitGuard
    {
        public static void Attach(TextField field, Func<string, string> clean, Func<string, int> measure, int limit,
            Action<string> onAccepted, Action onRefused)
        {
            field.RegisterValueChangedCallback(evt =>
            {
                var previous = evt.previousValue ?? string.Empty;
                var typed = evt.newValue ?? string.Empty;
                var next = clean(typed);
                var used = measure(next);

                // NOTE: Refused only if it goes over AND uses more than before.
                if (used > limit && used > measure(previous))
                {
                    var caret = Mathf.Clamp(field.textSelection.cursorIndex - (typed.Length - previous.Length), 0, previous.Length);
                    field.SetValueWithoutNotify(previous);
                    field.schedule.Execute(() => field.SelectRange(caret, caret));
                    onRefused();
                    return;
                }

                if (next != typed)
                    field.SetValueWithoutNotify(next);
                onAccepted(next);
            });
        }
    }
}