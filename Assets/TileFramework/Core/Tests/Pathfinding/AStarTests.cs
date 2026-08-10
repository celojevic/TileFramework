using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public class AStarTests
    {
        private SquareGrid CreateGrid(int width = 5, int height = 5)
        {
            return new SquareGrid(
                new GridBounds(width, height));
        }

        

        private PathRequest<GridNode> CreateRequest(
            SquareGrid grid,
            TileCoordinate start,
            TileCoordinate goal,
            IOccupancyMap occupancy = null)
        {
            if (occupancy == null)
                occupancy = new OccupancyMap();


            return new PathRequest<GridNode>
            {
                Grid = grid,
                Start = start,
                Goal = goal,
                Heuristic = HeuristicType.Manhattan,
                MovementRule =
                    new OccupancyMovementRule<GridNode>(
                        new DefaultMovementRule<GridNode>(),
                        occupancy),
                Occupancy = occupancy,
                Footprint = GridFootprint.OneByOne,
                FootprintValidator =
                    new GridFootprintValidator<GridNode>()
            };
        }
        

        [Test]
        public void FindsStraightPath()
        {
            SquareGrid grid =
                CreateGrid();


            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));


            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);


            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                5,
                path.Length);

            Assert.AreEqual(
                new TileCoordinate(0, 0),
                path.Start);

            Assert.AreEqual(
                new TileCoordinate(4, 0),
                path.End);
        }

        [Test]
        public void StartEqualsGoal_ReturnsSingleNode()
        {
            var grid = CreateGrid();

            var request = new PathRequest<GridNode>
            {
                Grid = grid,
                Start = new TileCoordinate(2, 2),
                Goal = new TileCoordinate(2, 2)
            };

            var path = new AStarPathfinder<GridNode>()
                .FindPath(request);

            Assert.IsTrue(path.Success);
            Assert.AreEqual(1, path.Length);
            Assert.AreEqual(new TileCoordinate(2, 2), path.Start);
            Assert.AreEqual(new TileCoordinate(2, 2), path.End);
        }

        
        [Test]
        public void AvoidsBlockedNodes()
        {
            SquareGrid grid =
                CreateGrid();


            grid.GetNode(
                    new TileCoordinate(2, 0))
                .Walkable = false;


            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));


            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);


            Assert.IsTrue(
                path.Success);


            CollectionAssert.DoesNotContain(
                path.Nodes,
                new TileCoordinate(2, 0));
        }


        

        [Test]
        public void InvalidStart_ReturnsFailedPath()
        {
            var grid = CreateGrid();

            var request = new PathRequest<GridNode>
            {
                Grid = grid,
                Start = new TileCoordinate(-1, 0),
                Goal = new TileCoordinate(4, 0)
            };

            var path = new AStarPathfinder<GridNode>()
                .FindPath(request);

            Assert.IsFalse(path.Success);
            Assert.AreEqual(0, path.Length);
        }

        [Test]
        public void InvalidGoal_ReturnsFailedPath()
        {
            var grid = CreateGrid();

            var request = new PathRequest<GridNode>
            {
                Grid = grid,
                Start = new TileCoordinate(0, 0),
                Goal = new TileCoordinate(10, 10)
            };

            var path = new AStarPathfinder<GridNode>()
                .FindPath(request);

            Assert.IsFalse(path.Success);
            Assert.AreEqual(0, path.Length);
        }

        
        [Test]
        public void UnreachableGoal_ReturnsFailedPath()
        {
            SquareGrid grid =
                CreateGrid();


            grid.GetNode(
                    new TileCoordinate(1, 0))
                .Walkable = false;

            grid.GetNode(
                    new TileCoordinate(0, 1))
                .Walkable = false;


            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));


            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);


            Assert.IsFalse(
                path.Success);

            Assert.AreEqual(
                0,
                path.Length);
        }
        
        
        [Test]
        public void UsesNodeCosts()
        {
            SquareGrid grid =
                CreateGrid();


            grid.GetNode(
                    new TileCoordinate(1, 0))
                .Cost = 10f;


            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));


            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);


            Assert.IsTrue(
                path.Success);


            CollectionAssert.DoesNotContain(
                path.Nodes,
                new TileCoordinate(1, 0));
        }
        
        
    }
}