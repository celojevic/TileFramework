using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Pathfinding
{
    public sealed class HeuristicResolverTests
    {
        
        [Test]
        public void Octile_IsZeroAtSameTile()
        {
            float value =
                HeuristicResolver.Calculate(
                    HeuristicType.Octile,
                    new TileCoordinate(3, 2),
                    new TileCoordinate(3, 2));

            Assert.AreEqual(
                0f,
                value);
        }


        [Test]
        public void Octile_IsOneForOrthogonalNeighbor()
        {
            float value =
                HeuristicResolver.Calculate(
                    HeuristicType.Octile,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));

            Assert.AreEqual(
                1f,
                value,
                0.0001f);
        }


        [Test]
        public void Octile_IsSqrt2ForDiagonalNeighbor()
        {
            float value =
                HeuristicResolver.Calculate(
                    HeuristicType.Octile,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 1));

            Assert.AreEqual(
                1.41421356f,
                value,
                0.0001f);
        }


        [Test]
        public void Octile_ComputesCorrectDistance()
        {
            float value =
                HeuristicResolver.Calculate(
                    HeuristicType.Octile,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(3, 5));

            Assert.AreEqual(
                6.24264069f,
                value,
                0.0001f);
        }
    }
}