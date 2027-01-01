// The reorganizer's dry run: every move and delete, how many rules are already done, and what blocks applying it.
using System.Collections.Generic;

namespace WanderersGuild.EditorTools.Cleanup
{
    public sealed class ReorgPlan
    {
        public List<PlannedMove> Moves { get; } = new();
        public List<string> Deletes { get; } = new();
        public List<string> Problems { get; } = new();

        // Rules whose source is gone but whose destination exists — already applied (a rerun, or a partial run).
        public int Done { get; set; }

        // NOTE: Nothing is applied while a problem stands (a missing source, two assets to one place, an asset in the way).
        public bool CanApply => Problems.Count == 0 && (Moves.Count > 0 || Deletes.Count > 0);
    }

    // One asset to move: its current path and its new one (both "Assets/…").
    public sealed class PlannedMove
    {
        public PlannedMove(string from, string to)
        {
            From = from;
            To = to;
        }

        public string From { get; }
        public string To { get; }
    }
}