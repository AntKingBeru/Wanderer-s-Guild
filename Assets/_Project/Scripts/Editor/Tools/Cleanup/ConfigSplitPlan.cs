// The config split's dry run: every file to write (path → full text), what it found, and what stops it.
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ConfigSplitPlan
    {
        // NOTE: New files and rewritten ones (GameConfig.cs, a Structs file) alike; written only when Problems is empty.
        public Dictionary<string, string> Files { get; } = new();
        public List<string> Problems { get; } = new();
        public List<string> Notes { get; } = new();
        public int Sections { get; set; }

        public bool CanApply => Problems.Count == 0 && Files.Count > 0;
    }
}