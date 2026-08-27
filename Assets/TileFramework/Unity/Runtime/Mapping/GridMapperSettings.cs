using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    public sealed class GridMapperSettings
    {
        public Vector3 Origin { get; set; } = Vector3.zero;

        public Vector2 TileSize { get; set; } = Vector2.one;

        public bool CenterTiles { get; set; } = true;

        public GridPlane Plane { get; set; } = GridPlane.XZ;
        
        public float ElevationStep { get; set; } = 1f;
    }
}