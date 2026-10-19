using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    /// <summary>
    /// Describes blocked boundaries between adjacent tiles.
    /// </summary>
    /// <remarks>
    /// A blocked boundary represents a physical barrier and therefore
    /// prevents traversal in either direction.
    /// </remarks>
    public interface ITraversalMap
    {
        
        /// <summary>
        /// Determines whether traversal between two adjacent tiles
        /// is allowed.
        /// </summary>
        /// <param name="from">Source tile.</param>
        /// <param name="to">Destination tile.</param>
        /// <returns>
        /// <c>true</c> when the boundary can be crossed;
        /// otherwise <c>false</c>.
        /// </returns>
        bool CanTraverse(
            TileCoordinate from,
            TileCoordinate to);

        /// <summary>
        /// Blocks the physical boundary between two adjacent tiles.
        /// </summary>
        /// <remarks>
        /// Blocks are counted: an edge blocked several times stays
        /// blocked until it has been unblocked the same number of times.
        /// </remarks>
        void Block(
            TileCoordinate from,
            TileCoordinate to);

        /// <summary>
        /// Removes one block from the boundary between two adjacent tiles.
        /// </summary>
        void Unblock(
            TileCoordinate from,
            TileCoordinate to);
    }
}