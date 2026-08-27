using TileFramework.Core.Math;

namespace TileFramework.Core.Grid
{
    public interface IOccupancyMap
    {
        
        bool IsOccupied(
            TileCoordinate coordinate);

        bool TryOccupy(
            TileCoordinate coordinate);

        void Vacate(
            TileCoordinate coordinate);

        void Clear();
    }
}