// The studios' delete prompt for one or several assets (what goes, what follows from it) and the status line afterward.
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;

namespace WanderersGuild.EditorTools.Studio
{
    public static class DeletePrompt
    {
        // NOTE: Longer batches list the first ones and "…and N more", so the dialog stays on screen.
        private const int MaxListed = 10;

        // labels = "'Fighter' (class_Fighter)"; details = the tab's consequences; losesEdits = the open draft is among them, unsaved.
        public static bool Confirm(string noun, string pluralNoun, IReadOnlyList<string> labels, string details, bool losesEdits)
        {
            var one = labels.Count == 1;
            StringBuilder message = new();
            if (one)
            {
                message.Append($"Delete {labels[0]}?\n\nIts asset is deleted and it leaves the database.");
            }
            else
            {
                message.Append($"Delete these {labels.Count} {pluralNoun}?\n");
                foreach (var label in labels.Take(MaxListed))
                    message.Append("\n• ").Append(label);
                if (labels.Count > MaxListed)
                    message.Append($"\n…and {labels.Count - MaxListed} more");
                message.Append("\n\nTheir assets are deleted and they leave the database.");
            }

            if (losesEdits)
                message.Append("\n\nThe open one's unsaved changes are lost too.");
            if (!string.IsNullOrEmpty(details))
                message.Append("\n\n").Append(details);

            var title = one ? $"Delete {noun}" : $"Delete {labels.Count} {pluralNoun}";
            return EditorUtility.DisplayDialog(title, message.ToString(), "Delete", "Cancel");
        }

        public static string Result(IReadOnlyList<string> deleted, int asked, string pluralNoun) =>
            deleted.Count == 0 ? "Nothing was deleted — see the Console."
            : deleted.Count < asked ? $"Deleted {deleted.Count} of {asked} {pluralNoun} — see the Console for the rest."
            : deleted.Count == 1 ? $"Deleted '{deleted[0]}'."
            : $"Deleted {deleted.Count} {pluralNoun}.";
    }
}