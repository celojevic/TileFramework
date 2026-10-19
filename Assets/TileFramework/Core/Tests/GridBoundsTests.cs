using System.Linq;
using NUnit.Framework;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests
{
    public class GridBoundsTests
    {
        [Test]
        public void Constructor_SetsValues()
        {
            var bounds = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(10, 20));

            Assert.AreEqual(10, bounds.Width);
            Assert.AreEqual(20, bounds.Height);
        }

        [Test]
        public void Contains_MinInclusive()
        {
            var bounds = new GridBounds(10, 10);

            var contains = bounds.Contains(new TileCoordinate(0, 0));
            
            Assert.IsTrue(contains);
        }

        [Test]
        public void Contains_MaxExclusive()
        {
            var bounds = new GridBounds(10, 10);

            Assert.IsFalse(bounds.Contains(new TileCoordinate(10, 0)));
            Assert.IsFalse(bounds.Contains(new TileCoordinate(0, 10)));
        }

        [Test]
        public void Clamp_Works()
        {
            var bounds = new GridBounds(10, 10);

            var result = bounds.Clamp(new TileCoordinate(50, -10));

            Assert.AreEqual(new TileCoordinate(9, 0), result);
        }

        [Test]
        public void Expand_Works()
        {
            var bounds = new GridBounds(10, 10);

            var expanded = bounds.Expand(2);

            Assert.AreEqual(new TileCoordinate(-2, -2), expanded.Min);
            Assert.AreEqual(new TileCoordinate(12, 12, 1), expanded.Max);
        }

        [Test]
        public void Expand_PreservesDepth()
        {
            var bounds = new GridBounds(10, 10, 3);

            var expanded = bounds.Expand(1);

            Assert.AreEqual(bounds.Depth, expanded.Depth);
            Assert.AreEqual(bounds.Min.Z, expanded.Min.Z);
        }

        [Test]
        public void Intersects_OverlappingFlatBounds_ReturnsTrue()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(10, 10));

            var b = new GridBounds(
                new TileCoordinate(5, 5),
                new TileCoordinate(15, 15));

            Assert.IsTrue(a.Intersects(b));
            Assert.IsTrue(b.Intersects(a));
        }

        [Test]
        public void Intersects_FlatAndSingleLayerBounds_ReturnsTrue()
        {
            var flat = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(10, 10));

            var layered = new GridBounds(10, 10);

            Assert.IsTrue(flat.Intersects(layered));
            Assert.IsTrue(layered.Intersects(flat));
        }

        [Test]
        public void Intersects_DisjointBounds_ReturnsFalse()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(5, 5));

            var b = new GridBounds(
                new TileCoordinate(5, 0),
                new TileCoordinate(10, 5));

            Assert.IsFalse(a.Intersects(b));
        }

        [Test]
        public void Intersects_DifferentLayers_ReturnsFalse()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0, 0),
                new TileCoordinate(5, 5, 1));

            var b = new GridBounds(
                new TileCoordinate(0, 0, 1),
                new TileCoordinate(5, 5, 2));

            Assert.IsFalse(a.Intersects(b));
        }

        [Test]
        public void Shrink_Works()
        {
            var bounds = new GridBounds(10, 10);

            var shrunk = bounds.Shrink(2);

            Assert.AreEqual(new TileCoordinate(2, 2), shrunk.Min);
            Assert.AreEqual(new TileCoordinate(8, 8, 1), shrunk.Max);
        }

        [Test]
        public void Intersection_Works()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(10, 10)
            );

            var b = new GridBounds(
                new TileCoordinate(5, 5),
                new TileCoordinate(15, 15)
            );

            var result = a.Intersection(b);

            Assert.AreEqual(new TileCoordinate(5, 5), result.Min);
            Assert.AreEqual(new TileCoordinate(10, 10), result.Max);
        }

        [Test]
        public void Union_Works()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(10, 10));

            var b = new GridBounds(
                new TileCoordinate(5, 5),
                new TileCoordinate(15, 20));

            var result = a.Union(b);

            Assert.AreEqual(new TileCoordinate(0, 0), result.Min);
            Assert.AreEqual(new TileCoordinate(15, 20), result.Max);
        }

        [Test]
        public void Enumerate_ReturnsExpectedTileCount()
        {
            var bounds = new GridBounds(4, 5);

            Assert.AreEqual(20, bounds.Enumerate().Count());
        }


        [Test]
        public void Intersection_DisjointBounds_ReturnsEmpty()
        {
            var a = new GridBounds(
                new TileCoordinate(0, 0),
                new TileCoordinate(5, 5));

            var b = new GridBounds(
                new TileCoordinate(10, 10),
                new TileCoordinate(15, 15));

            var result = a.Intersection(b);

            Assert.AreEqual(0, result.Size);
            Assert.AreEqual(0, result.Enumerate().Count());
        }
    }
}