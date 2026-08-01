using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public interface IMovementDriver : ITickable
    {
        TileCoordinate CurrentTile { get; }

        bool HasArrived { get; }

        void Begin(TileCoordinate start);

        void MoveTo(TileCoordinate destination);

        void Stop();
    }
}