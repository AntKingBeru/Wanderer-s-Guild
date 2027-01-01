// Shared item outlines (a member's bed while their card is open; item hover later): counts requests per item, so one owner
// never clears another's outline. ItemWorldPresenter paints them.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: By item id, so an outline outlives the model being made again (a move or a rank-up).
    public static class ItemHighlights
    {
        private static readonly Dictionary<int, int> Counts = new();

        public static IEnumerable<int> Ids => Counts.Keys;

        public static bool IsOn(int itemId) => Counts.ContainsKey(itemId);

        public static void Add(int itemId)
        {
            if (itemId <= 0)
                return;
            Counts.TryGetValue(itemId, out var count);
            Counts[itemId] = count + 1;
        }

        public static void Remove(int itemId)
        {
            if (!Counts.TryGetValue(itemId, out var count))
                return;
            if (count > 1)
                Counts[itemId] = count - 1;
            else
                Counts.Remove(itemId);
        }

        // NOTE: With domain reload disabled, outlines from the last Play session would otherwise linger.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() => Counts.Clear();
    }
}