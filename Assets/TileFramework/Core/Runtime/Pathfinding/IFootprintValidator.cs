using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IFootprintValidator<TNode>
        where TNode : IGridNode
    {
        bool CanOccupy(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate anchor,
            GridFootprint footprint);

        bool CanMove(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint);
    }
}