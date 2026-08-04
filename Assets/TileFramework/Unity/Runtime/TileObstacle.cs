using UnityEngine;
using TileFramework.Core.Math;

namespace TileFramework.Unity
{
    public sealed class TileObstacle :
        MonoBehaviour
    {
        [SerializeField]
        private Vector2Int tile;


        public TileCoordinate Coordinate =>
            new TileCoordinate(
                tile.x,
                tile.y);
    }
}