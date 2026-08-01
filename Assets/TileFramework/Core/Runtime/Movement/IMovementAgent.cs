using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public interface IMovementAgent
    {
        TileCoordinate CurrentTile { get; }

        bool IsMoving { get; }
    }
}