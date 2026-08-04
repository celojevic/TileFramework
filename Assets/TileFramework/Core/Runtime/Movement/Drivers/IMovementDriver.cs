using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public interface IMovementDriver :
        ITickable,
        IMovementProgress
    {
        TileCoordinate CurrentTile { get; }

        TileCoordinate FromTile { get; }

        TileCoordinate ToTile { get; }

        bool HasArrived { get; }


        void Initialize(
            TileCoordinate start);


        void MoveTo(
            TileCoordinate destination);


        void Stop();
    }
}