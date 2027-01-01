// Shows what a planned change would do: ghosts for the parts it adds, the parts it takes away hidden (or, for the Remove
// tool, ghosted in the remove color), all tinted by whether it's allowed.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public sealed class PlanPreview
    {
        private readonly BuildWorldView _view;
        private readonly PartGhostPool _ghosts;
        private readonly BuildToolSettings _settings;
        private readonly List<PieceVisual> _hidden = new();

        public PlanPreview(BuildWorldView view, PartGhostPool ghosts, BuildToolSettings settings)
        {
            _view = view;
            _ghosts = ghosts;
            _settings = settings;
        }

        // showRemovals: ghost the parts taken away (Remove tool) instead of only hiding them (a door replacing a wall).
        // NOTE: A refused plan has no After map, so the guild door's facing then comes from the current rooms.
        public void ShowPlan(RoomPartPlan plan, RoomMap current, bool showRemovals)
        {
            Restore();
            _ghosts.Begin();
            if (plan?.Change != null)
            {
                var valid = plan.Allowed;
                var map = plan.After ?? current;
                foreach (var removed in plan.Change.Removals)
                {
                    Hide(removed);
                    if (showRemovals)
                        _ghosts.PlacePart(removed.Data, removed.Edge, FacesFirst(removed.Data, removed.Edge, current),
                            valid ? _settings.RemoveColor : _settings.InvalidColor);
                }
                foreach (var added in plan.Change.Additions)
                    _ghosts.PlacePart(added.Data, added.Edge, FacesFirst(added.Data, added.Edge, map),
                        valid ? _settings.ValidColor : _settings.InvalidColor);
            }
            _ghosts.End();
        }

        // One part where it can't go (the planner gave no change — e.g. off the grounds, or nothing to connect to).
        public void ShowRefusedPart(RoomPartData part, ModuleEdge edge, RoomMap current)
        {
            Restore();
            _ghosts.Begin();
            _ghosts.PlacePart(part, edge, FacesFirst(part, edge, current), _settings.InvalidColor);
            _ghosts.End();
        }

        // A part that can't be removed (the guild door): drawn over itself in the invalid color.
        public void ShowRefusedRemoval(PlacedRoomPart part, RoomMap current)
        {
            Restore();
            _ghosts.Begin();
            Hide(part);
            _ghosts.PlacePart(part.Data, part.Edge, FacesFirst(part.Data, part.Edge, current), _settings.InvalidColor);
            _ghosts.End();
        }

        public void ShowMarker(Vector2Int vertex, bool valid)
        {
            Restore();
            _ghosts.Begin();
            _ghosts.PlaceMarker(vertex, valid ? _settings.ValidColor : _settings.InvalidColor);
            _ghosts.End();
        }

        // Hides every ghost and shows the hidden parts again.
        public void Clear()
        {
            Restore();
            _ghosts.Begin();
            _ghosts.End();
        }

        private void Hide(PlacedRoomPart part)
        {
            if (!_view.Parts.TryGet(part.Id, out var piece))
                return;
            piece.SetVisible(false);
            _hidden.Add(piece);
        }

        // NOTE: Pieces destroyed meanwhile (a committed change) are skipped — SetVisible checks each renderer.
        private void Restore()
        {
            foreach (var piece in _hidden)
                piece.SetVisible(true);
            _hidden.Clear();
        }

        private static bool FacesFirst(RoomPartData part, ModuleEdge edge, RoomMap map) =>
            part && part.IsGuildEntrance && map != null && map.IsOutside(BuildGrid.SidesOf(edge).first);
    }
}