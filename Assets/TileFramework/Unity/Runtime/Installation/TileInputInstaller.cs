using UnityEngine;

using TileFramework.Unity.Input;

namespace TileFramework.Unity.Installation
{
    public sealed class TileInputInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileClickMover _clickMover;
        
        [SerializeField]
        private Tile3DClickMover _clickMover3D;

        [SerializeField] private TileWorld _world;

        private void Awake()
        {
            if (_world == null)
            {
                Debug.LogError(
                    "TileInputInstaller requires a TileWorld reference.",
                    this);

                return;
            }

            if (_world.Initialized)
                InitializeMovers();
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

            InitializeMovers();
        }


        private void InitializeMovers()
        {
            if (_clickMover != null)
                _clickMover.Initialize(_world.Mapper);
            
            if (_clickMover3D != null)
                _clickMover3D.Initialize(_world.Mapper);
        }
    }
}