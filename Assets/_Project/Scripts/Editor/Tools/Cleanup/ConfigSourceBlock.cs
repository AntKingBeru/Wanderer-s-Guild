// One top-level type of GameConfig.cs: its name, keyword, #region and lines (its leading comments and attributes included).
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ConfigSourceBlock
    {
        public ConfigSourceBlock(string name, string keyword, bool isStatic, string region, IReadOnlyList<string> lines)
        {
            Name = name;
            Keyword = keyword;
            IsStatic = isStatic;
            Region = region;
            Lines = lines;
        }

        public string Name { get; }

        // "class", "struct", "enum" or "interface".
        public string Keyword { get; }
        public bool IsStatic { get; }

        // The #region it sits in; empty when outside any region.
        public string Region { get; }

        // NOTE: Exactly as in the file, still indented by 4 (they go back inside a namespace).
        public IReadOnlyList<string> Lines { get; }
    }
}