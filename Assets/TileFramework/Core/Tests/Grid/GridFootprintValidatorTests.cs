using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class GridFootprintValidatorTests
    {
        private static SquareGrid CreateGrid(
            int width = 5,
            int height = 5)
        {
            return new SquareGrid(
                new GridBounds(width, height),
                NeighborMode.EightWay);
        }


        private static OccupancyMap CreateOccupancy()
        {
            return new OccupancyMap();
        }


        private static GridFootprintValidator<GridNode> CreateValidator()
        {
            return new GridFootprintValidator<GridNode>();
        }


        [Test]
        public void CanOccupy_TwoByTwo_ChecksEveryTile()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo);


            Assert.IsTrue(result);
        }


        [Test]
        public void CanOccupy_TwoByTwo_OccupiedAnyTile_ReturnsFalse()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(2, 2));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanOccupy_TwoByTwo_BlockedAnyTile_ReturnsFalse()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            grid.GetNode(
                new TileCoordinate(2, 2))
                .Walkable = false;

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanOccupy_TwoByTwo_OutsideGrid_ReturnsFalse()
        {
            SquareGrid grid =
                CreateGrid(
                    2,
                    2);

            OccupancyMap occupancy =
                CreateOccupancy();

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_Cardinal_TwoByTwo_RequiresDestinationFootprint()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(3, 1));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 1),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_Diagonal_TwoByTwo_RequiresBothIntermediateFootprints()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(2, 1));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_Diagonal_TwoByTwo_AllowsMoveWhenBothTransitionsFit()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);


            Assert.IsTrue(result);
        }
    }
}