using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public interface IElevationMap
    {
        int GetHeight(
            TileCoordinate coordinate);
    }
}