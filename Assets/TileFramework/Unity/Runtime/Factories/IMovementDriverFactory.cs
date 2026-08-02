using TileFramework.Core.Movement;

namespace TileFramework.Unity.Movement
{
    public interface IMovementDriverFactory
    {
        IMovementDriver Create(
            float tilesPerSecond);
    }
}