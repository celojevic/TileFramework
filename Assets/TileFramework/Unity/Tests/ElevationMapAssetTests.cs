using NUnit.Framework;
using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Unity.Mapping;

namespace TileFramework.Unity.Tests
{
    public sealed class ElevationMapAssetTests
    {
        [Test]
        public void CreateRuntime_ReturnsElevationMap()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.IsNotNull(runtime);
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void NewAsset_DefaultHeightIsZero()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.AreEqual(
                    0,
                    runtime.GetHeight(
                        new TileCoordinate(2, 2)));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void SetHeight_RuntimeMapReturnsAssignedHeight()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                asset.SetHeight(
                    2,
                    3,
                    5);

                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.AreEqual(
                    5,
                    runtime.GetHeight(
                        new TileCoordinate(2, 3)));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void RuntimeMap_StoresDifferentTileHeightsIndependently()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                asset.SetHeight(
                    1,
                    1,
                    2);

                asset.SetHeight(
                    2,
                    1,
                    7);

                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.AreEqual(
                    2,
                    runtime.GetHeight(
                        new TileCoordinate(1, 1)));

                Assert.AreEqual(
                    7,
                    runtime.GetHeight(
                        new TileCoordinate(2, 1)));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void RuntimeMap_OutOfBounds_ReturnsZero()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.AreEqual(
                    0,
                    runtime.GetHeight(
                        new TileCoordinate(-1, 0)));

                Assert.AreEqual(
                    0,
                    runtime.GetHeight(
                        new TileCoordinate(0, -1)));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void CreateRuntime_CopiesHeightData()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                TileCoordinate coordinate =
                    new TileCoordinate(2, 2);

                asset.SetHeight(
                    coordinate.X,
                    coordinate.Y,
                    5);

                IElevationMap runtime =
                    asset.CreateRuntime();

                asset.SetHeight(
                    coordinate.X,
                    coordinate.Y,
                    10);

                Assert.AreEqual(
                    5,
                    runtime.GetHeight(
                        coordinate));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void SetHeight_ReplacesExistingHeight()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                asset.SetHeight(
                    2,
                    2,
                    3);

                asset.SetHeight(
                    2,
                    2,
                    8);

                IElevationMap runtime =
                    asset.CreateRuntime();

                Assert.AreEqual(
                    8,
                    runtime.GetHeight(
                        new TileCoordinate(2, 2)));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }


        [Test]
        public void SetHeight_OutsideBounds_Throws()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            try
            {
                Assert.Throws<System.ArgumentOutOfRangeException>(
                    () =>
                        asset.SetHeight(
                            -1,
                            0,
                            2));

                Assert.Throws<System.ArgumentOutOfRangeException>(
                    () =>
                        asset.SetHeight(
                            0,
                            -1,
                            2));
            }
            finally
            {
                Object.DestroyImmediate(asset);
            }
        }
    }
}