using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{

    public sealed class GridFootprintValidator<TNode> :
        IFootprintValidator<TNode>
        where TNode : IGridNode
    {
        public bool CanOccupy(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate anchor,
            GridFootprint footprint,
            ITraversalMap traversal)
        {
            for (int y = 0; y < footprint.Height; y++)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(
                            anchor.X + x,
                            anchor.Y + y);

                    if (!grid.TryGetNode(
                            coordinate,
                            out TNode node))
                    {
                        return false;
                    }

                    if (!node.Walkable)
                        return false;

                    if (occupancy != null &&
                        occupancy.IsOccupied(coordinate))
                    {
                        return false;
                    }

                    // Check the internal horizontal boundary.
                    if (x > 0)
                    {
                        TileCoordinate left =
                            new TileCoordinate(
                                coordinate.X - 1,
                                coordinate.Y);

                        if (!CanTraverseBoundary(
                                traversal,
                                left,
                                coordinate))
                        {
                            return false;
                        }
                    }

                    // Check the internal vertical boundary.
                    if (y > 0)
                    {
                        TileCoordinate below =
                            new TileCoordinate(
                                coordinate.X,
                                coordinate.Y - 1);

                        if (!CanTraverseBoundary(
                                traversal,
                                below,
                                coordinate))
                        {
                            return false;
                        }
                    }
                }
            }

            return true;
        }

        public bool CanMove(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint)
        {
            int dx =
                to.X - from.X;

            int dy =
                to.Y - from.Y;

            // Only allow one-tile transitions.
            if (dx < -1 || dx > 1 ||
                dy < -1 || dy > 1)
            {
                return false;
            }

            // No movement.
            if (dx == 0 && dy == 0)
                return true;

            // Destination footprint must fit.
            if (!CanOccupy(
                    grid,
                    occupancy,
                    to,
                    footprint,
                    traversal))
            {
                return false;
            }

            /*
             * Check every footprint tile's boundary crossing.
             *
             * For a cardinal move, every tile in the footprint
             * crosses one boundary.
             *
             * For a diagonal move, each footprint tile must be
             * able to make both component movements independently.
             */

            if (dx != 0)
            {
                for (int y = 0; y < footprint.Height; y++)
                {
                    TileCoordinate fromTile =
                        new TileCoordinate(
                            from.X,
                            from.Y + y);

                    TileCoordinate toTile =
                        new TileCoordinate(
                            from.X + dx,
                            from.Y + y);

                    if (!CanTraverseBoundary(
                            traversal,
                            fromTile,
                            toTile))
                    {
                        return false;
                    }
                }
            }

            if (dy != 0)
            {
                for (int x = 0; x < footprint.Width; x++)
                {
                    TileCoordinate fromTile =
                        new TileCoordinate(
                            from.X + x,
                            from.Y);

                    TileCoordinate toTile =
                        new TileCoordinate(
                            from.X + x,
                            from.Y + dy);

                    if (!CanTraverseBoundary(
                            traversal,
                            fromTile,
                            toTile))
                    {
                        return false;
                    }
                }
            }

            /*
             * For diagonal movement, both possible intermediate
             * footprint positions must be valid.
             */
            if (dx != 0 && dy != 0)
            {
                TileCoordinate horizontal =
                    new TileCoordinate(
                        from.X + dx,
                        from.Y);

                TileCoordinate vertical =
                    new TileCoordinate(
                        from.X,
                        from.Y + dy);

                if (!CanOccupy(
                        grid,
                        occupancy,
                        horizontal,
                        footprint,traversal))
                {
                    return false;
                }

                if (!CanOccupy(
                        grid,
                        occupancy,
                        vertical,
                        footprint,traversal))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool CanTraverseBoundary(
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to)
        {
            if (traversal == null)
                return true;

            return traversal.CanTraverse(
                from,
                to);
        }
    }

}