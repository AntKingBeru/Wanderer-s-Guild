// The cells right in front of every door opening, on both sides — kept clear of anything that blocks walking.
using System.Collections.Generic;
using UnityEngine;

namespace WanderersGuild
{
    public static class DoorFrontCells
    {
        public static HashSet<Vector2Int> Collect(BuildingLayout layout, BuildGrid grid)
        {
            var cells = new HashSet<Vector2Int>();
            foreach (var part in layout.Parts)
            {
                if (!part.HasOpening)
                    continue;

                var opening = part.Data.Opening(grid.ModuleCells);
                var corner = grid.VertexCorner(part.Edge.Vertex);
                for (var i = opening.start; i < opening.end; i++)
                {
                    if (part.Edge.Axis == EdgeAxis.X)
                    {
                        cells.Add(new Vector2Int(corner.x + i, corner.y - 1));
                        cells.Add(new Vector2Int(corner.x + i, corner.y));
                    }
                    else
                    {
                        cells.Add(new Vector2Int(corner.x - 1, corner.y + i));
                        cells.Add(new Vector2Int(corner.x, corner.y + i));
                    }
                }
            }
            return cells;
        }
    }
}