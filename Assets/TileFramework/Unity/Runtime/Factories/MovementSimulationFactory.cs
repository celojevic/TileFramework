using TileFramework.Core.Movement;

namespace TileFramework.Unity.Factories
{
    public sealed class MovementSimulationFactory
    {
        public IMovementSimulation Create(
            float tilesPerSecond)
        {
            IMovementDriver driver =
                new TileInterpolationDriver(
                    tilesPerSecond);


            TileMovementController controller =
                new TileMovementController(
                    driver);


            return new DefaultMovementSimulation(
                controller);
        }
    }
}