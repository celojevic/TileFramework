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
                    GridFootprint.TwoByTwo,null);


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
                    GridFootprint.TwoByTwo,null);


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
                    GridFootprint.TwoByTwo,null);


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
                    GridFootprint.TwoByTwo,null);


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
                    null,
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
                    null,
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
                    null,
                    new TileCoordinate(1, 1),
                    new TileCoordinate(2, 2),
                    GridFootprint.TwoByTwo);


            Assert.IsTrue(result);
        }


        [Test]
        public void CanMove_BlockedCardinalBoundary_ReturnsFalse()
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

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            bool canMove =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);

            Assert.IsFalse(canMove);
        }


        [Test]
        public void CanMove_OpenCardinalBoundary_ReturnsTrue()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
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
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);

            Assert.IsTrue(canMove);
        }


        [Test]
        public void CanMove_BlockedBoundaryOnlyAffectsThatDirection()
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

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            bool horizontal =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);

            bool vertical =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(0, 1),
                    GridFootprint.OneByOne);

            Assert.IsFalse(horizontal);
            Assert.IsTrue(vertical);
        }

        [Test]
        public void CanMove_BlockedBoundaryBlocksBothDirections()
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

            GridFootprintValidator<GridNode> validator =
                new GridFootprintValidator<GridNode>();

            bool forward =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    GridFootprint.OneByOne);

            bool reverse =
                validator.CanMove(
                    grid,
                    null,
                    traversal,
                    new TileCoordinate(1, 0),
                    new TileCoordinate(0, 0),
                    GridFootprint.OneByOne);

            Assert.IsFalse(forward);
            Assert.IsFalse(reverse);
        }
        
        
    }

}