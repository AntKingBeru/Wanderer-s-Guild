// Builds the reorganizer's dry run from the map: which asset goes where, what gets deleted, and what would go wrong.
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;

namespace WanderersGuild.EditorTools.Cleanup
{
    public static class ReorgPlanner
    {
        public static ReorgPlan Build(IReadOnlyList<ReorgRule> rules, IReadOnlyList<string> deletes)
        {
            var plan = new ReorgPlan();
            var sources = CollectSources(rules, plan);
            var taken = new Dictionary<string, string>(); // NOTE: target → source, catching two assets sent to one place.

            foreach (var source in sources.OrderBy(path => path, StringComparer.Ordinal))
            {
                if (IsUnder(source, deletes))
                    continue;

                var target = TargetOf(Match(rules, source), source);
                if (target == source)
                    continue;

                if (taken.TryGetValue(target, out var other))
                    plan.Problems.Add($"{ReorgMap.Short(source)} and {ReorgMap.Short(other)} both go to {ReorgMap.Short(target)}");
                else if (Exists(target) && !sources.Contains(target))
                    plan.Problems.Add($"{ReorgMap.Short(target)} already exists (wanted by {ReorgMap.Short(source)})");
                else
                {
                    taken[target] = source;
                    plan.Moves.Add(new PlannedMove(source, target));
                }
            }

            foreach (var path in deletes)
            {
                if (Exists(path))
                    plan.Deletes.Add(path);
            }
            return plan;
        }

        // NOTE: Every asset under each folder rule plus each file rule's asset. A missing source whose destination exists is
        // counted as done; otherwise it's a problem.
        private static HashSet<string> CollectSources(IReadOnlyList<ReorgRule> rules, ReorgPlan plan)
        {
            var sources = new HashSet<string>(StringComparer.Ordinal);
            foreach (var rule in rules)
            {
                if (!rule.IsFolder)
                {
                    if (Exists(rule.Source))
                        sources.Add(rule.Source);
                    else if (Exists(rule.DestinationFolder + Path.GetFileName(rule.Source)))
                        plan.Done++;
                    else
                        plan.Problems.Add($"Missing {ReorgMap.Short(rule.Source)}");
                    continue;
                }

                var folder = rule.Source.TrimEnd('/');
                if (!AssetDatabase.IsValidFolder(folder))
                {
                    if (AssetDatabase.IsValidFolder(rule.DestinationFolder.TrimEnd('/')))
                        plan.Done++;
                    else
                        plan.Problems.Add($"Missing folder {ReorgMap.Short(folder)}");
                    continue;
                }

                foreach (var guid in AssetDatabase.FindAssets(string.Empty, new[] { folder }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    if (!AssetDatabase.IsValidFolder(path))
                        sources.Add(path);
                }
            }
            return sources;
        }

        // NOTE: A file rule beats any folder rule; among folder rules the longest (most specific) source wins.
        private static ReorgRule Match(IReadOnlyList<ReorgRule> rules, string path)
        {
            ReorgRule best = null;
            foreach (var rule in rules)
            {
                if (!rule.IsFolder)
                {
                    if (rule.Source == path)
                        return rule;
                    continue;
                }

                if (path.StartsWith(rule.Source, StringComparison.Ordinal) && (best == null || rule.Source.Length > best.Source.Length))
                    best = rule;
            }
            return best;
        }

        private static string TargetOf(ReorgRule rule, string path) =>
            rule == null ? path
            : rule.IsFolder ? rule.DestinationFolder + path[rule.Source.Length..]
            : rule.DestinationFolder + Path.GetFileName(path);

        private static bool IsUnder(string path, IReadOnlyList<string> folders) =>
            folders.Any(folder => path == folder || path.StartsWith(folder + "/", StringComparison.Ordinal));

        private static bool Exists(string path) =>
            !string.IsNullOrEmpty(AssetDatabase.AssetPathToGUID(path, AssetPathToGUIDOptions.OnlyExistingAssets));
    }
}