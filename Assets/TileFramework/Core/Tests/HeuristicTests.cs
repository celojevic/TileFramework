using NUnit.Framework;

using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public class HeuristicTests
    {
        [Test]
        public void Manhattan_Horizontal()
        {
            Assert.AreEqual(
                5,
                Heuristic.Manhattan(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(5, 0)));
        }

        [Test]
        public void Manhattan_Vertical()
        {
            Assert.AreEqual(
                4,
                Heuristic.Manhattan(
                    new TileCoordinate(2, 1),
                    new TileCoordinate(2, 5)));
        }

        [Test]
        public void Manhattan_Diagonal()
        {
            Assert.AreEqual(
                7,
                Heuristic.Manhattan(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 4)));
        }

        [Test]
        public void Euclidean_345Triangle()
        {
            Assert.AreEqual(
                5f,
                Heuristic.Euclidean(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 4)),
                0.0001f);
        }

        [Test]
        public void Euclidean_Zero()
        {
            Assert.AreEqual(
                0,
                Heuristic.Euclidean(
                    TileCoordinate.Zero,
                    TileCoordinate.Zero));
        }

        [Test]
        public void Chebyshev_Works()
        {
            Assert.AreEqual(
                4,
                Heuristic.Chebyshev(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 4)));
        }

        [Test]
        public void Diagonal_EqualsChebyshev()
        {
            var a = new TileCoordinate(2, 3);
            var b = new TileCoordinate(9, 7);

            Assert.AreEqual(
                Heuristic.Chebyshev(a, b),
                Heuristic.Diagonal(a, b));
        }

        [Test]
        public void Octile_IsLessThanManhattan()
        {
            var a = new TileCoordinate(0, 0);
            var b = new TileCoordinate(5, 5);

            Assert.Less(
                Heuristic.Octile(a, b),
                Heuristic.Manhattan(a, b));
        }

        [Test]
        public void Octile_IsGreaterThanChebyshev()
        {
            var a = new TileCoordinate(0, 0);
            var b = new TileCoordinate(5, 5);

            Assert.Greater(
                Heuristic.Octile(a, b),
                Heuristic.Chebyshev(a, b));
        }

        [Test]
        public void AllHeuristics_ReturnZero_WhenEqual()
        {
            var a = new TileCoordinate(4, 9);

            Assert.AreEqual(0, Heuristic.Manhattan(a, a));
            Assert.AreEqual(0, Heuristic.Euclidean(a, a));
            Assert.AreEqual(0, Heuristic.Chebyshev(a, a));
            Assert.AreEqual(0, Heuristic.Diagonal(a, a));
            Assert.AreEqual(0, Heuristic.Octile(a, a));
        }
    }
}