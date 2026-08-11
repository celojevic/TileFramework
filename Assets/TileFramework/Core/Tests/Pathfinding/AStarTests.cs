using System.Linq;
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
        
        
        private AStarPathService<GridNode> CreateService(
            ITraversalMap traversalMap = null)
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            return new AStarPathService<GridNode>(
                grid,
                new AStarPathfinder<GridNode>(),
                HeuristicType.Manhattan,
                new DefaultMovementRule<GridNode>(),
                null,
                traversalMap);
        }
        
        [Test]
        public void FindPath_DoesNotCrossBlockedBoundary()
        {
            TraversalMap traversalMap =
                new TraversalMap();

            traversalMap.Block(
                new TileCoordinate(1, 0),
                new TileCoordinate(2, 0));

            AStarPathService<GridNode> service =
                CreateService(
                    traversalMap);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));

            Assert.IsTrue(
                path.Success);

            for (int i = 1; i < path.Nodes.Count; i++)
            {
                Assert.IsFalse(
                    path.Nodes[i - 1] ==
                    new TileCoordinate(1, 0) &&
                    path.Nodes[i] ==
                    new TileCoordinate(2, 0));

                Assert.IsFalse(
                    path.Nodes[i - 1] ==
                    new TileCoordinate(2, 0) &&
                    path.Nodes[i] ==
                    new TileCoordinate(1, 0));
            }
        }
        
        [Test]
        public void FindPath_BlockedBoundary_ForcesAlternateRoute()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3));

            TraversalMap traversal =
                new TraversalMap();

            TileCoordinate blockedFrom =
                new TileCoordinate(1, 0);

            TileCoordinate blockedTo =
                new TileCoordinate(1, 1);

            traversal.Block(
                blockedFrom,
                blockedTo);

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    null,
                    traversal);

            Path path =
                service.FindPath(
                    blockedFrom,
                    new TileCoordinate(1, 2));

            Assert.IsTrue(
                path.Success);

            for (int i = 1; i < path.Nodes.Count; i++)
            {
                Assert.IsFalse(
                    path.Nodes[i - 1] == blockedFrom &&
                    path.Nodes[i] == blockedTo);

                Assert.IsFalse(
                    path.Nodes[i - 1] == blockedTo &&
                    path.Nodes[i] == blockedFrom);
            }
        }
        
        [Test]
        public void FindPath_BlockedBoundary_PreventsDirectMove()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(0, 0),
                new TileCoordinate(1, 0));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    null,
                    new GridFootprintValidator<GridNode>(),
                    traversal);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));

            Assert.IsTrue(path.Success);

            Assert.Greater(
                path.Length,
                2);
        }

        [Test]
        public void FindPath_BlockedBoundary_ForcesAlternateRoute_2()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(0, 0),
                new TileCoordinate(1, 0));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    null,
                    new GridFootprintValidator<GridNode>(),
                    traversal);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                new TileCoordinate(0, 0),
                path.Start);

            Assert.AreEqual(
                new TileCoordinate(1, 0),
                path.End);

            Assert.Greater(
                path.Length,
                2);
        }
        
        [Test]
        public void CanMove_TwoByTwo_BlockedBoundary_ReturnsFalse()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(1, 1),
                new TileCoordinate(2, 1));

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            bool canMove =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 1),
                    GridFootprint.TwoByTwo);

            Assert.IsFalse(canMove);
        }
        
        
    }
}