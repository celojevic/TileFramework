using System.Linq;
using NUnit.Framework;
using UnityEngine;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;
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
        
        [Test]
        public void FlatWorld_WithoutElevation_AllowsNormalMovement()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            IMovementRule<GridNode> movementRule =
                new DefaultMovementRule<GridNode>();

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    movementRule,
                    new OccupancyMap(),
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0));

            Assert.IsTrue(path.Success);
        }
        
        [Test]
        public void ElevatedWorld_RejectsTooHighStep()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                2);

            IMovementRule<GridNode> movementRule =
                new ElevationMovementRule<GridNode>(
                    new DefaultMovementRule<GridNode>(),
                    elevation,
                    new StepElevationMovementRule());

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    movementRule,
                    new OccupancyMap(),
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0));

            Assert.IsTrue(path.Success);

            Assert.IsFalse(
                path.Nodes.Contains(
                    new TileCoordinate(1, 0)));
        }
        
        [Test]
        public void FlatMapper_TileCenterHasZeroElevation()
        {
            GridMapperSettings settings =
                CreateSettings();

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    settings);

            Vector3 position =
                mapper.GetTileCenter(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                0f,
                position.y,
                0.0001f);
        }
        
        [Test]
        public void ElevatedMapper_RaisesTileOnWorldY()
        {
            GridMapperSettings settings =
                CreateSettings();

            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(2, 3),
                4);

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    settings,
                    elevation);

            Vector3 position =
                mapper.GetTileCenter(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                4f,
                position.y,
                0.0001f);
        }
        
        [Test]
        public void WorldToTile_IgnoresElevation()
        {
            GridMapperSettings settings =
                CreateSettings();

            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(2, 3),
                10);

            SquareGridWorldMapper mapper =
                new SquareGridWorldMapper(
                    settings,
                    elevation);

            Vector3 position =
                mapper.GetTileCenter(
                    new TileCoordinate(2, 3));

            TileCoordinate result =
                mapper.WorldToTile(
                    position);

            Assert.AreEqual(
                new TileCoordinate(2, 3),
                result);
        }
        
        private static GridMapperSettings CreateSettings()
        {
            return new GridMapperSettings
            {
                Origin = Vector3.zero,
                TileSize = Vector2.one,
                CenterTiles = true,
                Plane = GridPlane.XZ,
                ElevationStep = 1f
            };
        }

        [Test]
        public void Resize_ChangingWidth_KeepsHeightsOnTheirTiles()
        {
            ElevationMapAsset asset =
                ScriptableObject.CreateInstance<ElevationMapAsset>();

            asset.Resize(3, 3);

            asset.SetHeight(2, 0, 5);
            asset.SetHeight(0, 1, 7);
            asset.SetHeight(1, 2, 9);

            asset.Resize(4, 3);

            Assert.AreEqual(5, asset.GetHeight(2, 0));
            Assert.AreEqual(7, asset.GetHeight(0, 1));
            Assert.AreEqual(9, asset.GetHeight(1, 2));
            Assert.AreEqual(0, asset.GetHeight(3, 0));

            asset.Resize(2, 2);

            Assert.AreEqual(7, asset.GetHeight(0, 1));
            Assert.AreEqual(0, asset.GetHeight(1, 1));

            Object.DestroyImmediate(asset);
        }
    }
}