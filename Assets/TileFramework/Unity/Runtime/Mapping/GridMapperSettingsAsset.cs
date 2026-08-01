using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    [CreateAssetMenu(
        menuName = "Tile Framework/Grid Mapper Settings")]
    public sealed class GridMapperSettingsAsset :
        ScriptableObject
    {
        public Vector3 Origin = Vector3.zero;

        public Vector2 TileSize = Vector2.one;

        public bool CenterTiles = true;


        public GridMapperSettings CreateRuntime()
        {
            return new GridMapperSettings
            {
                Origin = Origin,
                TileSize = TileSize,
                CenterTiles = CenterTiles
            };
        }
    }
}