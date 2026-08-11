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
                    GridFootprint.TwoByTwo,new TraversalMap());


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
                new TileCoordinate(0, 0),
                new TileCoordinate(1, 0));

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
        
        
        
    }

}