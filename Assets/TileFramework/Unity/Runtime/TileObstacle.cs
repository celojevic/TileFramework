using UnityEngine;
using UnityEngine.Serialization;
using TileFramework.Core.Math;

namespace TileFramework.Unity
{
    public sealed class TileObstacle :
        MonoBehaviour
    {
        [SerializeField]
        [FormerlySerializedAs("tile")]
        private Vector2Int _tile;


        public TileCoordinate Coordinate =>
            new TileCoordinate(
                _tile.x,
                _tile.y);
    }
}