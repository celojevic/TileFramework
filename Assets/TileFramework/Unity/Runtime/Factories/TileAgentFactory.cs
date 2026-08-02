using TileFramework.Core.Movement;
using TileFramework.Unity;
using TileFramework.Unity.Factories;
using TileFramework.Unity.Installation;
using TileFramework.Unity.Presentation;

public sealed class TileAgentFactory
{
    private readonly PresentationFactory _presentationFactory;


    public TileAgentFactory()
    {
        _presentationFactory =
            new PresentationFactory();
    }


    public void Create(
        TileAgent agent,
        TilePresenter presenter,
        TileWorld world,
        TileAgentSettings settings)
    {
        MovementSimulationFactory simulationFactory =
            new MovementSimulationFactory(
                settings.MovementDriver);


        IMovementSimulation simulation =
            simulationFactory.Create(
                agent,
                world,
                settings);


        agent.Initialize(
            simulation,
            world.PathService);

        if (presenter != null)
        {
            IMovementPresenter movementPresenter =
                _presentationFactory.Create(
                    agent.transform,
                    world.Mapper,
                    settings.Interpolator);


            presenter.Initialize(
                movementPresenter);
        }
    }
}