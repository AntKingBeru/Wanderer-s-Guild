// The classes' upgrade links with the edited draft in place of its saved version: which classes lead to one, whether it's a
// base class, loops through it, and whether any base class unlocks at a given guild rank.
using System;
using System.Collections.Generic;
using System.Linq;

namespace WanderersGuild.EditorTools.Studio
{
    public sealed class ClassUpgradeGraph
    {
        private sealed class Node
        {
            public Node(string name, GuildRank unlock, IReadOnlyList<string> upgrades)
            {
                Name = name;
                Unlock = unlock;
                Upgrades = upgrades;
            }

            public string Name { get; }
            public GuildRank Unlock { get; }
            public IReadOnlyList<string> Upgrades { get; }
        }

        private readonly Dictionary<string, Node> _nodes = new(StringComparer.OrdinalIgnoreCase);

        // NOTE: draftId = the ID the draft saves under; a saved class with that ID is replaced by the draft.
        public ClassUpgradeGraph(IReadOnlyList<ClassData> classes, ClassDraft draft, string draftId)
        {
            foreach (var data in classes)
            {
                if (data)
                    _nodes[data.name] = new Node(data.DisplayName, data.RequiredGuildRank, data.AdvancesToIds);
            }

            var name = draft.DisplayName.Trim();
            _nodes[draftId] = new Node(name.Length > 0 ? name : draftId, draft.UnlockRank, draft.Upgrades);
        }

        // Names of the classes that list this one as an upgrade (empty = a base class).
        public List<string> LeadingTo(string id)
        {
            List<string> names = (from node in _nodes.Values where node.Upgrades
                .Any(upgrade => string.Equals(upgrade, id, StringComparison.OrdinalIgnoreCase))select node.Name).ToList();
            names.Sort(StringComparer.OrdinalIgnoreCase);
            return names;
        }

        public bool AnyBaseUnlockedAt(GuildRank rank) => _nodes.Any(pair => pair.Value.Unlock <= rank && LeadingTo(pair.Key).Count == 0);

        // A chain of upgrades that returns to this class, as names (start → … → start), or null.
        public List<string> FindLoop(string id)
        {
            List<string> path = new() { id };
            HashSet<string> visited = new(StringComparer.OrdinalIgnoreCase);
            if (!Search(id, id, path, visited))
                return null;

            List<string> names = new(path.Count);
            names.AddRange(path.Select(step => _nodes.TryGetValue(step, out var node) ? node.Name : step));
            return names;
        }

        // NOTE: Depth-first; unknown upgrade ids are dead ends, visited ones aren't walked twice.
        private bool Search(string start, string current, List<string> path, HashSet<string> visited)
        {
            if (!_nodes.TryGetValue(current, out var node))
                return false;

            foreach (var next in node.Upgrades)
            {
                if (string.Equals(next, start, StringComparison.OrdinalIgnoreCase))
                {
                    path.Add(start);
                    return true;
                }

                if (!visited.Add(next))
                    continue;

                path.Add(next);
                if (Search(start, next, path, visited))
                    return true;
                path.RemoveAt(path.Count - 1);
            }
            return false;
        }
    }
}