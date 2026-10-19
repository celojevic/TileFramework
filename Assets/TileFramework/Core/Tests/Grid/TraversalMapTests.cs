using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests.Grid
{
    public sealed class TraversalMapTests
    {
        [Test]
        public void NewMap_AllowsTraversal()
        {
            TraversalMap map =
                new TraversalMap();

            Assert.IsTrue(
                map.CanTraverse(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0)));
        }


        [Test]
        public void Block_PreventsTraversal()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate from =
                new TileCoordinate(0, 0);

            TileCoordinate to =
                new TileCoordinate(1, 0);

            map.Block(
                from,
                to);

            Assert.IsFalse(
                map.CanTraverse(
                    from,
                    to));
        }


        [Test]
        public void Block_IsBidirectional()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate from =
                new TileCoordinate(0, 0);

            TileCoordinate to =
                new TileCoordinate(1, 0);

            map.Block(
                from,
                to);

            Assert.IsFalse(
                map.CanTraverse(
                    to,
                    from));
        }


        [Test]
        public void Unblock_RestoresTraversal()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate from =
                new TileCoordinate(0, 0);

            TileCoordinate to =
                new TileCoordinate(1, 0);

            map.Block(
                from,
                to);

            map.Unblock(
                from,
                to);

            Assert.IsTrue(
                map.CanTraverse(
                    from,
                    to));
        }


        [Test]
        public void Unblock_IsBidirectional()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate from =
                new TileCoordinate(0, 0);

            TileCoordinate to =
                new TileCoordinate(1, 0);

            map.Block(
                from,
                to);

            map.Unblock(
                to,
                from);

            Assert.IsTrue(
                map.CanTraverse(
                    from,
                    to));

            Assert.IsTrue(
                map.CanTraverse(
                    to,
                    from));
        }


        [Test]
        public void Block_DoesNotAffectOtherEdges()
        {
            TraversalMap map =
                new TraversalMap();

            map.Block(
                new TileCoordinate(0, 0),
                new TileCoordinate(1, 0));

            Assert.IsTrue(
                map.CanTraverse(
                    new TileCoordinate(0, 0),
                    new TileCoordinate(0, 1)));

            Assert.IsTrue(
                map.CanTraverse(
                    new TileCoordinate(1, 0),
                    new TileCoordinate(1, 1)));
        }


        [Test]
        public void DiagonalEdge_CanBeBlocked()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate from =
                new TileCoordinate(0, 0);

            TileCoordinate to =
                new TileCoordinate(1, 1);

            map.Block(
                from,
                to);

            Assert.IsFalse(
                map.CanTraverse(
                    from,
                    to));
        }


        [Test]
        public void SameTile_IsAlwaysTraversable()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate tile =
                new TileCoordinate(2, 2);

            Assert.IsTrue(
                map.CanTraverse(
                    tile,
                    tile));
        }


        [Test]
        public void Block_NonAdjacentTiles_Throws()
        {
            TraversalMap map =
                new TraversalMap();

            Assert.Throws<System.ArgumentException>(
                () =>
                    map.Block(
                        new TileCoordinate(0, 0),
                        new TileCoordinate(2, 0)));
        }


        [Test]
        public void Block_SameTile_Throws()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate tile =
                new TileCoordinate(1, 1);

            Assert.Throws<System.ArgumentException>(
                () =>
                    map.Block(
                        tile,
                        tile));
        }


        [Test]
        public void Block_Twice_RequiresTwoUnblocks()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate a =
                new TileCoordinate(0, 0);

            TileCoordinate b =
                new TileCoordinate(1, 0);

            map.Block(a, b);
            map.Block(b, a);

            map.Unblock(a, b);

            Assert.IsFalse(
                map.CanTraverse(a, b));

            map.Unblock(a, b);

            Assert.IsTrue(
                map.CanTraverse(a, b));
        }


        [Test]
        public void Unblock_UnblockedEdge_DoesNothing()
        {
            TraversalMap map =
                new TraversalMap();

            TileCoordinate a =
                new TileCoordinate(0, 0);

            TileCoordinate b =
                new TileCoordinate(1, 0);

            map.Unblock(a, b);
            map.Block(a, b);

            Assert.IsFalse(
                map.CanTraverse(a, b));
        }
    }
}