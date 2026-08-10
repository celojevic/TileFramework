using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public interface IPathService
    {
        Path FindPath(
            TileCoordinate start,
            TileCoordinate destination);
        
        Path FindPath(
            TileCoordinate start,
            TileCoordinate destination,
            GridFootprint footprint);
    }
}