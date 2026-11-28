using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class AStarElevationTests
    {
        private static AStarPathService<GridNode> CreateService(
            SquareGrid grid,
            ElevationMap elevation)
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            IMovementRule<GridNode> movementRule =
                new ElevationMovementRule<GridNode>(
                    new DefaultMovementRule<GridNode>(),
                    elevation,
                    new StepElevationMovementRule());


            return new AStarPathService<GridNode>(
                grid,
                new AStarPathfinder<GridNode>(),
                HeuristicType.Manhattan,
                movementRule,
                occupancy);
        }


        [Test]
        public void FindsPath_WhenElevationDifferenceIsAllowed()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                1);


            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    elevation);


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0));


            Assert.IsTrue(
                path.Success);
        }


        [Test]
        public void AvoidsPath_WhenElevationStepIsTooHigh()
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


            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    elevation);


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0));


            Assert.IsTrue(
                path.Success);

            CollectionAssert.DoesNotContain(
                path.Nodes,
                new TileCoordinate(1, 0));
        }


        [Test]
        public void Fails_WhenStartIsSurroundedByTooHighTiles()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(0, 1),
                2);

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                2);

            elevation.SetHeight(
                new TileCoordinate(2, 1),
                2);

            elevation.SetHeight(
                new TileCoordinate(1, 2),
                2);

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    elevation);

            Path path =
                service.FindPath(
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 2));

            Assert.IsFalse(
                path.Success);
        }

        [Test]
        public void TwoByTwo_CannotClimbCliffUnderNonAnchorTile()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 2),
                    NeighborMode.Orthogonal);

            ElevationMap elevation =
                new ElevationMap();

            // The anchor row (y = 0) stays flat; the cliff only sits
            // under the upper half of the footprint.
            elevation.SetHeight(
                new TileCoordinate(2, 1),
                3);

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    elevation);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 0),
                    GridFootprint.TwoByTwo);

            Assert.IsFalse(
                path.Success);
        }
    }
}