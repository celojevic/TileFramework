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
            int height = 5,
            NeighborMode neighborMode = NeighborMode.EightWay)
        {
            return new SquareGrid(
                new GridBounds(width, height),
                neighborMode);
        }


        private static GridFootprintValidator<GridNode> CreateValidator()
        {
            return new GridFootprintValidator<GridNode>();
        }


        private static OccupancyMap CreateOccupancy()
        {
            return new OccupancyMap();
        }


        [Test]
        public void CanMove_CardinalMove_Allows()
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
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);


            Assert.IsTrue(result);
        }


        [Test]
        public void CanMove_CardinalMove_BlockedDestination_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_DiagonalMove_Allows()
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
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    GridFootprint.OneByOne);


            Assert.IsTrue(result);
        }


        [Test]
        public void CanMove_DiagonalMove_HorizontalBlocked_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    GridFootprint.OneByOne);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_DiagonalMove_VerticalBlocked_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(0, 1));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    GridFootprint.OneByOne);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_DiagonalMove_BothBlocked_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            occupancy.TryOccupy(
                new TileCoordinate(0, 1));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    GridFootprint.OneByOne);


            Assert.IsFalse(result);
        }



        [Test]
        public void CanMove_TwoByTwo_CardinalMove_FailsWhenFootprintDoesNotFit()
        {
            SquareGrid grid =
                CreateGrid(
                    2,
                    2,
                    NeighborMode.Orthogonal);

            OccupancyMap occupancy =
                CreateOccupancy();

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanOccupy_TwoByTwo_RequiresAllTiles()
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
                    new GridFootprint(2, 2));


            Assert.IsTrue(result);


            occupancy.TryOccupy(
                new TileCoordinate(2, 2));


            result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanOccupy_TwoByTwo_FailsAtGridBoundary()
        {
            SquareGrid grid =
                CreateGrid(
                    2,
                    2,
                    NeighborMode.EightWay);

            OccupancyMap occupancy =
                CreateOccupancy();

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanOccupy(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_DestinationWalkableFalse_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            grid.GetNode(
                    new TileCoordinate(1, 0))
                .Walkable = false;

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_TwoByTwo_BlockedFootprintTile_Fails()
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
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(1, 2),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }

        [Test]
        public void CanMove_TwoByTwo_DiagonalMove_AllowsWhenClear()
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
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsTrue(result);
        }


        [Test]
        public void CanMove_TwoByTwo_DiagonalMove_BlockedHorizontalTransition_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            // Horizontal intermediate footprint:
            //
            // . X X
            // . X X
            //
            // Anchor (1,0)
            occupancy.TryOccupy(
                new TileCoordinate(1, 0));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_TwoByTwo_DiagonalMove_BlockedVerticalTransition_Fails()
        {
            SquareGrid grid =
                CreateGrid();

            OccupancyMap occupancy =
                CreateOccupancy();

            // Vertical intermediate footprint:
            // 
            // X X
            // X X
            //
            // Anchor (0,1)
            occupancy.TryOccupy(
                new TileCoordinate(0, 1));

            GridFootprintValidator<GridNode> validator =
                CreateValidator();


            bool result =
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_TwoByTwo_DiagonalMove_BlockedDestination_Fails()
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
                validator.CanMove(
                    grid,
                    occupancy,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1),
                    new GridFootprint(2, 2));


            Assert.IsFalse(result);
        }


        [Test]
        public void CanMove_TwoByTwo_CardinalMove_AllowsWhenClear()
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
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    new GridFootprint(2, 2));


            Assert.IsTrue(result);
        }
    }

}