using UnityEngine;

using TileFramework.Unity.Input;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Installation
{
    public sealed class TileInputInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileClickMover _clickMover;

        [SerializeField]
        private GridMapperSettingsAsset _settings;


        private void Awake()
        {
            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    _settings.CreateRuntime());


            _clickMover.Initialize(
                mapper);
        }
    }
}