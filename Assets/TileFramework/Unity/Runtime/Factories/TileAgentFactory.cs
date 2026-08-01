using UnityEngine;
using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Factories
{
    public sealed class TileAgentFactory
    {
        private readonly MovementSimulationFactory _simulationFactory;
        private readonly PresentationFactory _presentationFactory;


        public TileAgentFactory()
        {
            _simulationFactory =
                new MovementSimulationFactory();


            _presentationFactory =
                new PresentationFactory();
        }

        public void Create(
            TileAgent agent,
            TilePresenter presenter,
            TileWorld world,
            TileAgentSettings settings)
        {
            IMovementSimulation simulation =
                _simulationFactory.Create(
                    settings.TilesPerSecond);

            agent.Initialize(
                simulation,
                world.PathService);


            if (presenter != null)
            {
                IGridWorldMapper mapper =
                    new SquareGridWorldMapper(
                        new GridMapperSettings
                        {
                            Origin =
                                settings.GridOrigin,

                            TileSize =
                                new Vector2(
                                    settings.TileWidth,
                                    settings.TileHeight),

                            CenterTiles =
                                settings.CenterTiles,

                            Plane =
                                settings.Plane
                        });


                IMovementPresenter movementPresenter =
                    _presentationFactory.Create(
                        agent.transform,
                        mapper);


                presenter.Initialize(
                    movementPresenter);
            }
        }
    }
}