using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;

namespace TileFramework.Tests.Movement
{
    public class MovementSnapshotTests
    {
        [Test]
        public void Snapshot_ContainsDriverState()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);


            TileMovementController controller =
                new TileMovementController(driver);


            TileCoordinate start =
                new TileCoordinate(0,0);

            TileCoordinate target =
                new TileCoordinate(1,0);


            driver.Initialize(start);

            driver.MoveTo(target);


            driver.Tick(0.25f);


            MovementSnapshot snapshot =
                controller.GetSnapshot();


            Assert.AreEqual(
                start,
                snapshot.FromTile);


            Assert.AreEqual(
                target,
                snapshot.ToTile);


            Assert.AreEqual(
                0.5f,
                snapshot.Progress,
                0.001f);
        }
    }
}