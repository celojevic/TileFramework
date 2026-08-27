using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    /// <summary>
    /// Determines whether an entity footprint can occupy or move
    /// through a grid.
    /// </summary>
    public interface IFootprintValidator<TNode>
        where TNode : IGridNode
    {
        /// <summary>
        /// Determines whether a footprint can occupy the specified
        /// anchor position.
        /// </summary>
        /// <remarks>
        /// Validation includes grid bounds, node walkability,
        /// occupancy, and traversal boundaries internal to the
        /// footprint.
        /// </remarks>
        bool CanOccupy(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            TileCoordinate anchor,
            GridFootprint footprint,
            ITraversalMap traversal);


        /// <summary>
        /// Determines whether a footprint can move from one anchor
        /// position to another.
        /// </summary>
        /// <remarks>
        /// Diagonal movement must satisfy the footprint's
        /// corner-cutting rules and all relevant traversal boundaries.
        /// </remarks>
        bool CanMove(
            IGrid<TNode> grid,
            IOccupancyMap occupancy,
            ITraversalMap traversal,
            TileCoordinate from,
            TileCoordinate to,
            GridFootprint footprint);
    }
}