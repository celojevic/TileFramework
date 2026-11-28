using System.Collections.Generic;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public sealed class GridFootprintGoalResolver<TNode>
        where TNode : IGridNode
    {
        public IReadOnlyList<TileCoordinate> GetCandidates(
            TileCoordinate destination,
            GridFootprint footprint)
        {
            List<TileCoordinate> candidates =
                new List<TileCoordinate>(
                    footprint.Width *
                    footprint.Height);

            for (int y = 0; y < footprint.Height; y++)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    candidates.Add(
                        new TileCoordinate(
                            destination.X - x,
                            destination.Y - y));
                }
            }

            return candidates;
        }


        public bool TryResolve(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate destination,
            GridFootprint footprint,
            IFootprintValidator<TNode> validator,
            out TileCoordinate anchor)
        {
            // Same order as GetCandidates, without building the list.
            for (int y = 0; y < footprint.Height; y++)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    TileCoordinate candidate =
                        new TileCoordinate(
                            destination.X - x,
                            destination.Y - y);

                    if (!validator.CanOccupy(
                            grid,
                            occupancy,
                            candidate,
                            footprint,
                            traversal))
                    {
                        continue;
                    }

                    anchor = candidate;
                    return true;
                }
            }

            anchor = default;
            return false;
        }
    }
}