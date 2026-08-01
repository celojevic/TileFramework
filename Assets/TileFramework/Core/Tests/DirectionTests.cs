using NUnit.Framework;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests
{
    public class DirectionTests
    {
        
        [Test]
        public void North_ReturnsCorrectOffset()
        {
            Assert.AreEqual(TileCoordinate.Up, Direction.North.ToOffset());
        }

        [Test]
        public void South_ReturnsCorrectOffset()
        {
            Assert.AreEqual(TileCoordinate.Down, Direction.South.ToOffset());
        }

        [Test]
        public void East_ReturnsCorrectOffset()
        {
            Assert.AreEqual(TileCoordinate.Right, Direction.East.ToOffset());
        }

        [Test]
        public void West_ReturnsCorrectOffset()
        {
            Assert.AreEqual(TileCoordinate.Left, Direction.West.ToOffset());
        }

        [Test]
        public void DiagonalOffsets_Work()
        {
            Assert.AreEqual(new TileCoordinate(1, 1), Direction.NorthEast.ToOffset());
            Assert.AreEqual(new TileCoordinate(-1, 1), Direction.NorthWest.ToOffset());
            Assert.AreEqual(new TileCoordinate(1, -1), Direction.SouthEast.ToOffset());
            Assert.AreEqual(new TileCoordinate(-1, -1), Direction.SouthWest.ToOffset());
        }

        [Test]
        public void Opposite_ReturnsCorrectDirection()
        {
            Assert.AreEqual(Direction.South, Direction.North.Opposite());
            Assert.AreEqual(Direction.North, Direction.South.Opposite());
            Assert.AreEqual(Direction.West, Direction.East.Opposite());
            Assert.AreEqual(Direction.East, Direction.West.Opposite());
            Assert.AreEqual(Direction.SouthWest, Direction.NorthEast.Opposite());
        }

        [Test]
        public void CardinalDetection_Works()
        {
            Assert.IsTrue(Direction.North.IsCardinal());
            Assert.IsTrue(Direction.South.IsCardinal());
            Assert.IsTrue(Direction.East.IsCardinal());
            Assert.IsTrue(Direction.West.IsCardinal());

            Assert.IsFalse(Direction.NorthEast.IsCardinal());
        }

        [Test]
        public void DiagonalDetection_Works()
        {
            Assert.IsTrue(Direction.NorthEast.IsDiagonal());
            Assert.IsTrue(Direction.NorthWest.IsDiagonal());
            Assert.IsTrue(Direction.SouthEast.IsDiagonal());
            Assert.IsTrue(Direction.SouthWest.IsDiagonal());

            Assert.IsFalse(Direction.North.IsDiagonal());
        }
    }
}