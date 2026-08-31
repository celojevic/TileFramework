using TileFramework.Core.Math;

namespace TileFramework.Core.Pathfinding
{
    public interface IPathLink
    {
        TileCoordinate From { get; }

        TileCoordinate To { get; }

        float Cost { get; }

        bool IsBidirectional { get; }
        
        bool CanTraverse { get; }
    }
}