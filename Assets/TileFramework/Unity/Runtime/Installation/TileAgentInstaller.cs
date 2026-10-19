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
            if (_world == null)
            {
                Debug.LogError(
                    "TileAgentInstaller requires a TileWorld reference.",
                    this);

                return;
            }


            if (_settings == null)
            {
                Debug.LogError(
                    "TileAgentInstaller requires TileAgentSettings.",
                    this);

                return;
            }


            if (_world.Initialized)
                Install();
            else
                _world.InitializedEvent += OnWorldInitialized;
        }


        private void OnDestroy()
        {
            if (_world != null)
                _world.InitializedEvent -= OnWorldInitialized;
        }


        private void OnWorldInitialized()
        {
            _world.InitializedEvent -= OnWorldInitialized;

            Install();
        }


        private void Install()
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