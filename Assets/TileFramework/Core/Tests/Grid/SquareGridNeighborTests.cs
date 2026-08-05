using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Tests.Grid
{
    public sealed class SquareGridNeighborTests
    {
        [Test]
        public void OrthogonalMode_ReturnsFourNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            var neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(1, 1));

            Assert.AreEqual(
                4,
                neighbors.Count);
        }


        [Test]
        public void EightWayMode_ReturnsEightNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.EightWay);

            var neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(1, 1));

            Assert.AreEqual(
                8,
                neighbors.Count);
        }


        [Test]
        public void OrthogonalCorner_ReturnsTwoNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.Orthogonal);

            var neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(0, 0));

            Assert.AreEqual(
                2,
                neighbors.Count);
        }


        [Test]
        public void EightWayCorner_ReturnsThreeNeighbors()
        {
            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(3, 3),
                    NeighborMode.EightWay);

            var neighbors =
                grid.GetNeighbors(
                    new TileCoordinate(0, 0));

            Assert.AreEqual(
                3,
                neighbors.Count);
        }
    }
}