using UnityEngine;

namespace TileFramework.Unity.Installation
{
    public sealed class TileObstacleInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld world;

        private bool _occupied;


        private void Start()
        {
            TileObstacle obstacle =
                GetComponent<TileObstacle>();


            if (world == null)
            {
                Debug.LogError(
                    "TileObstacleInstaller requires TileWorld.",
                    this);

                return;
            }


            if (world.Occupancy == null)
            {
                Debug.LogError(
                    "TileObstacleInstaller requires an initialized TileWorld.",
                    this);

                return;
            }


            // Only vacate on destroy if this obstacle actually claimed the tile.
            _occupied =
                world.Occupancy.TryOccupy(
                    obstacle.Coordinate);
            
            
            Debug.Log($"Installed obstacle", this);
        }


        private void OnDestroy()
        {
            if (!_occupied ||
                world == null ||
                world.Occupancy == null)
            {
                return;
            }


            TileObstacle obstacle =
                GetComponent<TileObstacle>();


            world.Occupancy.Vacate(
                obstacle.Coordinate);
        }
    }
}