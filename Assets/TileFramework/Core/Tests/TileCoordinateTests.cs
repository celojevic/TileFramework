using NUnit.Framework;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests
{
    public class TileCoordinateTests
    {
        [Test]
        public void Constructor_SetsValues()
        {
            var coord = new TileCoordinate(5, 8, 2);

            Assert.AreEqual(5, coord.X);
            Assert.AreEqual(8, coord.Y);
            Assert.AreEqual(2, coord.Z);
        }

        [Test]
        public void Equality_Works()
        {
            var a = new TileCoordinate(1, 2, 3);
            var b = new TileCoordinate(1, 2, 3);

            Assert.AreEqual(a, b);
            Assert.IsTrue(a == b);
            Assert.IsFalse(a != b);
        }

        [Test]
        public void HashCode_Matches()
        {
            var a = new TileCoordinate(4, 5, 6);
            var b = new TileCoordinate(4, 5, 6);

            Assert.AreEqual(a.GetHashCode(), b.GetHashCode());
        }

        [Test]
        public void Addition_Works()
        {
            var a = new TileCoordinate(1, 2);
            var b = new TileCoordinate(3, 4);

            var result = a + b;

            Assert.AreEqual(new TileCoordinate(4, 6), result);
        }

        [Test]
        public void Subtraction_Works()
        {
            var a = new TileCoordinate(10, 7);
            var b = new TileCoordinate(3, 2);

            var result = a - b;

            Assert.AreEqual(new TileCoordinate(7, 5), result);
        }

        [Test]
        public void Multiply_Works()
        {
            var coord = new TileCoordinate(3, 4, 2);

            var result = coord * 2;

            Assert.AreEqual(new TileCoordinate(6, 8, 4), result);
        }

        [Test]
        public void Distance_Works()
        {
            var a = new TileCoordinate(0, 0);
            var b = new TileCoordinate(3, 4);

            Assert.AreEqual(5f, a.Distance(b), 0.0001f);
        }

        [Test]
        public void ManhattanDistance_Works()
        {
            var a = new TileCoordinate(0, 0);
            var b = new TileCoordinate(3, 4);

            Assert.AreEqual(7, a.ManhattanDistance(b));
        }

        [Test]
        public void CompareTo_Works()
        {
            var a = new TileCoordinate(0, 0);
            var b = new TileCoordinate(0, 1);

            Assert.Less(a.CompareTo(b), 0);
            Assert.Greater(b.CompareTo(a), 0);
            Assert.AreEqual(0, a.CompareTo(new TileCoordinate(0, 0)));
        }

        [Test]
        public void ToString_ReturnsReadableValue()
        {
            var coord = new TileCoordinate(3, 8, 1);

            Assert.AreEqual("(3, 8, 1)", coord.ToString());
        }

        [Test]
        public void WithLayer_ReturnsNewCoordinate()
        {
            var coord = new TileCoordinate(2, 4);

            var changed = coord.WithLayer(7);

            Assert.AreEqual(new TileCoordinate(2, 4, 7), changed);
            Assert.AreEqual(new TileCoordinate(2, 4), coord);
        }

        [Test]
        public void Offset_ReturnsExpectedCoordinate()
        {
            var coord = new TileCoordinate(5, 5);

            var offset = coord.Offset(-2, 3);

            Assert.AreEqual(new TileCoordinate(3, 8), offset);
        }

        [Test]
        public void OffsetCoordinate_ReturnsExpectedCoordinate()
        {
            var coord = new TileCoordinate(5, 5);

            var offset = coord.Offset(new TileCoordinate(2, -1));

            Assert.AreEqual(new TileCoordinate(7, 4), offset);
        }

        [Test]
        public void IsAdjacent_ReturnsTrueForNeighbors()
        {
            var a = new TileCoordinate(5, 5);

            Assert.IsTrue(a.IsAdjacent(new TileCoordinate(5, 6)));
            Assert.IsTrue(a.IsAdjacent(new TileCoordinate(4, 5)));
            Assert.IsFalse(a.IsAdjacent(new TileCoordinate(7, 5)));
        }

        [Test]
        public void IsDiagonalTo_ReturnsCorrectValue()
        {
            var a = new TileCoordinate(5, 5);

            Assert.IsTrue(a.IsDiagonalTo(new TileCoordinate(6, 6)));
            Assert.IsTrue(a.IsDiagonalTo(new TileCoordinate(4, 4)));
            Assert.IsFalse(a.IsDiagonalTo(new TileCoordinate(5, 6)));
        }
        
        [Test]
        public void NegativeCoordinates_Work()
        {
            TileCoordinate coordinate =
                new TileCoordinate(-5, -3);

            Assert.AreEqual(
                -5,
                coordinate.X);

            Assert.AreEqual(
                -3,
                coordinate.Y);
        }


        [Test]
        public void Equality_WorksForNegativeCoordinates()
        {
            TileCoordinate a =
                new TileCoordinate(-5, -3);

            TileCoordinate b =
                new TileCoordinate(-5, -3);

            Assert.AreEqual(a, b);
        }


        [Test]
        public void HashCode_MatchesForNegativeCoordinates()
        {
            TileCoordinate a =
                new TileCoordinate(-5, -3);

            TileCoordinate b =
                new TileCoordinate(-5, -3);

            Assert.AreEqual(
                a.GetHashCode(),
                b.GetHashCode());
        }


        [Test]
        public void ManhattanDistance_WorksWithNegativeCoordinates()
        {
            TileCoordinate a =
                new TileCoordinate(-2, -3);

            TileCoordinate b =
                new TileCoordinate(4, 5);

            Assert.AreEqual(
                14,
                a.ManhattanDistance(b));
        }


        [Test]
        public void DistanceSquared_WorksWithNegativeCoordinates()
        {
            TileCoordinate a =
                new TileCoordinate(-2, -3);

            TileCoordinate b =
                new TileCoordinate(4, 5);

            Assert.AreEqual(
                100,
                a.SqrDistance(b));
        }
    }
}