using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class InstantMovementDriver : IMovementDriver
    {
        public TileCoordinate CurrentTile { get; private set; }

        public bool HasArrived { get; private set; }


        public void Begin(TileCoordinate start)
        {
            CurrentTile = start;
            HasArrived = true;
        }


        public void MoveTo(TileCoordinate destination)
        {
            CurrentTile = destination;
            HasArrived = true;
        }


        public void Stop()
        {
            HasArrived = true;
        }


        public void Tick(float deltaTime)
        {
        }
    }
}