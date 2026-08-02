using TileFramework.Core.Movement;

namespace TileFramework.Unity.Movement
{
    public sealed class TileInterpolationDriverFactory :
        IMovementDriverFactory
    {
        public IMovementDriver Create(
            float tilesPerSecond)
        {
            return new TileInterpolationDriver(
                tilesPerSecond);
        }
    }
}