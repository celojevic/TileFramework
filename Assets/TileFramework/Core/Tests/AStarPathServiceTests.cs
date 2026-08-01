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
            public bool CanTraverse(
                GridNode from,
                GridNode to)
            {
                return true;
            }


            public float GetCost(
                GridNode from,
                GridNode to)
            {
                return 1f;
            }
        }


        private AStarPathService<GridNode> CreateService()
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
                new TestMovementRule());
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