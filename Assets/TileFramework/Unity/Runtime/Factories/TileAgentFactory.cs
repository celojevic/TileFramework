using UnityEngine;
using TileFramework.Core.Movement;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Factories
{
    public sealed class TileAgentFactory
    {
        private readonly MovementSimulationFactory simulationFactory;
        private readonly PresentationFactory presentationFactory;


        public TileAgentFactory()
        {
            simulationFactory =
                new MovementSimulationFactory();


            presentationFactory =
                new PresentationFactory();
        }


        public void Create(
            TileAgent agent,
            TilePresenter presenter,
            TileAgentSettings settings)
        {
            IMovementSimulation simulation =
                simulationFactory.Create(
                    settings.TilesPerSecond);


            agent.Initialize(
                simulation);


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
                                settings.CenterTiles
                        });


                IMovementPresenter movementPresenter =
                    presentationFactory.Create(
                        agent.transform,
                        mapper);


                presenter.Initialize(
                    movementPresenter);
            }
        }
    }
}