using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IElevationMovementRule
    {
        bool CanTraverse(
            IElevationMap elevation,
            TileCoordinate from,
            TileCoordinate to);
    }
}