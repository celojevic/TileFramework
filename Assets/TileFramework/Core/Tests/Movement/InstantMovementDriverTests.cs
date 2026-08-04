using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;

namespace TileFramework.Tests.Movement
{
    public class InstantMovementDriverTests
    {
        [Test]
        public void Begin_SetsStartingTile()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            TileCoordinate start =
                new TileCoordinate(2, 3);

            driver.Initialize(start);

            Assert.AreEqual(
                start,
                driver.CurrentTile);
        }


        [Test]
        public void MoveTo_ChangesCurrentTile()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileCoordinate destination =
                new TileCoordinate(5, 4);

            driver.MoveTo(destination);

            Assert.AreEqual(
                destination,
                driver.CurrentTile);
        }


        [Test]
        public void Tick_DoesNothing()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileCoordinate before =
                driver.CurrentTile;

            driver.Tick(0.25f);

            Assert.AreEqual(
                before,
                driver.CurrentTile);
        }
    }
}