using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Pathfinding
{
    public sealed class AStarCornerCuttingTests
    {
        private static SquareGrid CreateGrid()
        {
            return new SquareGrid(
                new GridBounds(2, 2),
                NeighborMode.EightWay);
        }


        private static OccupancyMap CreateOccupancy()
        {
            return new OccupancyMap();
        }

        private static AStarPathService<GridNode> CreateService(
            SquareGrid grid,
            OccupancyMap occupancy)
        {
            IMovementRule<GridNode> movementRule =
                new OccupancyMovementRule<GridNode>(
                    new DefaultMovementRule<GridNode>(),
                    occupancy);


            return new AStarPathService<GridNode>(
                grid,
                new AStarPathfinder<GridNode>(),
                HeuristicType.Octile,
                movementRule,
                occupancy);
        }


        [Test]
        public void DiagonalBlocked_WhenBothAdjacentTilesOccupied()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();


            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            occupancy.TryOccupy(
                new TileCoordinate(0, 1));


            Path path =
                CreateService(
                    grid,
                    occupancy)
                .FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1));


            Assert.IsFalse(
                path.Success);
        }

        [Test]
        public void DiagonalBlocked_WhenHorizontalTileOccupied_DoesNotUseDiagonal()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();


            occupancy.TryOccupy(
                new TileCoordinate(1, 0));


            Path path =
                CreateService(
                        grid,
                        occupancy)
                    .FindPath(
                        new TileCoordinate(0, 0),
                        new TileCoordinate(1, 1));


            Assert.IsTrue(
                path.Success);


            Assert.AreNotEqual(
                2,
                path.Nodes.Count);
        }

        [Test]
        public void DiagonalBlocked_WhenVerticalTileOccupied_DoesNotUseDiagonal()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();


            occupancy.TryOccupy(
                new TileCoordinate(0, 1));


            Path path =
                CreateService(
                        grid,
                        occupancy)
                    .FindPath(
                        new TileCoordinate(0, 0),
                        new TileCoordinate(1, 1));


            Assert.IsTrue(
                path.Success);


            Assert.AreNotEqual(
                2,
                path.Nodes.Count);
        }


        [Test]
        public void DiagonalAllowed_WhenAdjacentTilesFree()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();


            Path path =
                CreateService(
                    grid,
                    occupancy)
                .FindPath(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1));


            Assert.IsTrue(
                path.Success);

            Assert.AreEqual(
                2,
                path.Nodes.Count);
        }
    }
}