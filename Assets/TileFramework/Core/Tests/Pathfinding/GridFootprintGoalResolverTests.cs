using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class GridFootprintGoalResolverTests
    {
        private static SquareGrid CreateGrid(
            int width = 5,
            int height = 5)
        {
            return new SquareGrid(
                new GridBounds(
                    width,
                    height));
        }


        private static GridFootprintGoalResolver<GridNode>
            CreateResolver()
        {
            return new GridFootprintGoalResolver<GridNode>();
        }


        private static GridFootprintValidator<GridNode>
            CreateValidator()
        {
            return new GridFootprintValidator<GridNode>();
        }


        private static OccupancyMap CreateOccupancy()
        {
            return new OccupancyMap();
        }


        [Test]
        public void OneByOne_DestinationResolvesToItself()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(2, 2),
                    GridFootprint.OneByOne,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(2, 2),
                anchor);
        }


        [Test]
        public void TwoByTwo_DestinationResolvesToFourPossibleAnchors()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(2, 2),
                anchor);
        }


        [Test]
        public void TwoByTwo_DestinationCanBeOnRightEdge()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(4, 2),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(3, 2),
                anchor);
        }


        [Test]
        public void TwoByTwo_DestinationCanBeOnBottomEdge()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(2, 4),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(2, 3),
                anchor);
        }


        [Test]
        public void TwoByTwo_DestinationCanBeOnBottomRightCorner()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(4, 4),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(3, 3),
                anchor);
        }


        [Test]
        public void TwoByTwo_NoValidAnchor_ReturnsFailure()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            grid.GetNode(
                new TileCoordinate(2, 2)).Walkable = false;

            grid.GetNode(
                new TileCoordinate(3, 2)).Walkable = false;

            grid.GetNode(
                new TileCoordinate(2, 3)).Walkable = false;

            grid.GetNode(
                new TileCoordinate(3, 3)).Walkable = false;

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out _);

            Assert.IsFalse(result);
        }


        [Test]
        public void TwoByTwo_BlockedAnchor_IsSkipped()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(3, 3));

            bool result =
                CreateResolver().TryResolve(
                    grid,
                    occupancy,
                    new TraversalMap(),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo,
                    CreateValidator(),
                    out TileCoordinate anchor);

            Assert.IsTrue(result);

            Assert.AreEqual(
                new TileCoordinate(1, 2),
                anchor);
        }
        
        
        
    }
}