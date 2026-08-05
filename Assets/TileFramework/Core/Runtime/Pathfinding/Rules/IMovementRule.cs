using TileFramework.Core.Grid;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Determines whether movement between two nodes is allowed and how much it costs.
    /// </summary>
    public interface IMovementRule<TNode>
        where TNode : IGridNode
    {
        bool CanTraverse(
            TNode from,
            TNode to,
            IOccupancyMap occupancy);


        float GetCost(
            TNode from,
            TNode to);


        bool CanMoveDiagonal(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TNode from,
            TNode to);
    }
}