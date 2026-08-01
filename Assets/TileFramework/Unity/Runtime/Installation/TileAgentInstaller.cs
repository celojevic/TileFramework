using UnityEngine;
using TileFramework.Unity.Factories;

namespace TileFramework.Unity.Installation
{
    public sealed class TileAgentInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld _world;
        [SerializeField]
        private TileAgentSettings _settings;


        private void Awake()
        {
            TileAgent agent =
                GetComponent<TileAgent>();


            TilePresenter presenter =
                GetComponent<TilePresenter>();


            TileAgentFactory factory =
                new TileAgentFactory();

            factory.Create(
                agent,
                presenter,
                _world,
                _settings);
        }
    }
}