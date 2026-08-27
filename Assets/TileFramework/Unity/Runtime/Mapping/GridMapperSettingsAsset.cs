using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    [CreateAssetMenu(
        menuName = "TileFramework/Grid Mapper Settings")]
    public sealed class GridMapperSettingsAsset :
        ScriptableObject
    {
        public Vector3 Origin;

        public Vector2 TileSize = Vector2.one;

        public bool CenterTiles = true;

        public GridPlane Plane = GridPlane.XZ;

        public float ElevationStep = 1f;


        public GridMapperSettings CreateRuntime()
        {
            return new GridMapperSettings
            {
                Origin = Origin,
                TileSize = TileSize,
                CenterTiles = CenterTiles,
                Plane = Plane,
                ElevationStep = ElevationStep,
            };
        }
    }
}