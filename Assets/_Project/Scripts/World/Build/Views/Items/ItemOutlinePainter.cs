// Paints the pixel outline on the models of the items ItemHighlights asks for and takes it off again — also when a model is
// made again (a move or a rank-up), so the new model gets it.
using System.Linq;
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    // NOTE: Run every frame by ItemWorldPresenter — only a handful of items are ever outlined. Each painted model holds one
    // PixelOutlineRequests count (the renderer feature runs only while any is held).
    public sealed class ItemOutlinePainter
    {
        private sealed class Painted
        {
            public GameObject Root;
            public Renderer[] Renderers;
            public uint[] Originals;
        }

        private readonly Dictionary<int, Painted> _painted = new Dictionary<int, Painted>();
        private readonly List<int> _stale = new List<int>();

        public void Update(ItemWorldView view, ItemLayout items)
        {
            if (view == null || items == null)
                return;

            // NOTE: An outline no one wants any more, or on a model that was swapped for a new one, comes off first.
            _stale.Clear();
            foreach (var pair in _painted.Where(pair => !ItemHighlights.IsOn(pair.Key) || ModelOf(view, items, pair.Key) != pair.Value.Root))
                _stale.Add(pair.Key);
            foreach (var id in _stale)
                Unpaint(id);

            foreach (var id in ItemHighlights.Ids)
                if (!_painted.ContainsKey(id) && TryVisual(view, items, id, out var visual))
                    Paint(id, visual);
        }

        // Takes every outline off (the presenter is going away).
        public void Clear()
        {
            _stale.Clear();
            _stale.AddRange(_painted.Keys);
            foreach (var id in _stale)
                Unpaint(id);
        }

        private void Paint(int id, PieceVisual visual)
        {
            var bit = GameConfig.Instance.Interaction.OutlineBit;
            var renderers = visual.Renderers;
            var originals = new uint[renderers.Length];
            for (var i = 0; i < renderers.Length; i++)
            {
                if (!renderers[i])
                    continue;
                originals[i] = renderers[i].renderingLayerMask;
                renderers[i].renderingLayerMask = originals[i] | bit;
            }

            _painted[id] = new Painted { Root = visual.Root, Renderers = renderers, Originals = originals };
            PixelOutlineRequests.Add();
        }

        // NOTE: Renderers of a model already destroyed are skipped; its count is still given back.
        private void Unpaint(int id)
        {
            if (!_painted.TryGetValue(id, out var painted))
                return;
            for (var i = 0; i < painted.Renderers.Length; i++)
                if (painted.Renderers[i])
                    painted.Renderers[i].renderingLayerMask = painted.Originals[i];
            _painted.Remove(id);
            PixelOutlineRequests.Remove();
        }

        private static GameObject ModelOf(ItemWorldView view, ItemLayout items, int id) =>
            TryVisual(view, items, id, out var visual) ? visual.Root : null;

        private static bool TryVisual(ItemWorldView view, ItemLayout items, int id, out PieceVisual visual)
        {
            visual = null;
            return items.TryGet(id, out var item) && view.Items.TryGet(item, out visual) && visual != null && visual.Root;
        }
    }
}