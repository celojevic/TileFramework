using TileFramework.Core.Math;
using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    public sealed class SquareGridWorldMapper :
        IGridWorldMapper
    {
        public GridMapperSettings Settings { get; }

        public SquareGridWorldMapper(
            GridMapperSettings settings)
        {
            Settings = settings;
        }

        public Vector3 TileToWorld(
            TileCoordinate coordinate)
        {
            return GetTileCenter(coordinate);
        }

        public Vector3 GetTileCenter(
            TileCoordinate coordinate)
        {
            float x =
                coordinate.X * Settings.TileSize.x;

            float z =
                coordinate.Y * Settings.TileSize.y;

            if (Settings.CenterTiles)
            {
                x += Settings.TileSize.x * 0.5f;
                z += Settings.TileSize.y * 0.5f;
            }

            return Settings.Origin +
                   new Vector3(x, 0f, z);
        }

        public Vector3 GetTileCorner(
            TileCoordinate coordinate)
        {
            float x =
                coordinate.X * Settings.TileSize.x;

            float z =
                coordinate.Y * Settings.TileSize.y;

            return Settings.Origin +
                   new Vector3(x, 0f, z);
        }
        
        public TileCoordinate WorldToTile(
            Vector3 position)
        {
            Vector3 local =
                position - Settings.Origin;


            int x =
                Mathf.FloorToInt(
                    local.x / Settings.TileSize.x);


            int y =
                Mathf.FloorToInt(
                    local.z / Settings.TileSize.y);


            return new TileCoordinate(
                x,
                y);
        }
    }
}