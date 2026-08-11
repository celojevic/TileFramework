using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using UnityEngine;

namespace TileFramework.Unity.Mapping
{
    public sealed class SquareGridWorldMapper :
        IGridWorldMapper
    {
        public GridMapperSettings Settings { get; }

        private readonly IElevationMap _elevation;

        private readonly float _elevationStep;


        public SquareGridWorldMapper(
            GridMapperSettings settings)
            : this(
                settings,
                null,
                1f)
        {
        }


        public SquareGridWorldMapper(
            GridMapperSettings settings,
            IElevationMap elevation,
            float elevationStep = 1f)
        {
            Settings = settings;
            _elevation = elevation;
            _elevationStep = elevationStep;
        }


        public Vector3 TileToWorld(
            TileCoordinate coordinate)
        {
            return GetTileCenter(
                coordinate);
        }


        public Vector3 GetTileCenter(
            TileCoordinate coordinate)
        {
            float x =
                coordinate.X *
                Settings.TileSize.x;

            float y =
                coordinate.Y *
                Settings.TileSize.y;

            float elevation =
                GetElevation(coordinate);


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
                               elevation);

                default:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               elevation,
                               y);
            }
        }


        public Vector3 GetTileCorner(
            TileCoordinate coordinate)
        {
            float x =
                coordinate.X *
                Settings.TileSize.x;

            float y =
                coordinate.Y *
                Settings.TileSize.y;

            float elevation =
                GetElevation(coordinate);


            switch (Settings.Plane)
            {
                case GridPlane.XY:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               y,
                               elevation);

                default:
                    return Settings.Origin +
                           new Vector3(
                               x,
                               elevation,
                               y);
            }
        }


        public TileCoordinate WorldToTile(
            Vector3 position)
        {
            Vector3 local =
                position -
                Settings.Origin;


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


        private float GetElevation(
            TileCoordinate coordinate)
        {
            if (_elevation == null)
                return 0f;

            return _elevation.GetHeight(
                       coordinate) *
                   _elevationStep;
        }
    }
}