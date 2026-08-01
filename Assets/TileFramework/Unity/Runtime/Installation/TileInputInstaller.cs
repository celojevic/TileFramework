using UnityEngine;

using TileFramework.Unity.Input;

namespace TileFramework.Unity.Installation
{
    public sealed class TileInputInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileClickMover _clickMover;

        [SerializeField] private TileWorld _world;

        private void Awake()
        {
            if (_world.Initialized)
            {
                _clickMover.Initialize(
                    _world.Mapper);
            }
        }
    }
}