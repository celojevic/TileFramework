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
        private sealed class TestMovementRule :
            IMovementRule<GridNode>
        {

            public bool CanTraverse(GridNode from, GridNode to, IOccupancyMap occupancy)
            {
                return true;
            }

            public float GetCost(
                GridNode from,
                GridNode to)
            {
                return 1f;
            }

            public bool CanMoveDiagonal(IGrid<GridNode> grid, IOccupancyMap occupancy, GridNode from, GridNode to)
            {
                return true;
            }

        }
        
        [Test]
        public void FindPath_FailsWhenGoalOccupied()
        {
            OccupancyMap occupancy =
                new OccupancyMap();


            TileCoordinate goal =
                new TileCoordinate(2,0);


            occupancy.TryOccupy(
                goal);


            AStarPathService<GridNode> service =
                CreateService(
                    occupancy);


            Path path =
                service.FindPath(
                    new TileCoordinate(0,0),
                    goal);


            Assert.IsFalse(
                path.Success);
        }
        
        [Test]
        public void FindPath_SkipsOccupiedTiles()
        {
            OccupancyMap occupancy =
                new OccupancyMap();


            occupancy.TryOccupy(
                new TileCoordinate(1,0));


            AStarPathService<GridNode> service =
                CreateService(
                    occupancy);


            Path path =
                service.FindPath(
                    new TileCoordinate(0,0),
                    new TileCoordinate(2,0));


            Assert.IsTrue(
                path.Success);


            Assert.IsFalse(
                path.Nodes.Contains(
                    new TileCoordinate(1,0)));
        }
        
        private AStarPathService<GridNode> CreateService(
            IOccupancyMap occupancy = null)
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));


            IPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();


            return new AStarPathService<GridNode>(
                grid,
                pathfinder,
                HeuristicType.Manhattan,
                new TestMovementRule(),
                occupancy);
        }


        [Test]
        public void FindPath_ReturnsSuccessfulPath()
        {
            AStarPathService<GridNode> service =
                CreateService();


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));


            Assert.IsTrue(
                path.Success);
        }


        [Test]
        public void FindPath_IncludesStart()
        {
            AStarPathService<GridNode> service =
                CreateService();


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
                CreateService();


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
                CreateService();


            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(100, 100));


            Assert.IsFalse(
                path.Success);
        }
    }
}