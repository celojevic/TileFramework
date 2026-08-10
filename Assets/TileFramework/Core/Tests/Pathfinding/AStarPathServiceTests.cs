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
    }
}