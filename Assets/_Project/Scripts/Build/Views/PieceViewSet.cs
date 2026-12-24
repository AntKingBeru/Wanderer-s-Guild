// A keyed set of spawned pieces kept in step with what should exist: spawns the missing, destroys the stale.
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace WanderersGuild
{
    public sealed class PieceViewSet<TKey>
    {
        private readonly Dictionary<TKey, PieceVisual> _views = new();
        private readonly HashSet<TKey> _wanted = new();
        private readonly List<TKey> _stale = new();

        public IReadOnlyDictionary<TKey, PieceVisual> Views => _views;

        // NOTE: Keys that stay keep their objects untouched — only real changes spawn or destroy anything.
        public void Sync(IEnumerable<TKey> wanted, Func<TKey, PieceVisual> spawn)
        {
            _wanted.Clear();
            foreach (var key in wanted)
                _wanted.Add(key);

            _stale.Clear();
            foreach (var key in _views.Keys.Where(key => !_wanted.Contains(key)))
                _stale.Add(key);
            foreach (var key in _stale)
            {
                DestroyPiece(_views[key].Root);
                _views.Remove(key);
            }

            foreach (var key in _wanted.Where(key => !_views.ContainsKey(key)))
                _views[key] = spawn(key);
        }

        public bool TryGet(TKey key, out PieceVisual view) => _views.TryGetValue(key, out view);

        public void Clear()
        {
            foreach (var view in _views.Values)
                DestroyPiece(view.Root);
            _views.Clear();
        }

        // NOTE: Edit mode (the designer's preview) can't use Destroy.
        public static void DestroyPiece(GameObject piece)
        {
            if (!piece)
                return;
            if (Application.isPlaying)
                Object.Destroy(piece);
            else
                Object.DestroyImmediate(piece);
        }
    }
}