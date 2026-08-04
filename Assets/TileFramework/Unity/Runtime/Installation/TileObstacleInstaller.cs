using UnityEngine;

namespace TileFramework.Unity.Installation
{
    public sealed class TileObstacleInstaller :
        MonoBehaviour
    {
        [SerializeField]
        private TileWorld world;


        private void Awake()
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


            world.Occupancy.TryOccupy(
                obstacle.Coordinate);
        }


        private void OnDestroy()
        {
            if (world == null)
                return;


            TileObstacle obstacle =
                GetComponent<TileObstacle>();


            world.Occupancy.Vacate(
                obstacle.Coordinate);
        }
    }
}