using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Movement
{
    public interface IMovementPathProvider
    {
        Path ActivePath { get; }

        int ActivePathIndex { get; }
    }
}
