// Cuts away the walls (and pillars) between the camera and the rooms — lowered or dithered, per GameConfig — and only
// repaints when the view crosses a threshold or the layout changes.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class WallCutaway
    {
        // NOTE: Far above any wall — an uncut piece clips nothing.
        private const float NoCut = 10000f;

        private readonly BuildViewSettings _settings;
        private readonly int _cutHeightId;
        private readonly int _fadeId;
        private readonly MaterialPropertyBlock _block = new();
        private readonly List<ModuleEdge> _scratch = new(4);
        private int _viewKey = int.MinValue;

        public WallCutaway(BuildViewSettings settings)
        {
            _settings = settings;
            _cutHeightId = Shader.PropertyToID(settings.CutHeightProperty);
            _fadeId = Shader.PropertyToID(settings.FadeProperty);
        }

        // Repaint on the next Update whatever the view (call after the pieces change).
        public void Invalidate() => _viewKey = int.MinValue;

        // cameraForward: the view camera's forward (world).
        public void Update(Vector3 cameraForward, BuildingLayout layout, RoomMap map, BuildWorldView view)
        {
            var flat = new Vector2(cameraForward.x, cameraForward.z);
            var mode = _settings.CutawayMode;
            var key = mode == WallCutawayMode.Off ? -1 : CutawayRules.ViewKey(flat, _settings.FacingThreshold) * 4 + (int)mode;
            if (key == _viewKey)
                return;
            _viewKey = key;

            var cut = mode == WallCutawayMode.Off
                ? new HashSet<ModuleEdge>()
                : CutawayRules.CutEdges(layout, map, flat, _settings.FacingThreshold);

            foreach (var part in layout.Parts)
                if (view.Parts.TryGet(part.Id, out var piece))
                    Paint(piece, cut.Contains(part.Edge), mode);

            foreach (var pair in view.Pillars.Views)
                Paint(pair.Value, CutawayRules.IsPillarCut(pair.Key, cut, _scratch), mode);
        }

        // NOTE: A MaterialPropertyBlock per renderer keeps one shared material; renderers with a block leave the SRP
        // Batcher, which is fine at a few hundred walls. Shaders without the properties ignore them.
        private void Paint(PieceVisual piece, bool cut, WallCutawayMode mode)
        {
            var cutHeight = cut && mode == WallCutawayMode.Lower ? piece.BaseHeight + _settings.StubHeight : NoCut;
            var fade = cut && mode == WallCutawayMode.Fade ? _settings.FadeAmount : 0f;

            foreach (var renderer in piece.Renderers)
            {
                if (!renderer)
                    continue;
                renderer.GetPropertyBlock(_block);
                _block.SetFloat(_cutHeightId, cutHeight);
                _block.SetFloat(_fadeId, fade);
                renderer.SetPropertyBlock(_block);
            }
        }
    }
}