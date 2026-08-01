using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public interface IMovementListener
    {
        void OnMovementEvent(
            MovementEvent movementEvent,
            TileCoordinate tile);
    }
}