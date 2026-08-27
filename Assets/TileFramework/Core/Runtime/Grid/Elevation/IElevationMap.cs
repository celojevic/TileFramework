using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    /// <summary>
    /// Provides optional elevation data for a logical tile grid.
    /// </summary>
    /// <remarks>
    /// Elevation is independent of the logical X/Y tile coordinate.
    /// A flat world can omit an elevation map entirely.
    /// </remarks>
    public interface IElevationMap
    {
        int GetHeight(
            TileCoordinate coordinate);
    }
}