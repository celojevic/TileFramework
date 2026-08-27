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
            if (!CanOccupyTiles(
                    grid,
                    occupancy,
                    anchor,
                    footprint))
            {
                return false;
            }

            return CanOccupyInternalBoundaries(
                traversal,
                anchor,
                footprint);
        }

        private static bool CanTraverseCardinalMove(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            int dx,
            int dy,
            GridFootprint footprint)
        {
            if (dx != 0)
            {
                int enteringX =
                    dx > 0
                        ? from.X + footprint.Width
                        : from.X - 1;

                int boundaryX =
                    dx > 0
                        ? from.X + footprint.Width - 1
                        : from.X;

                for (int y = 0;
                     y < footprint.Height;
                     y++)
                {
                    TileCoordinate entering =
                        new TileCoordinate(
                            enteringX,
                            from.Y + y);

                    if (!IsValidTile(
                            grid,
                            occupancy,
                            entering))
                    {
                        return false;
                    }

                    if (!CanTraverseBoundary(
                            traversal,
                            new TileCoordinate(
                                boundaryX,
                                from.Y + y),
                            entering))
                    {
                        return false;
                    }
                }
            }


            if (dy != 0)
            {
                int enteringY =
                    dy > 0
                        ? from.Y + footprint.Height
                        : from.Y - 1;

                int boundaryY =
                    dy > 0
                        ? from.Y + footprint.Height - 1
                        : from.Y;

                for (int x = 0;
                     x < footprint.Width;
                     x++)
                {
                    TileCoordinate entering =
                        new TileCoordinate(
                            from.X + x,
                            enteringY);

                    if (!IsValidTile(
                            grid,
                            occupancy,
                            entering))
                    {
                        return false;
                    }

                    if (!CanTraverseBoundary(
                            traversal,
                            new TileCoordinate(
                                from.X + x,
                                boundaryY),
                            entering))
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool CanMoveOneByOne(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to)
        {
            int dx =
                to.X - from.X;

            int dy =
                to.Y - from.Y;


            if (dx < -1 || dx > 1 ||
                dy < -1 || dy > 1)
            {
                return false;
            }


            if (dx == 0 && dy == 0)
                return true;


            if (!CanEnterTile(
                    grid,
                    occupancy,
                    to))
            {
                return false;
            }


            if (!CanTraverseBoundary(
                    traversal,
                    from,
                    to))
            {
                return false;
            }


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


                if (!CanEnterTile(
                        grid,
                        occupancy,
                        horizontal))
                {
                    return false;
                }


                if (!CanEnterTile(
                        grid,
                        occupancy,
                        vertical))
                {
                    return false;
                }


                if (!CanTraverseBoundary(
                        traversal,
                        from,
                        horizontal))
                {
                    return false;
                }


                if (!CanTraverseBoundary(
                        traversal,
                        from,
                        vertical))
                {
                    return false;
                }
            }


            return true;
        }
        
        private static bool CanEnterTile(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate coordinate)
        {
            if (!grid.TryGetNode(
                    coordinate,
                    out TNode node))
            {
                return false;
            }

            if (!node.Walkable)
                return false;

            if (occupancy != null &&
                occupancy.Count > 0 &&
                occupancy.IsOccupied(coordinate))
            {
                return false;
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


            if (dx < -1 || dx > 1 ||
                dy < -1 || dy > 1)
            {
                return false;
            }


            if (dx == 0 && dy == 0)
                return true;


            if (dx != 0)
            {
                if (!CanEnterVerticalEdge(
                        grid,
                        occupancy,
                        traversal,
                        from,
                        dx,
                        footprint))
                {
                    return false;
                }
            }


            if (dy != 0)
            {
                if (!CanEnterHorizontalEdge(
                        grid,
                        occupancy,
                        traversal,
                        from,
                        dy,
                        footprint))
                {
                    return false;
                }
            }


            if (dx != 0 && dy != 0)
            {
                if (!CanSweepHorizontalIntermediate(
                        grid,
                        occupancy,
                        from,
                        to,
                        footprint))
                {
                    return false;
                }


                if (!CanSweepVerticalIntermediate(
                        grid,
                        occupancy,
                        from,
                        to,
                        footprint))
                {
                    return false;
                }
            }


            return true;
        }
        
        private static bool CanEnterVerticalEdge(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            int dx,
            GridFootprint footprint)
        {
            int enteringX =
                dx > 0
                    ? from.X + footprint.Width
                    : from.X - 1;

            int boundaryX =
                dx > 0
                    ? from.X + footprint.Width - 1
                    : from.X;


            for (int y = 0;
                 y < footprint.Height;
                 y++)
            {
                TileCoordinate entering =
                    new TileCoordinate(
                        enteringX,
                        from.Y + y);


                if (!IsValidTile(
                        grid,
                        occupancy,
                        entering))
                {
                    return false;
                }


                TileCoordinate boundary =
                    new TileCoordinate(
                        boundaryX,
                        from.Y + y);


                if (!CanTraverseBoundary(
                        traversal,
                        boundary,
                        entering))
                {
                    return false;
                }


                // The newly-entered column can itself contain
                // internal horizontal boundaries.
                if (y > 0)
                {
                    TileCoordinate previous =
                        new TileCoordinate(
                            enteringX,
                            from.Y + y - 1);


                    if (!CanTraverseBoundary(
                            traversal,
                            previous,
                            entering))
                    {
                        return false;
                    }
                }
            }


            return true;
        }
        
        private static bool CanEnterHorizontalEdge(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            int dy,
            GridFootprint footprint)
        {
            int enteringY =
                dy > 0
                    ? from.Y + footprint.Height
                    : from.Y - 1;

            int boundaryY =
                dy > 0
                    ? from.Y + footprint.Height - 1
                    : from.Y;


            for (int x = 0;
                 x < footprint.Width;
                 x++)
            {
                TileCoordinate entering =
                    new TileCoordinate(
                        from.X + x,
                        enteringY);


                if (!IsValidTile(
                        grid,
                        occupancy,
                        entering))
                {
                    return false;
                }


                TileCoordinate boundary =
                    new TileCoordinate(
                        from.X + x,
                        boundaryY);


                if (!CanTraverseBoundary(
                        traversal,
                        boundary,
                        entering))
                {
                    return false;
                }


                // The newly-entered row can itself contain
                // internal vertical boundaries.
                if (x > 0)
                {
                    TileCoordinate previous =
                        new TileCoordinate(
                            from.X + x - 1,
                            enteringY);


                    if (!CanTraverseBoundary(
                            traversal,
                            previous,
                            entering))
                    {
                        return false;
                    }
                }
            }


            return true;
        }

        private static bool CanOccupyTiles(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate anchor,
            GridFootprint footprint)
        {
            for (int y = 0;
                 y < footprint.Height;
                 y++)
            {
                for (int x = 0;
                     x < footprint.Width;
                     x++)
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
                        occupancy.IsOccupied(
                            coordinate))
                    {
                        return false;
                    }
                }
            }


            return true;
        }


        private static bool CanOccupyInternalBoundaries(
            ITraversalMap traversal,
            TileCoordinate anchor,
            GridFootprint footprint)
        {
            if (traversal == null)
                return true;


            for (int y = 0;
                 y < footprint.Height;
                 y++)
            {
                for (int x = 0;
                     x < footprint.Width;
                     x++)
                {
                    TileCoordinate coordinate =
                        new TileCoordinate(
                            anchor.X + x,
                            anchor.Y + y);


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

        private static bool CanSweepHorizontalIntermediate(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint)
        {
            int dy =
                to.Y - from.Y;

            if (dy == 0)
                return true;


            /*
             * Horizontal intermediate:
             *
             * from.X + dx
             * from.Y
             *
             * Compared with the final position, the only
             * additional row is the row on the opposite side
             * of the vertical movement.
             */
            int row =
                dy > 0
                    ? from.Y
                    : from.Y - 1;


            for (int x = 0;
                 x < footprint.Width;
                 x++)
            {
                TileCoordinate coordinate =
                    new TileCoordinate(
                        to.X + x,
                        row);


                if (!IsValidTile(
                        grid,
                        occupancy,
                        coordinate))
                {
                    return false;
                }
            }


            return true;
        }


        private static bool CanSweepVerticalIntermediate(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint)
        {
            int dx =
                to.X - from.X;

            if (dx == 0)
                return true;


            /*
             * Vertical intermediate:
             *
             * from.X
             * from.Y + dy
             *
             * Compared with the final position, the only
             * additional column is the column on the opposite
             * side of the horizontal movement.
             */
            int column =
                dx > 0
                    ? from.X
                    : from.X - 1;


            for (int y = 0;
                 y < footprint.Height;
                 y++)
            {
                TileCoordinate coordinate =
                    new TileCoordinate(
                        column,
                        to.Y + y);


                if (!IsValidTile(
                        grid,
                        occupancy,
                        coordinate))
                {
                    return false;
                }
            }


            return true;
        }


        private static bool IsValidTile(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate coordinate)
        {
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


            return true;
        }

        private static bool CanTraverseBoundary(
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to)
        {
            if (traversal == null ||
                traversal.Count == 0)
            {
                return true;
            }

            return traversal.CanTraverse(
                from,
                to);
        }
    }

}