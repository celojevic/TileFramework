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
    }
}