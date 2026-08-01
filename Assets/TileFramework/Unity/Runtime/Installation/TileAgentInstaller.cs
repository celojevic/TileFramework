using UnityEngine;
using TileFramework.Core.Movement;
using TileFramework.Unity.Mapping;
using TileFramework.Unity.Presentation;

namespace TileFramework.Unity.Installation
{
    public sealed class TileAgentInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileAgentSettings settings;


        [SerializeField]
        private TileAgent agent;


        private void Awake()
        {
            if (settings == null)
            {
                Debug.LogError(
                    "Missing TileAgentSettings.",
                    this);

                return;
            }


            if (agent == null)
            {
                agent =
                    GetComponent<TileAgent>();
            }


            Initialize();
        }

        private void Initialize()
        {
            IGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    new GridMapperSettings
                    {
                        Origin = settings.GridOrigin,
                        TileSize =
                            new Vector2(
                                settings.TileWidth,
                                settings.TileHeight),
                        CenterTiles =
                            settings.CenterTiles
                    });


            IMovementDriver driver =
                new TileInterpolationDriver(
                    settings.TilesPerSecond);


            TileMovementController controller =
                new TileMovementController(
                    driver);


            IMovementSimulation simulation =
                new DefaultMovementSimulation(
                    controller);


            agent.Initialize(
                simulation);


            TilePresenter tilePresenter =
                GetComponent<TilePresenter>();


            if (tilePresenter != null)
            {
                IMovementInterpolator interpolator =
                    new LinearMovementInterpolator(
                        mapper);


                IMovementPresenter presenter =
                    new TransformMovementPresenter(
                        transform,
                        interpolator);


                tilePresenter.Initialize(
                    presenter);
            }
        }
    }
}