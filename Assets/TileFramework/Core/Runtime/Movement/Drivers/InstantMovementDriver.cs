using TileFramework.Core.Math;

namespace TileFramework.Core.Movement
{
    public sealed class InstantMovementDriver : IMovementDriver
    {
        public TileCoordinate CurrentTile { get; private set; }

        public void Begin(TileCoordinate start)
        {
            CurrentTile = start;
        }

        public void MoveTo(TileCoordinate destination)
        {
            CurrentTile = destination;
        }

        public void Stop()
        {
            // Nothing to stop.
            // Movement completes instantly.
        }

        public void Tick(float deltaTime)
        {
            // Instant movement has no simulation step.
        }
    }
}