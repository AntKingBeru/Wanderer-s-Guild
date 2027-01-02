// GameConfig.cs taken apart: its usings, namespace line, newline style and top-level type blocks.
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ConfigSource
    {
        public ConfigSource(string newline, IReadOnlyList<string> usings, string namespaceLine, IReadOnlyList<ConfigSourceBlock> blocks)
        {
            Newline = newline;
            Usings = usings;
            NamespaceLine = namespaceLine;
            Blocks = blocks;
        }

        public string Newline { get; }
        public IReadOnlyList<string> Usings { get; }
        public string NamespaceLine { get; }
        public IReadOnlyList<ConfigSourceBlock> Blocks { get; }
    }
}