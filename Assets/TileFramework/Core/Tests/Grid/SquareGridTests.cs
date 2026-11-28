using System.Collections;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests.Grid
{

    public class SquareGridTests
    {
        private SquareGrid _grid;

        [Test]
        public void EveryCoordinate_HasNode()
        {
            foreach (var coordinate in _grid.Bounds.Enumerate())
            {
                Assert.NotNull(_grid.GetNode(coordinate));
            }
        }

        [Test]
        public void GetNode_OutsideBounds_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(() => { _grid.GetNode(new TileCoordinate(100, 100)); });
        }

        [Test]
        public void Neighbors_DoNotContainDiagonals()
        {
            var neighbors = _grid.GetNeighbors(new TileCoordinate(5, 5));

            var coordinates = neighbors
                .Select(n => n.Coordinate)
                .ToHashSet();

            Assert.IsFalse(coordinates.Contains(new TileCoordinate(4, 4)));
            Assert.IsFalse(coordinates.Contains(new TileCoordinate(6, 6)));
            Assert.IsFalse(coordinates.Contains(new TileCoordinate(4, 6)));
            Assert.IsFalse(coordinates.Contains(new TileCoordinate(6, 4)));
        }

        [SetUp]
        public void Setup()
        {
            _grid = new SquareGrid(new GridBounds(10, 10));
        }

        [Test]
        public void Constructor_CreatesCorrectSize()
        {
            Assert.AreEqual(10, _grid.Width);
            Assert.AreEqual(10, _grid.Height);
        }

        [Test]
        public void Contains_ValidCoordinate_ReturnsTrue()
        {
            Assert.IsTrue(_grid.Contains(new TileCoordinate(0, 0)));
            Assert.IsTrue(_grid.Contains(new TileCoordinate(5, 5)));
            Assert.IsTrue(_grid.Contains(new TileCoordinate(9, 9)));
        }

        [Test]
        public void Contains_InvalidCoordinate_ReturnsFalse()
        {
            Assert.IsFalse(_grid.Contains(new TileCoordinate(-1, 0)));
            Assert.IsFalse(_grid.Contains(new TileCoordinate(0, -1)));
            Assert.IsFalse(_grid.Contains(new TileCoordinate(10, 0)));
            Assert.IsFalse(_grid.Contains(new TileCoordinate(0, 10)));
        }

        [Test]
        public void GetNode_ReturnsCorrectCoordinate()
        {
            var node = _grid.GetNode(new TileCoordinate(4, 7));

            Assert.AreEqual(new TileCoordinate(4, 7), node.Coordinate);
        }

        [Test]
        public void TryGetNode_ReturnsTrueWhenExists()
        {
            var result = _grid.TryGetNode(new TileCoordinate(2, 3), out var node);

            Assert.IsTrue(result);
            Assert.NotNull(node);
            Assert.AreEqual(new TileCoordinate(2, 3), node.Coordinate);
        }

        [Test]
        public void TryGetNode_ReturnsFalseOutsideBounds()
        {
            var result = _grid.TryGetNode(new TileCoordinate(20, 20), out var node);

            Assert.IsFalse(result);
            Assert.IsNull(node);
        }

        [Test]
        public void AllNodes_DefaultWalkable()
        {
            foreach (var coordinate in _grid.Bounds.Enumerate())
            {
                var node = _grid.GetNode(coordinate);

                Assert.IsTrue(node.Walkable);
            }
        }

        [Test]
        public void AllNodes_DefaultCostIsOne()
        {
            foreach (var coordinate in _grid.Bounds.Enumerate())
            {
                var node = _grid.GetNode(coordinate);

                Assert.AreEqual(1f, node.Cost);
            }
        }

        [Test]
        public void CenterNode_ReturnsFourNeighbors()
        {
            var neighbors = _grid.GetNeighbors(new TileCoordinate(5, 5));

            Assert.AreEqual(4, neighbors.Count);
        }

        [Test]
        public void CornerNode_ReturnsTwoNeighbors()
        {
            var neighbors = _grid.GetNeighbors(new TileCoordinate(0, 0));

            Assert.AreEqual(2, neighbors.Count);
        }

        [Test]
        public void EdgeNode_ReturnsThreeNeighbors()
        {
            var neighbors = _grid.GetNeighbors(new TileCoordinate(5, 0));

            Assert.AreEqual(3, neighbors.Count);
        }

        [Test]
        public void Neighbors_AreCorrectCoordinates()
        {
            var neighbors = _grid.GetNeighbors(new TileCoordinate(5, 5));

            var coordinates = neighbors
                .Select(n => n.Coordinate)
                .ToList();

            Assert.Contains(new TileCoordinate(5, 6), coordinates);
            Assert.Contains(new TileCoordinate(5, 4), coordinates);
            Assert.Contains(new TileCoordinate(4, 5), coordinates);
            Assert.Contains(new TileCoordinate(6, 5), coordinates);

            Assert.AreEqual(4, coordinates.Count);
        }

        [Test]
        public void SingleTileGrid_ContainsOnlyOneTile()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(1, 1));

            Assert.IsTrue(
                grid.Contains(
                    new TileCoordinate(0, 0)));

            Assert.IsFalse(
                grid.Contains(
                    new TileCoordinate(1, 0)));

            Assert.IsFalse(
                grid.Contains(
                    new TileCoordinate(0, 1)));
        }
        
        [Test]
        public void ZeroWidthGrid_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridBounds(0, 5));
        }


        [Test]
        public void ZeroHeightGrid_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new GridBounds(5, 0));
        }
        
        [Test]
        public void GetNeighbors_CenterEightWay_ReturnsEightNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.EightWay);

            IReadOnlyList<GridNode> neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(2, 2));

            Assert.AreEqual(
                8,
                neighbors.Count);
        }
        
        [Test]
        public void GetNeighbors_CornerEightWay_ReturnsThreeNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5),
                    NeighborMode.EightWay);

            IReadOnlyList<GridNode> neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(0, 0));

            Assert.AreEqual(
                3,
                neighbors.Count);
        }

        [Test]
        public void MinimumCost_TracksCheapestAssignedCost()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3));

            Assert.AreEqual(
                1f,
                grid.MinimumCost);

            grid.GetNode(
                    new TileCoordinate(1, 1))
                .Cost = 0.25f;

            grid.GetNode(
                    new TileCoordinate(2, 2))
                .Cost = 5f;

            Assert.AreEqual(
                0.25f,
                grid.MinimumCost);
        }

        [Test]
        public void LayeredBounds_NodesStayOnFirstLayer()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3, 2));

            Assert.AreEqual(
                new TileCoordinate(1, 1, 0),
                grid.GetNode(
                    new TileCoordinate(1, 1)).Coordinate);
        }

        [Test]
        public void GetNeighbors_SecondCall_DoesNotOverwriteFirstResult()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(5, 5));

            var first =
                grid.GetNeighbors(
                    new TileCoordinate(0, 0));

            int firstCount = first.Count;

            grid.GetNeighbors(
                new TileCoordinate(2, 2));

            Assert.AreEqual(2, firstCount);
            Assert.AreEqual(2, first.Count);
        }
    }
}