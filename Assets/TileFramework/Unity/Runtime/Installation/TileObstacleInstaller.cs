using UnityEngine;
using UnityEngine.Serialization;

namespace TileFramework.Unity.Installation
{
    public sealed class TileObstacleInstaller :
        MonoBehaviour
    {
        [SerializeField]
        [FormerlySerializedAs("world")]
        private TileWorld _world;

        private bool _occupied;


        private void Start()
        {
            TileObstacle obstacle =
                GetComponent<TileObstacle>();


            if (_world == null)
            {
                Debug.LogError(
                    "TileObstacleInstaller requires TileWorld.",
                    this);

                return;
            }


            if (_world.Occupancy == null)
            {
                Debug.LogError(
                    "TileObstacleInstaller requires an initialized TileWorld.",
                    this);

                return;
            }


            // Only vacate on destroy if this obstacle actually claimed the tile.
            _occupied =
                _world.Occupancy.TryOccupy(
                    obstacle.Coordinate);
            
            
            Debug.Log($"Installed obstacle", this);
        }


        private void OnDestroy()
        {
            if (!_occupied ||
                _world == null ||
                _world.Occupancy == null)
            {
                return;
            }


            TileObstacle obstacle =
                GetComponent<TileObstacle>();


            _world.Occupancy.Vacate(
                obstacle.Coordinate);
        }
    }
}