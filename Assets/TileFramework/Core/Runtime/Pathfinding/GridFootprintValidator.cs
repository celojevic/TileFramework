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
            GridFootprint footprint)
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
                }
            }

            return true;
        }


        public bool CanMove(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint)
        {
            int dx =
                to.X - from.X;

            int dy =
                to.Y - from.Y;


            // We only support one-tile transitions.
            if (dx < -1 || dx > 1 ||
                dy < -1 || dy > 1)
            {
                return false;
            }


            // The destination footprint must fit.
            if (!CanOccupy(
                    grid,
                    occupancy,
                    to,
                    footprint))
            {
                return false;
            }


            // Cardinal movement does not need diagonal
            // corner validation.
            if (dx == 0 || dy == 0)
                return true;


            // Diagonal movement.
            //
            // The entire footprint must be able to make
            // both component movements independently.
            //
            // A -> horizontal
            // A -> vertical
            //
            // If either transition is blocked, the diagonal
            // transition is blocked as well.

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
                    footprint))
            {
                return false;
            }


            if (!CanOccupy(
                    grid,
                    occupancy,
                    vertical,
                    footprint))
            {
                return false;
            }


            return true;
        }
    }
}