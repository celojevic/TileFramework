using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;

namespace TileFramework.Tests.Core.Grid
{
    public sealed class OccupancyMapTests
    {
        [Test]
        public void TryOccupy_FirstTime_ReturnsTrue()
        {
            OccupancyMap map =
                new OccupancyMap();

            bool result =
                map.TryOccupy(
                    new TileCoordinate(1, 2));

            Assert.IsTrue(result);
        }


        [Test]
        public void TryOccupy_SameTileTwice_ReturnsFalse()
        {
            OccupancyMap map =
                new OccupancyMap();

            TileCoordinate tile =
                new TileCoordinate(3, 4);

            map.TryOccupy(tile);

            Assert.IsFalse(
                map.TryOccupy(tile));
        }


        [Test]
        public void Vacate_RemovesOccupancy()
        {
            OccupancyMap map =
                new OccupancyMap();

            TileCoordinate tile =
                new TileCoordinate(5, 6);

            map.TryOccupy(tile);

            map.Vacate(tile);

            Assert.IsFalse(
                map.IsOccupied(tile));
        }


        [Test]
        public void Clear_RemovesAllOccupancy()
        {
            OccupancyMap map =
                new OccupancyMap();

            map.TryOccupy(
                new TileCoordinate(0, 0));

            map.TryOccupy(
                new TileCoordinate(1, 0));

            map.Clear();

            Assert.IsFalse(
                map.IsOccupied(
                    new TileCoordinate(0, 0)));

            Assert.IsFalse(
                map.IsOccupied(
                    new TileCoordinate(1, 0)));
        }
    }
}