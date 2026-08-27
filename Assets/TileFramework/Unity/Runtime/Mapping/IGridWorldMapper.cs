using TileFramework.Core.Math;
using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    /// <summary>
    /// Converts between logical tile coordinates and Unity world positions.
    /// </summary>
    /// <remarks>
    /// Logical tile coordinates are two-dimensional. World-space elevation,
    /// when enabled, is represented independently of the logical tile
    /// coordinate.
    /// </remarks>
    public interface IGridWorldMapper
    {
        /// <summary>
        /// Gets the mapping settings used by this mapper.
        /// </summary>
        GridMapperSettings Settings { get; }

        /// <summary>
        /// Converts a logical tile coordinate to its world-space position.
        /// </summary>
        Vector3 TileToWorld(
            TileCoordinate coordinate);

        /// <summary>
        /// Converts a world-space position to its logical tile coordinate.
        /// </summary>
        TileCoordinate WorldToTile(
            Vector3 position);

        /// <summary>
        /// Gets the world-space center of a tile.
        /// </summary>
        Vector3 GetTileCenter(
            TileCoordinate coordinate);

        /// <summary>
        /// Gets the world-space corner/origin position of a tile.
        /// </summary>
        Vector3 GetTileCorner(
            TileCoordinate coordinate);
    }
}