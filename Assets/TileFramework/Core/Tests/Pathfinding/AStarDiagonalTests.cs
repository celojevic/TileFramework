using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Pathfinding
{
    public sealed class AStarDiagonalTests
    {
        private static AStarPathService<GridNode> CreateService(
            NeighborMode mode)
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    mode);

            return new AStarPathService<GridNode>(
                grid,
                new AStarPathfinder<GridNode>(),
                HeuristicType.Manhattan,
                new DefaultMovementRule<GridNode>(),
                new OccupancyMap());
        }


        [Test]
        public void EightWayMovement_UsesDiagonalPath()
        {
            var service =
                CreateService(
                    NeighborMode.EightWay);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                2,
                path.Nodes.Count);
        }


        [Test]
        public void OrthogonalMovement_DoesNotUseDiagonal()
        {
            var service =
                CreateService(
                    NeighborMode.Orthogonal);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1));

            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                3,
                path.Nodes.Count);
        }


        [Test]
        public void EightWayMovement_EndsAtDestination()
        {
            var service =
                CreateService(
                    NeighborMode.EightWay);

            Path path =
                service.FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(2, 2));

            Assert.AreEqual(
                new TileCoordinate(2, 2),
                path.Nodes[^1]);
        }
    }
}