using NUnit.Framework;
using UnityEngine;

using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;

namespace TileFramework.Tests.Mapping
{
    public sealed class SquareGridWorldMapperTests
    {
        [Test]
        public void TileToWorld_XZ_ReturnsCorrectPosition()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                new Vector3(2f, 0f, 3f),
                result);
        }

        [Test]
        public void TileToWorld_XY_ReturnsCorrectPosition()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XY
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                new Vector3(2f, 3f, 0f),
                result);
        }

        [Test]
        public void WorldToTile_XZ_ReturnsCorrectCoordinate()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            TileCoordinate result =
                mapper.WorldToTile(
                    new Vector3(4.2f, 0f, 7.8f));

            Assert.AreEqual(
                new TileCoordinate(4, 7),
                result);
        }

        [Test]
        public void WorldToTile_XY_ReturnsCorrectCoordinate()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XY
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            TileCoordinate result =
                mapper.WorldToTile(
                    new Vector3(4.2f, 7.8f, 0f));

            Assert.AreEqual(
                new TileCoordinate(4, 7),
                result);
        }

        [Test]
        public void CenterTiles_OffsetsCorrectly_XZ()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = true,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(0, 0));

            Assert.AreEqual(
                new Vector3(0.5f, 0f, 0.5f),
                result);
        }

        [Test]
        public void CenterTiles_OffsetsCorrectly_XY()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = true,
                    Plane = GridPlane.XY
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(0, 0));

            Assert.AreEqual(
                new Vector3(0.5f, 0.5f, 0f),
                result);
        }

        [Test]
        public void Origin_IsApplied()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = new Vector3(10f, 5f, 20f),
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                new Vector3(12f, 5f, 23f),
                result);
        }

        [Test]
        public void TileSize_IsApplied()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = new Vector2(2f, 3f),
                    CenterTiles = false,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.TileToWorld(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                new Vector3(4f, 0f, 9f),
                result);
        }

        [Test]
        public void GetTileCorner_XY_ReturnsCorrectPosition()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = Vector3.zero,
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XY
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            Vector3 result =
                mapper.GetTileCorner(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                new Vector3(2f, 3f, 0f),
                result);
        }

        [Test]
        public void WorldToTile_WithOrigin_ReturnsCorrectCoordinate()
        {
            GridMapperSettings settings =
                new GridMapperSettings
                {
                    Origin = new Vector3(10f, 0f, 20f),
                    TileSize = Vector2.one,
                    CenterTiles = false,
                    Plane = GridPlane.XZ
                };

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(settings);

            TileCoordinate result =
                mapper.WorldToTile(
                    new Vector3(12.8f, 0f, 23.2f));

            Assert.AreEqual(
                new TileCoordinate(2, 3),
                result);
        }
    }
}