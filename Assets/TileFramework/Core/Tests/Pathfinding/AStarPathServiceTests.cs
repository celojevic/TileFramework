using System.Linq;
using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Pathfinding
{
    public class AStarPathServiceTests
    {
        private AStarPathService<GridNode> CreateService(
            SquareGrid grid,
            IOccupancyMap occupancy = null)
        {
            IPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            return new AStarPathService<GridNode>(
                grid,
                pathfinder,
                HeuristicType.Manhattan,
                new DefaultMovementRule<GridNode>(),
                occupancy);
        }


        [Test]
        public void FindPath_FailsWhenGoalOccupied()
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            TileCoordinate goal =
                new TileCoordinate(2, 0);

            occupancy.TryOccupy(goal);

            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)),
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    goal);

            Assert.IsFalse(path.Success);
        }


        [Test]
        public void FindPath_SkipsOccupiedTiles()
        {
            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)),
                    occupancy);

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
        public void FindPath_ReturnsSuccessfulPath()
        {
            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)));

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Assert.IsTrue(path.Success);
        }


        [Test]
        public void FindPath_IncludesStart()
        {
            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)));

            TileCoordinate start =
                new TileCoordinate(0, 0);

            Path path =
                service.FindPath(
                    start,
                    new TileCoordinate(3, 0));

            Assert.AreEqual(
                start,
                path.Nodes[0]);
        }


        [Test]
        public void FindPath_IncludesGoal()
        {
            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)));

            TileCoordinate goal =
                new TileCoordinate(3, 0);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    goal);

            Assert.AreEqual(
                goal,
                path.Nodes[path.Nodes.Count - 1]);
        }


        [Test]
        public void FindPath_InvalidDestinationFails()
        {
            AStarPathService<GridNode> service =
                CreateService(
                    new SquareGrid(
                        new GridBounds(5, 5)));

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(100, 100));

            Assert.IsFalse(path.Success);
        }


        [Test]
        public void TwoByTwo_DestinationOnRightEdge_ResolvesToValidAnchor()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 2),
                    new TileCoordinate(4, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(3, 2),
                path.End);
        }


        [Test]
        public void TwoByTwo_GoalResolver_PrefersClosestAnchor()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(7, 7));

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 2),
                    new TileCoordinate(4, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(4, 2),
                path.End);
        }
        
        [Test]
        public void TwoByTwo_GoalLeftOfObstacle_StopsAdjacent()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(7, 7));

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(3, 3));

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 3),
                    new TileCoordinate(2, 3),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(1, 3),
                path.End);
        }
        
        [Test]
        public void TwoByTwo_GoalRightOfObstacle_StopsAdjacent()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(7, 7));

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(3, 3));

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(5, 3),
                    new TileCoordinate(4, 3),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(4, 3),
                path.End);
        }
        
        /// <summary>
        /// test that the resolver doesn't choose an anchor that causes the footprint itself to overlap the obstacle
        /// </summary>
        [Test]
        public void TwoByTwo_GoalNearObstacle_NeverEndsOverlapping()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(7, 7));

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(3, 3));

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 2),
                    new TileCoordinate(2, 3),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreNotEqual(
                new TileCoordinate(2, 3),
                path.End);

            Assert.IsFalse(
                occupancy.IsOccupied(
                    path.End));
        }
        
        /// <summary>
        /// Your resolver needs to handle the case where no footprint-sized position can reach the requested destination
        /// </summary>
        [Test]
        public void TwoByTwo_CompletelySurroundedGoal_ReturnsFailure()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(new TileCoordinate(2, 2));
            occupancy.TryOccupy(new TileCoordinate(2, 3));
            occupancy.TryOccupy(new TileCoordinate(3, 2));
            occupancy.TryOccupy(new TileCoordinate(3, 3));

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsFalse(path.Success);
        }
        
        [Test]
        public void TwoByTwo_DestinationBesideObstacle_ResolvesToClosestValidAnchor()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(3, 2));

            AStarPathService<GridNode> service =
                CreateService(
                    grid,
                    occupancy);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 2),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(1, 2),
                path.End);
        }

        [Test]
        public void FindPath_TilesCheaperThanOne_StillReturnsCheapestPath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 2));

            // A cheap upper row makes the detour (0.1 + 0.4 + 1 = 1.5)
            // cheaper than walking straight along the bottom row (4).
            for (int x = 0; x < 5; x++)
            {
                grid.GetNode(
                        new TileCoordinate(x, 1))
                    .Cost = 0.1f;
            }

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                1.5f,
                path.Cost,
                0.001f);
        }

        [Test]
        public void FindPath_LayeredBounds_FindsPath()
        {
            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    new SquareGrid(
                        new GridBounds(4, 4, 3)),
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 3));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                7,
                path.Length);
        }


        [Test]
        public void FindPath_GoalOnOtherLayer_StillFindsPath()
        {
            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    new SquareGrid(
                        new GridBounds(4, 4)),
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 0, 2));

            Assert.IsTrue(
                path.Success);
        }
    }
}