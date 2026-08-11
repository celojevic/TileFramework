using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Core.Tests.Grid
{
    public sealed class ElevationMapTests
    {
        [Test]
        public void NewMap_ReturnsZeroHeight()
        {
            ElevationMap map =
                new ElevationMap();

            int height =
                map.GetHeight(
                    new TileCoordinate(2, 3));

            Assert.AreEqual(
                0,
                height);
        }


        [Test]
        public void SetHeight_ReturnsAssignedHeight()
        {
            ElevationMap map =
                new ElevationMap();

            TileCoordinate coordinate =
                new TileCoordinate(2, 3);

            map.SetHeight(
                coordinate,
                5);

            Assert.AreEqual(
                5,
                map.GetHeight(
                    coordinate));
        }


        [Test]
        public void SetHeight_CanReplaceExistingHeight()
        {
            ElevationMap map =
                new ElevationMap();

            TileCoordinate coordinate =
                new TileCoordinate(2, 3);

            map.SetHeight(
                coordinate,
                5);

            map.SetHeight(
                coordinate,
                2);

            Assert.AreEqual(
                2,
                map.GetHeight(
                    coordinate));
        }


        [Test]
        public void DifferentCoordinates_HaveIndependentHeights()
        {
            ElevationMap map =
                new ElevationMap();

            map.SetHeight(
                new TileCoordinate(1, 1),
                2);

            map.SetHeight(
                new TileCoordinate(2, 1),
                7);

            Assert.AreEqual(
                2,
                map.GetHeight(
                    new TileCoordinate(1, 1)));

            Assert.AreEqual(
                7,
                map.GetHeight(
                    new TileCoordinate(2, 1)));
        }


        [Test]
        public void Clear_ResetsHeights()
        {
            ElevationMap map =
                new ElevationMap();

            TileCoordinate coordinate =
                new TileCoordinate(1, 1);

            map.SetHeight(
                coordinate,
                4);

            map.Clear();

            Assert.AreEqual(
                0,
                map.GetHeight(
                    coordinate));
        }
    }
}