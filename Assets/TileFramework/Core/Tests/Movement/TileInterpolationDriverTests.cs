using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;

namespace TileFramework.Tests.Movement
{
    public class TileInterpolationDriverTests
    {
        [Test]
        public void Begin_StartsAtTileWithCompleteProgress()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(4f);


            TileCoordinate start =
                new TileCoordinate(2, 3);


            driver.Initialize(start);


            Assert.AreEqual(
                start,
                driver.CurrentTile);


            Assert.AreEqual(
                start,
                driver.FromTile);


            Assert.AreEqual(
                start,
                driver.ToTile);


            Assert.AreEqual(
                1f,
                driver.Progress);


            Assert.IsFalse(
                driver.IsMoving);


            Assert.IsTrue(
                driver.HasArrived);
        }


        [Test]
        public void MoveTo_StartsInterpolation()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(4f);


            driver.Initialize(
                new TileCoordinate(0, 0));


            TileCoordinate destination =
                new TileCoordinate(1, 0);


            driver.MoveTo(destination);


            Assert.AreEqual(
                new TileCoordinate(0, 0),
                driver.FromTile);


            Assert.AreEqual(
                destination,
                driver.ToTile);


            Assert.AreEqual(
                0f,
                driver.Progress);


            Assert.IsTrue(
                driver.IsMoving);


            Assert.IsFalse(
                driver.HasArrived);
        }


        [Test]
        public void Tick_AdvancesProgress()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);


            driver.Initialize(
                new TileCoordinate(0, 0));


            driver.MoveTo(
                new TileCoordinate(1, 0));


            driver.Tick(0.25f);


            Assert.AreEqual(
                0.5f,
                driver.Progress,
                0.001f);


            Assert.IsTrue(
                driver.IsMoving);
        }


        [Test]
        public void Tick_CompletesMovement()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);


            driver.Initialize(
                new TileCoordinate(0, 0));


            TileCoordinate destination =
                new TileCoordinate(1, 0);


            driver.MoveTo(destination);


            driver.Tick(1f);


            Assert.AreEqual(
                1f,
                driver.Progress);


            Assert.AreEqual(
                destination,
                driver.CurrentTile);


            Assert.IsFalse(
                driver.IsMoving);


            Assert.IsTrue(
                driver.HasArrived);
        }


        [Test]
        public void Stop_CompletesCurrentMovement()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);


            driver.Initialize(
                new TileCoordinate(0, 0));


            TileCoordinate destination =
                new TileCoordinate(1, 0);


            driver.MoveTo(destination);


            driver.Tick(0.25f);


            driver.Stop();


            Assert.AreEqual(
                1f,
                driver.Progress);


            Assert.AreEqual(
                destination,
                driver.CurrentTile);


            Assert.IsTrue(
                driver.HasArrived);
        }


        [Test]
        public void MoveTo_CarriesOvershootIntoNextStep()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            driver.MoveTo(
                new TileCoordinate(1, 0));

            driver.Tick(0.75f);

            driver.MoveTo(
                new TileCoordinate(2, 0));

            Assert.AreEqual(
                0.5f,
                driver.Progress,
                0.001f);

            Assert.AreEqual(
                new TileCoordinate(1, 0),
                driver.FromTile);
        }


        [Test]
        public void Tick_WhileIdle_DiscardsOvershoot()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            driver.MoveTo(
                new TileCoordinate(1, 0));

            driver.Tick(0.75f);
            driver.Tick(0.1f);

            driver.MoveTo(
                new TileCoordinate(2, 0));

            Assert.AreEqual(
                0f,
                driver.Progress);
        }


        [Test]
        public void MoveTo_OvershootOfWholeStep_ArrivesImmediately()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            driver.MoveTo(
                new TileCoordinate(1, 0));

            driver.Tick(1.25f);

            driver.MoveTo(
                new TileCoordinate(2, 0));

            Assert.IsTrue(
                driver.HasArrived);

            Assert.AreEqual(
                new TileCoordinate(2, 0),
                driver.CurrentTile);
        }
    }
}