using TileFramework.Unity.Mapping;
using UnityEngine;

namespace TileFramework.Unity.Installation
{
    [CreateAssetMenu(
        fileName = "TileAgentSettings",
        menuName = "Tile Framework/Tile Agent Settings")]
    public sealed class TileAgentSettings :
        ScriptableObject
    {
        [Header("Movement")]
        [Min(0.01f)]
        public float TilesPerSecond = 4f;


        [Header("Grid")]
        public float TileWidth = 1f;

        public float TileHeight = 1f;
        public GridPlane Plane = GridPlane.XY;

        public Vector3 GridOrigin = Vector3.zero;


        public bool CenterTiles = true;
    }
}