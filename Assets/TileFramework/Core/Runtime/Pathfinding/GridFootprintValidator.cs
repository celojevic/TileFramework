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


                    if (!CanOccupyTile(
                            grid,
                            occupancy,
                            coordinate))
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


            // Normal cardinal movement.
            if (dx == 0 || dy == 0)
            {
                return CanOccupy(
                    grid,
                    occupancy,
                    to,
                    footprint);
            }


            // This validator only deals with one-tile
            // cardinal/diagonal movement.
            if (dx != 1 && dx != -1)
                return false;

            if (dy != 1 && dy != -1)
                return false;


            // The destination footprint must fit.
            if (!CanOccupy(
                    grid,
                    occupancy,
                    to,
                    footprint))
            {
                return false;
            }


            // A diagonal move must also be possible
            // through both cardinal transitions.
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


        private static bool CanOccupyTile(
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
    }
}