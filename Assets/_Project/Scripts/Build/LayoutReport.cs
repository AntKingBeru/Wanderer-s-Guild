// The result of checking a starting layout: errors (it can't be used), warnings, and the layout, rooms, home rooms and
// items it makes.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class LayoutReport
    {
        private readonly List<string> _errors = new();
        private readonly List<string> _warnings = new();

        public IReadOnlyList<string> Errors => _errors;
        public IReadOnlyList<string> Warnings => _warnings;
        public bool IsValid => _errors.Count == 0;

        public BuildingLayout Layout { get; set; }
        public RoomMap Map { get; set; }

        // One module per enclosed room — the home rooms a capture writes.
        public Vector2Int[] HomeModules { get; set; } = System.Array.Empty<Vector2Int>();

        // The starting items that passed the item rules (StartingItemsValidator).
        public ItemLayout Items { get; set; } = new();

        public void Error(string message) => _errors.Add(message);
        public void Warning(string message) => _warnings.Add(message);

        public override string ToString()
        {
            var lines = _errors.Select(error => "✗ " + error).ToList();
            lines.AddRange(_warnings.Select(warning => "! " + warning));
            if (lines.Count == 0)
                lines.Add("✓ The layout follows the build rules.");
            return string.Join("\n", lines);
        }
    }
}