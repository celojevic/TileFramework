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
                new TileCoordinate(2, 1),
                new TileCoordinate(3, 1));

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
        
        [Test]
        public void CanMove_TwoByTwo_BlockedSecondBoundary_ReturnsFalse()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(2, 2),
                new TileCoordinate(3, 2));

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
        
        [Test]
        public void CanMove_TwoByTwo_AllMovementBoundariesOpen_ReturnsTrue()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            TraversalMap traversal =
                new TraversalMap();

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

            Assert.IsTrue(canMove);
        }
        
        [Test]
        public void StartEqualsGoal_ReturnsSingleNodePath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(2, 2),
                    new TileCoordinate(2, 2));

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsTrue(path.Success);

            Assert.AreEqual(
                1,
                path.Length);

            Assert.AreEqual(
                new TileCoordinate(2, 2),
                path.Nodes[0]);
        }
        
        [Test]
        public void OccupiedStart_ReturnsFailedPath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            TileCoordinate start =
                new TileCoordinate(0, 0);

            occupancy.TryOccupy(start);

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    start,
                    new TileCoordinate(4, 0),
                    occupancy);

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsFalse(path.Success);
        }
        
        [Test]
        public void OccupiedGoal_ReturnsFailedPath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            TileCoordinate goal =
                new TileCoordinate(4, 0);

            occupancy.TryOccupy(goal);

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    goal,
                    occupancy);

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsFalse(path.Success);
        }
        
        [Test]
        public void OneByTwo_Footprint_CanMove()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0),
                    occupancy);

            request.Footprint =
                new GridFootprint(1, 2);

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsTrue(path.Success);
        }
        
        [Test]
        public void ThreeByThree_Footprint_FitsOnLargeEnoughGrid()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            Assert.IsTrue(
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new GridFootprint(3, 3),
                    null));
        }
        
        [Test]
        public void ThreeByThree_Footprint_FailsAtBoundary()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            Assert.IsFalse(
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(3, 3),
                    new GridFootprint(3, 3),
                    null));
        }
        
        [Test]
        public void OccupiedTileAndBlockedBoundary_BothPreventMovement()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            TraversalMap traversal =
                new TraversalMap();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            traversal.Block(
                new TileCoordinate(0, 0),
                new TileCoordinate(0, 1));

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            Assert.IsFalse(
                validator.CanMove(
                    grid,
                    occupancy,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne));
        }
        
        [Test]
        public void TwoByTwo_FailsWhenInternalWallSplitsFootprint()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            TraversalMap traversal =
                new TraversalMap();

            traversal.Block(
                new TileCoordinate(1, 1),
                new TileCoordinate(2, 1));

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            Assert.IsFalse(
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo,
                    traversal));
        }
        
        [Test]
        public void TwoByTwo_CanUseUniformElevation()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            ElevationMap elevation =
                new ElevationMap();

            IMovementRule<GridNode> movementRule =
                new ElevationMovementRule<GridNode>(
                    new DefaultMovementRule<GridNode>(),
                    elevation,
                    new StepElevationMovementRule());

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    movementRule,
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap());

            Path path =
                service.FindPath(
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(path.Success);
        }
        
        private static void AssertPathIsValid(
            Path path,
            TileCoordinate start,
            TileCoordinate goal)
        {
            Assert.IsTrue(path.Success);
            Assert.Greater(path.Nodes.Count, 0);

            Assert.AreEqual(
                start,
                path.Start);

            Assert.AreEqual(
                goal,
                path.End);

            for (int i = 1; i < path.Nodes.Count; i++)
            {
                int dx =
                    System.Math.Abs(
                        path.Nodes[i].X -
                        path.Nodes[i - 1].X);

                int dy =
                    System.Math.Abs(
                        path.Nodes[i].Y -
                        path.Nodes[i - 1].Y);

                Assert.LessOrEqual(dx, 1);
                Assert.LessOrEqual(dy, 1);

                Assert.IsFalse(
                    dx == 0 &&
                    dy == 0);
            }
        }
        
        [Test]
        public void FindPath_RepeatedSameRequest_AlwaysProducesValidPath()
        {
            SquareGrid grid =
                CreateGrid();

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            for (int i = 0; i < 100; i++)
            {
                Path path =
                    pathfinder.FindPath(request);

                Assert.IsTrue(
                    path.Success);

                Assert.AreEqual(
                    new TileCoordinate(0, 0),
                    path.Start);

                Assert.AreEqual(
                    new TileCoordinate(4, 4),
                    path.End);
            }
        }
        
        [Test]
        public void FindPath_DifferentRequests_DoNotShareState()
        {
            SquareGrid grid =
                CreateGrid();

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            PathRequest<GridNode> firstRequest =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));

            PathRequest<GridNode> secondRequest =
                CreateRequest(
                    grid,
                    new TileCoordinate(4, 4),
                    new TileCoordinate(0, 4));

            Path first =
                pathfinder.FindPath(
                    firstRequest);

            Path second =
                pathfinder.FindPath(
                    secondRequest);

            Assert.IsTrue(first.Success);
            Assert.IsTrue(second.Success);

            Assert.AreEqual(
                firstRequest.Start,
                first.Start);

            Assert.AreEqual(
                firstRequest.Goal,
                first.End);

            Assert.AreEqual(
                secondRequest.Start,
                second.Start);

            Assert.AreEqual(
                secondRequest.Goal,
                second.End);
        }
        
        [Test]
        public void FindPath_FailedThenSuccessful_DoesNotLeakState()
        {
            SquareGrid grid =
                CreateGrid();

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            grid.GetNode(
                    new TileCoordinate(1, 0))
                .Walkable = false;

            grid.GetNode(
                    new TileCoordinate(0, 1))
                .Walkable = false;

            PathRequest<GridNode> failedRequest =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Path failed =
                pathfinder.FindPath(
                    failedRequest);

            Assert.IsFalse(
                failed.Success);


            grid.GetNode(
                    new TileCoordinate(1, 0))
                .Walkable = true;

            grid.GetNode(
                    new TileCoordinate(0, 1))
                .Walkable = true;


            PathRequest<GridNode> successfulRequest =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Path successful =
                pathfinder.FindPath(
                    successfulRequest);

            Assert.IsTrue(
                successful.Success);
        }
        
        [Test]
        public void FindPath_OccupancyChangesBetweenSearches_IsRespected()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                new OccupancyMap();

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0),
                    occupancy);

            Path first =
                pathfinder.FindPath(
                    request);

            Assert.IsTrue(
                first.Success);


            occupancy.TryOccupy(
                new TileCoordinate(2, 0));


            Path second =
                pathfinder.FindPath(
                    request);

            Assert.IsTrue(
                second.Success);

            CollectionAssert.DoesNotContain(
                second.Nodes,
                new TileCoordinate(2, 0));
        }
        
        [Test]
        public void FindPath_TraversalChangesBetweenSearches_IsRespected()
        {
            SquareGrid grid =
                CreateGrid();

            TraversalMap traversal =
                new TraversalMap();

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));

            request.TraversalMap =
                traversal;

            Path first =
                pathfinder.FindPath(
                    request);

            Assert.IsTrue(
                first.Success);


            traversal.Block(
                new TileCoordinate(1, 0),
                new TileCoordinate(2, 0));


            Path second =
                pathfinder.FindPath(
                    request);

            Assert.IsTrue(
                second.Success);

            for (int i = 1; i < second.Nodes.Count; i++)
            {
                Assert.IsFalse(
                    second.Nodes[i - 1] ==
                    new TileCoordinate(1, 0) &&
                    second.Nodes[i] ==
                    new TileCoordinate(2, 0));

                Assert.IsFalse(
                    second.Nodes[i - 1] ==
                    new TileCoordinate(2, 0) &&
                    second.Nodes[i] ==
                    new TileCoordinate(1, 0));
            }
        }
        
        [Test]
        public void PriorityQueue_NodeCanBeReusedAfterDequeue()
        {
            PriorityQueue<PathNode> queue =
                new PriorityQueue<PathNode>();

            PathNode node =
                new PathNode(
                    new TileCoordinate(0, 0));

            node.G = 1f;

            queue.Enqueue(
                node,
                1f);

            Assert.AreSame(
                node,
                queue.Dequeue());

            node.G = 2f;

            queue.Enqueue(
                node,
                2f);

            Assert.AreSame(
                node,
                queue.Peek());
        }

        #region Perf and alloc hardening

        [Test]
        public void FindPath_LargeGrid_RepeatedSearchesRemainSuccessful()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(100, 100),
                    NeighborMode.EightWay);

            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            var start = new TileCoordinate(0, 0);
            var goal = new TileCoordinate(99, 99);
            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    start,
                    goal);

            for (int i = 0; i < 100; i++)
            {
                Path path =
                    pathfinder.FindPath(
                        request);

                Assert.IsTrue(
                    path.Success);
                
                AssertPathIsValid(path, start, goal);
            }
        }
        
        [Test]
        public void FindPath_TwoByTwo_LargeGrid_RepeatedSearchesRemainSuccessful()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(100, 100),
                    NeighborMode.EightWay);

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Octile,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap(),
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap());

            var start = new TileCoordinate(0, 0);
            var goal = new TileCoordinate(98, 98);
            
            for (int i = 0; i < 100; i++)
            {
                Path path =
                    service.FindPath(
                        start,
                        goal,
                        GridFootprint.TwoByTwo);

                Assert.IsTrue(
                    path.Success);
                
                AssertPathIsValid(path, start, goal);
            }
        }
        
        private static void AssertFootprintContains(
            TileCoordinate anchor,
            TileCoordinate destination,
            GridFootprint footprint)
        {
            Assert.GreaterOrEqual(
                destination.X,
                anchor.X);

            Assert.Less(
                destination.X,
                anchor.X + footprint.Width);

            Assert.GreaterOrEqual(
                destination.Y,
                anchor.Y);

            Assert.Less(
                destination.Y,
                anchor.Y + footprint.Height);
        }

        #endregion

        #region Path Links

        [Test]
        public void FindPath_UsesPathLink()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            PathLinkMap links =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    1f);

            links.Add(link);

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                1f,
                path.Cost,
                0.0001f);
        }
        
        [Test]
        public void FindPath_PathLinkUsesLinkCost()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            occupancy.TryOccupy(
                new TileCoordinate(0, 1));

            PathLinkMap links =
                new PathLinkMap();

            PathLink link =
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    7f);

            links.Add(link);

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                7f,
                path.Cost,
                0.0001f);
        }
        
        [Test]
        public void FindPath_DisabledPathLink_IsIgnored()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    1f,
                    true,
                    false));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Assert.IsTrue(
                path.Success);

            Assert.Greater(
                path.Cost,
                1f);
        }
        
        [Test]
        public void FindPath_PathLinkWithInvalidFootprint_IsIgnored()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            occupancy.TryOccupy(
                new TileCoordinate(2, 2));

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    1f));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo);

            Assert.IsTrue(
                path.Success);

            Assert.AreNotEqual(
                new TileCoordinate(1, 1),
                path.End);
        }
        
        [Test]
        public void FindPath_CheapPathLink_IsPreferredOverExpensiveGridRoute()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(10, 10),
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                new OccupancyMap();

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(9, 9),
                    1f));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy,
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(9, 9));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                1f,
                path.Cost,
                0.0001f);
        }
        
        [Test]
        public void FindPath_ExpensivePathLink_IsNotPreferred()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    100f));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap(),
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                8f,
                path.Cost,
                0.0001f);
        }
        
        [Test]
        public void FindPath_OneWayPathLink_OnlyWorksForward()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.Orthogonal);

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4),
                    1f,
                    false));

            AStarPathService<GridNode> service =
                new AStarPathService<GridNode>(
                    grid,
                    new AStarPathfinder<GridNode>(),
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    new OccupancyMap(),
                    new GridFootprintValidator<GridNode>(),
                    new TraversalMap(),
                    links);

            Path forward =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 4));

            Path backward =
                service.FindPath(
                    new TileCoordinate(4, 4),
                    new TileCoordinate(0, 0));

            Assert.IsTrue(
                forward.Success);

            Assert.AreEqual(
                1f,
                forward.Cost,
                0.0001f);

            Assert.IsTrue(
                backward.Success);

            Assert.Greater(
                backward.Cost,
                1f);
        }


        [Test]
        public void PathLinks_WithoutFootprintValidator_DoNotEnterUnwalkableTile()
        {
            SquareGrid grid =
                CreateGrid(5, 1);

            grid.GetNode(new TileCoordinate(1, 0)).Walkable = false;
            grid.GetNode(new TileCoordinate(2, 0)).Walkable = false;

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 0)));

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(4, 0));

            request.FootprintValidator = null;
            request.PathLinks = links;

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsFalse(
                path.Success);
        }


        [Test]
        public void PathLinks_RespectTraversalInsideFootprintAtDestination()
        {
            SquareGrid grid =
                CreateGrid(7, 3);

            for (int x = 2; x <= 4; x++)
            {
                for (int y = 0; y < 3; y++)
                {
                    grid.GetNode(new TileCoordinate(x, y)).Walkable = false;
                }
            }

            TraversalMap traversal =
                new TraversalMap();

            // Wall splitting the 2x1 footprint at the link destination.
            traversal.Block(
                new TileCoordinate(5, 0),
                new TileCoordinate(6, 0));

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 0)));

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 1));

            request.Footprint = new GridFootprint(2, 1);
            request.TraversalMap = traversal;
            request.PathLinks = links;

            Path path =
                new AStarPathfinder<GridNode>()
                    .FindPath(request);

            Assert.IsFalse(
                path.Success);
        }

        #endregion

        private static AStarPathService<GridNode> CreateLinkService(
            SquareGrid grid,
            IPathLinkMap links)
        {
            return new AStarPathService<GridNode>(
                grid,
                new AStarPathfinder<GridNode>(),
                HeuristicType.Manhattan,
                new DefaultMovementRule<GridNode>(),
                new OccupancyMap(),
                new GridFootprintValidator<GridNode>(),
                new TraversalMap(),
                links);
        }


        [Test]
        public void FindPath_ChainedPathLinks_ReturnsCheapestPath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(30, 3),
                    NeighborMode.Orthogonal);

            PathLinkMap links =
                new PathLinkMap();

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(10, 0),
                    1f));

            links.Add(
                new PathLink(
                    new TileCoordinate(11, 0),
                    new TileCoordinate(29, 0),
                    1f));

            Path path =
                CreateLinkService(grid, links)
                    .FindPath(
                        new TileCoordinate(0, 0),
                        new TileCoordinate(29, 0));

            Assert.IsTrue(
                path.Success);

            // link, one step, link
            Assert.AreEqual(
                3f,
                path.Cost,
                0.0001f);
        }


        [Test]
        public void FindPath_LinkBehindStart_IsStillUsedWhenCheaper()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(30, 3),
                    NeighborMode.Orthogonal);

            PathLinkMap links =
                new PathLinkMap();

            // Entry lies in the opposite direction from the goal.
            links.Add(
                new PathLink(
                    new TileCoordinate(2, 0),
                    new TileCoordinate(29, 0),
                    1f));

            Path path =
                CreateLinkService(grid, links)
                    .FindPath(
                        new TileCoordinate(5, 0),
                        new TileCoordinate(29, 0));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                4f,
                path.Cost,
                0.0001f);
        }


        [Test]
        public void FindPath_EmptyLinkMap_MatchesSearchWithoutLinks()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(12, 12),
                    NeighborMode.Orthogonal);

            grid.GetNode(new TileCoordinate(5, 5)).Walkable = false;
            grid.GetNode(new TileCoordinate(5, 6)).Walkable = false;

            Path withMap =
                CreateLinkService(grid, new PathLinkMap())
                    .FindPath(
                        new TileCoordinate(0, 5),
                        new TileCoordinate(11, 5));

            Path withoutMap =
                CreateLinkService(grid, null)
                    .FindPath(
                        new TileCoordinate(0, 5),
                        new TileCoordinate(11, 5));

            Assert.IsTrue(
                withMap.Success);

            Assert.AreEqual(
                withoutMap.Cost,
                withMap.Cost,
                0.0001f);
        }


        [Test]
        public void FindPath_ManyPathLinks_StillReturnsCheapestPath()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(40, 40),
                    NeighborMode.Orthogonal);

            PathLinkMap links =
                new PathLinkMap();

            // More links than the estimate handles, which switches the
            // search to no estimate at all.
            for (int i = 0; i < 20; i++)
            {
                links.Add(
                    new PathLink(
                        new TileCoordinate(i, 20),
                        new TileCoordinate(i, 30),
                        5f));
            }

            links.Add(
                new PathLink(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(39, 39),
                    2f));

            Path path =
                CreateLinkService(grid, links)
                    .FindPath(
                        new TileCoordinate(1, 0),
                        new TileCoordinate(39, 39));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                3f,
                path.Cost,
                0.0001f);
        }

        [Test]
        public void FindPath_OnePathfinderAcrossDifferentGrids_DoesNotLeakState()
        {
            AStarPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();

            SquareGrid small =
                new SquareGrid(
                    new GridBounds(5, 5));

            SquareGrid wide =
                new SquareGrid(
                    new GridBounds(
                        new TileCoordinate(-4, -2),
                        new TileCoordinate(4, 1)));

            Path first =
                pathfinder.FindPath(
                    CreateRequest(
                        small,
                        new TileCoordinate(0, 0),
                        new TileCoordinate(4, 4)));

            Path second =
                pathfinder.FindPath(
                    CreateRequest(
                        wide,
                        new TileCoordinate(-4, -2),
                        new TileCoordinate(3, 0)));

            small.GetNode(new TileCoordinate(1, 0)).Walkable = false;
            small.GetNode(new TileCoordinate(0, 1)).Walkable = false;

            Path blocked =
                pathfinder.FindPath(
                    CreateRequest(
                        small,
                        new TileCoordinate(0, 0),
                        new TileCoordinate(4, 4)));

            small.GetNode(new TileCoordinate(1, 0)).Walkable = true;

            Path reopened =
                pathfinder.FindPath(
                    CreateRequest(
                        small,
                        new TileCoordinate(0, 0),
                        new TileCoordinate(4, 4)));

            Assert.IsTrue(first.Success);
            Assert.AreEqual(8f, first.Cost, 0.0001f);

            Assert.IsTrue(second.Success);
            Assert.AreEqual(9f, second.Cost, 0.0001f);

            Assert.IsFalse(blocked.Success);

            Assert.IsTrue(reopened.Success);
            Assert.AreEqual(8f, reopened.Cost, 0.0001f);
            Assert.AreEqual(new TileCoordinate(0, 0), reopened.Nodes[0]);
            Assert.AreEqual(new TileCoordinate(4, 4), reopened.Nodes[^1]);
        }

        [Test]
        public void FindPath_RequestWithOnlyGridAndEndpoints_UsesDefaults()
        {
            Path path =
                new AStarPathfinder<GridNode>().FindPath(
                    new PathRequest<GridNode>
                    {
                        Grid = new SquareGrid(new GridBounds(4, 4)),
                        Start = new TileCoordinate(0, 0),
                        Goal = new TileCoordinate(3, 0)
                    });

            Assert.IsTrue(path.Success);
            Assert.AreEqual(4, path.Length);
        }

        private static SquareGrid CreateWalledOffGoalGrid()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(10, 10));

            // Column x = 7 is solid, so nothing right of it is reachable.
            for (int y = 0; y < 10; y++)
            {
                grid.GetNode(new TileCoordinate(7, y)).Walkable = false;
            }

            return grid;
        }


        [Test]
        public void FindPath_MaxIterations_StopsSearchEarly()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(20, 20));

            PathRequest<GridNode> request =
                CreateRequest(
                    grid,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(19, 19));

            request.Options =
                new PathOptions
                {
                    MaxIterations = 5
                };

            Path capped =
                new AStarPathfinder<GridNode>().FindPath(request);

            request.Options =
                new PathOptions
                {
                    MaxIterations = 10000
                };

            Path uncapped =
                new AStarPathfinder<GridNode>().FindPath(request);

            Assert.IsFalse(capped.Success);
            Assert.IsTrue(uncapped.Success);
            Assert.IsFalse(uncapped.IsPartial);
        }


        [Test]
        public void FindPath_UnreachableGoal_WithoutPartialPath_Fails()
        {
            PathRequest<GridNode> request =
                CreateRequest(
                    CreateWalledOffGoalGrid(),
                    new TileCoordinate(0, 5),
                    new TileCoordinate(9, 5));

            Path path =
                new AStarPathfinder<GridNode>().FindPath(request);

            Assert.IsFalse(path.Success);
            Assert.IsFalse(path.IsPartial);
        }


        [Test]
        public void FindPath_UnreachableGoal_WithPartialPath_EndsAtNearestTile()
        {
            PathRequest<GridNode> request =
                CreateRequest(
                    CreateWalledOffGoalGrid(),
                    new TileCoordinate(0, 5),
                    new TileCoordinate(9, 5));

            request.Options =
                new PathOptions
                {
                    AllowPartialPath = true
                };

            Path path =
                new AStarPathfinder<GridNode>().FindPath(request);

            Assert.IsTrue(path.Success);
            Assert.IsTrue(path.IsPartial);
            Assert.AreEqual(new TileCoordinate(0, 5), path.Start);
            Assert.AreEqual(new TileCoordinate(6, 5), path.End);
            Assert.AreEqual(6f, path.Cost, 0.0001f);
        }
    }
}