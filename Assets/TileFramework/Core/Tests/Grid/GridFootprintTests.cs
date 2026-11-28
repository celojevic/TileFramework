using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Grid
{

    public class GridFootprintTests
    {
        [Test]
        public void OneByOne_DefaultBehaviorStillWorks()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();


            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                    occupancy);


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));


            Assert.IsTrue(
                path.Success);
        }

        [Test]
        public void TwoByTwo_CannotOccupyBlockedTile()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();


            occupancy.TryOccupy(
                new TileCoordinate(2, 1));


            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();


            bool canOccupy =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo, new TraversalMap());


            Assert.IsFalse(
                canOccupy);
        }

        [Test]
        public void TwoByTwo_DestinationOutsideFootprintBounds_ResolvesToClosestValidAnchor()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(1, 1),
                path.End);
        }
        
        [Test]
        public void TwoByTwo_CannotCrossBlockedBoundaryWithPartOfFootprint()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(4, 4),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(1, 0),
                new TileCoordinate(2, 0));

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            bool result =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.TwoByTwo);

            Assert.IsFalse(result);
        }

        [Test]
        public void TwoByTwo_CannotPassThroughOneTileOpening()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();


            // Horizontal wall with a single-tile opening.
            occupancy.TryOccupy(
                new TileCoordinate(1, 2));

            occupancy.TryOccupy(
                new TileCoordinate(2, 2));

            occupancy.TryOccupy(
                new TileCoordinate(3, 2));


            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                    occupancy);


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(
                path.Success);
        }

        [Test]
        public void TwoByTwo_FailsWhenStartDoesNotFit()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(4, 4),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                    occupancy);


            Path path =
                service.FindPath(
                    new TileCoordinate(3, 3),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(path.Success);
        }

        [Test]
        public void TwoByTwo_GoalDoesNotFit_ResolvesToClosestValidAnchor()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(4, 4),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 3),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(2, 2),
                path.End);
        }
        
        [Test]
        public void OneByN_FootprintIsValid()
        {
            GridFootprint footprint =
                new GridFootprint(1, 5);

            Assert.AreEqual(1, footprint.Width);
            Assert.AreEqual(5, footprint.Height);
        }


        [Test]
        public void NByOne_FootprintIsValid()
        {
            GridFootprint footprint =
                new GridFootprint(5, 1);

            Assert.AreEqual(5, footprint.Width);
            Assert.AreEqual(1, footprint.Height);
        }


        [Test]
        public void ZeroWidth_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridFootprint(0, 2));
        }


        [Test]
        public void ZeroHeight_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridFootprint(2, 0));
        }


        [Test]
        public void NegativeWidth_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridFootprint(-1, 2));
        }


        [Test]
        public void NegativeHeight_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridFootprint(2, -1));
        }
        
        [Test]
        public void Equality_Works()
        {
            Assert.AreEqual(
                new GridFootprint(2, 3),
                new GridFootprint(2, 3));
        }


        [Test]
        public void Inequality_Works()
        {
            Assert.AreNotEqual(
                new GridFootprint(2, 3),
                new GridFootprint(3, 2));
        }


        [Test]
        public void HashCode_MatchesForEqualFootprints()
        {
            GridFootprint a =
                new GridFootprint(2, 3);

            GridFootprint b =
                new GridFootprint(2, 3);

            Assert.AreEqual(
                a.GetHashCode(),
                b.GetHashCode());
        }

        [Test]
        public void Default_IsOneByOne()
        {
            GridFootprint footprint = default;

            Assert.AreEqual(1, footprint.Width);
            Assert.AreEqual(1, footprint.Height);
            Assert.IsTrue(footprint == GridFootprint.OneByOne);
        }
    }
}