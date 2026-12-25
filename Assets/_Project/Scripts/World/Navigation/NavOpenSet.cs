// A* open set: a binary min-heap of cells by priority (a cell may sit in it more than once — the closed set skips stale ones).
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Replaces the old linear min search — paths across the grounds now cross thousands of cells, not a few hundred.
    public sealed class NavOpenSet
    {
        private readonly List<(Vector2Int cell, float priority)> _heap = new();

        public int Count => _heap.Count;

        public void Clear() => _heap.Clear();

        public void Push(Vector2Int cell, float priority)
        {
            _heap.Add((cell, priority));
            var i = _heap.Count - 1;
            while (i > 0)
            {
                var parent = (i - 1) / 2;
                if (_heap[parent].priority <= _heap[i].priority)
                    break;
                Swap(i, parent);
                i = parent;
            }
        }

        // The lowest-priority cell, taken out. Callers check Count first.
        public Vector2Int Pop()
        {
            var top = _heap[0].cell;
            var last = _heap.Count - 1;
            _heap[0] = _heap[last];
            _heap.RemoveAt(last);

            var i = 0;
            while (true)
            {
                var left = i * 2 + 1;
                if (left >= _heap.Count)
                    break;
                var right = left + 1;
                var smaller = right < _heap.Count && _heap[right].priority < _heap[left].priority ? right : left;
                if (_heap[i].priority <= _heap[smaller].priority)
                    break;
                Swap(i, smaller);
                i = smaller;
            }
            return top;
        }

        private void Swap(int a, int b)
        {
            (_heap[a], _heap[b]) = (_heap[b], _heap[a]);
        }
    }
}