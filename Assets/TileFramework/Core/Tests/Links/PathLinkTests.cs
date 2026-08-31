using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class PathLinkTests
    {
        [Test]
        public void Constructor_SetsValues()
        {
            TileCoordinate from =
                new TileCoordinate(1, 2);

            TileCoordinate to =
                new TileCoordinate(5, 6);

            PathLink link =
                new PathLink(
                    from,
                    to,
                    3f,
                    false);

            Assert.AreEqual(
                from,
                link.From);

            Assert.AreEqual(
                to,
                link.To);

            Assert.AreEqual(
                3f,
                link.Cost);

            Assert.IsFalse(
                link.IsBidirectional);
        }


        [Test]
        public void SameCoordinate_Throws()
        {
            Assert.Throws<System.ArgumentException>(
                () =>
                    new PathLink(
                        new TileCoordinate(2, 2),
                        new TileCoordinate(2, 2)));
        }


        [Test]
        public void NegativeCost_Throws()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () =>
                    new PathLink(
                        new TileCoordinate(0, 0),
                        new TileCoordinate(1, 1),
                        -1f));
        }
        
        [Test]
        public void Constructor_DefaultsToTraversable()
        {
            PathLink link =
                new PathLink(
                    new TileCoordinate(1, 1),
                    new TileCoordinate(5, 5));

            Assert.IsTrue(
                link.CanTraverse);
        }


        [Test]
        public void Constructor_CanDisableTraversal()
        {
            PathLink link =
                new PathLink(
                    new TileCoordinate(1, 1),
                    new TileCoordinate(5, 5),
                    1f,
                    true,
                    false);

            Assert.IsFalse(
                link.CanTraverse);
        }
        
        
    }
}