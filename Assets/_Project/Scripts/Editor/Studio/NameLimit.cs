// The studios' name-limit rule for validators: a name (trimmed, as it's saved) longer than its TextLimits box blocks saving.
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Studio
{
    public static class NameLimit
    {
        // NOTE: Typing can't get past the limit (LimitedNameField), so this only fires for older, over-long names.
        public static void Check(TextBox box, string name, List<string> problems)
        {
            if (!box.Fits((name ?? string.Empty).Trim(), out var used))
                problems.Add($"{box.Label} uses {box.Usage(used)} — shorten it to save.");
        }
    }
}