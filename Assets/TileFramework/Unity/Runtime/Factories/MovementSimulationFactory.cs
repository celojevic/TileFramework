using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Movement;

namespace TileFramework.Unity.Factories
{
    public sealed class MovementSimulationFactory
    {
        private readonly MovementDriverProfile _profile;


        public MovementSimulationFactory(
            MovementDriverProfile profile)
        {
            _profile = profile;
        }


        public IMovementSimulation Create(
            TileAgent agent,
            TileWorld world,
            TileAgentSettings settings)
        {
            IMovementDriver driver =
                _profile.Create(
                    agent,
                    world,
                    settings);


            TileMovementController controller =
                new TileMovementController(
                    driver);


            return new DefaultMovementSimulation(
                controller);
        }
    }
}