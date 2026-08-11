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
            if (_world.Initialized)
            {
                if (_clickMover != null)
                    _clickMover.Initialize(_world.Mapper);
                
                if (_clickMover3D != null)
                    _clickMover3D.Initialize(_world.Mapper);
            }
        }
    }
}