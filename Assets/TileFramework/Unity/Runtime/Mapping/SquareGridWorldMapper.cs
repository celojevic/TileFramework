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

            float y =
                coordinate.Y * Settings.TileSize.y;


            if (Settings.CenterTiles)
            {
                x += Settings.TileSize.x * 0.5f;
                y += Settings.TileSize.y * 0.5f;
            }


            switch (Settings.Plane)
            {
                case GridPlane.XY:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               y,
                               0f);


                default:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               0f,
                               y);
            }
        }

        public Vector3 GetTileCorner(
            TileCoordinate coordinate)
        {
            float x =
                coordinate.X * Settings.TileSize.x;

            float y =
                coordinate.Y * Settings.TileSize.y;

            switch (Settings.Plane)
            {
                case GridPlane.XY:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               y,
                               0f);

                default:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               0f,
                               y);
            }
        }
        
        public TileCoordinate WorldToTile(
            Vector3 position)
        {
            Vector3 local =
                position - Settings.Origin;


            float x;
            float y;


            switch (Settings.Plane)
            {
                case GridPlane.XY:
                    x = local.x;
                    y = local.y;
                    break;


                default:
                    x = local.x;
                    y = local.z;
                    break;
            }


            return new TileCoordinate(
                Mathf.FloorToInt(
                    x / Settings.TileSize.x),

                Mathf.FloorToInt(
                    y / Settings.TileSize.y));
        }
        
        
    }
}