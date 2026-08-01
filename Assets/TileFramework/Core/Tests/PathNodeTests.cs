using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public class PathNodeTests
    {
        [Test]
        public void Constructor_SetsCoordinate()
        {
            var node =
                new PathNode(
                    new TileCoordinate(5, 3));

            Assert.AreEqual(
                new TileCoordinate(5,3),
                node.Coordinate);
        }


        [Test]
        public void NewNode_DefaultsAreCorrect()
        {
            var node =
                new PathNode(TileCoordinate.Zero);

            Assert.IsNull(node.Parent);
            Assert.AreEqual(float.PositiveInfinity, node.G);
            Assert.AreEqual(0, node.H);
            Assert.AreEqual(-1, node.QueueIndex);
            Assert.IsFalse(node.Closed);
        }


        [Test]
        public void F_IsCalculated()
        {
            var node =
                new PathNode(TileCoordinate.Zero);

            node.G = 5;
            node.H = 10;

            Assert.AreEqual(15, node.F);
        }
    }
}