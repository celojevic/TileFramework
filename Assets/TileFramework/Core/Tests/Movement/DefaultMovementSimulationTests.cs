using System.Collections.Generic;
using NUnit.Framework;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Movement
{
    public class DefaultMovementSimulationTests
    {
        private sealed class TestListener :
            IMovementListener
        {
            public readonly List<MovementEvent> Events =
                new List<MovementEvent>();

            public readonly List<TileCoordinate> Tiles =
                new List<TileCoordinate>();

            public void OnMovementEvent(
                MovementEvent movementEvent,
                TileCoordinate tile)
            {
                Events.Add(movementEvent);
                Tiles.Add(tile);
            }
        }

        private TileMovementController CreateController()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();


            driver.Initialize(
                new TileCoordinate(0,0));


            return new TileMovementController(
                driver);
        }


        private Path CreatePath()
        {
            return new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(0,0),
                    new TileCoordinate(1,0)
                },
                true,
                1);
        }


        private DefaultMovementSimulation CreateSimulation(
            out TestListener listener)
        {
            TileMovementController controller =
                CreateController();

            listener =
                new TestListener();

            controller.AddListener(listener);

            return new DefaultMovementSimulation(
                controller);
        }

        [Test]
        public void Move_ForwardsToController()
        {
            DefaultMovementSimulation simulation =
                CreateSimulation(out _);


            MovementResult result =
                simulation.Move(
                    new MovementRequest
                    {
                        Path = CreatePath()
                    });


            Assert.IsTrue(result.Success);

            Assert.AreEqual(
                MovementState.Moving,
                simulation.State);


            simulation.Tick(0f);


            Assert.AreEqual(
                MovementState.Completed,
                simulation.State);
        }


        [Test]
        public void Tick_ForwardsToController()
        {
            TileMovementController controller =
                new TileMovementController(
                    new TileInterpolationDriver(2f));


            DefaultMovementSimulation simulation =
                new DefaultMovementSimulation(
                    controller);


            simulation.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            simulation.Tick(0.25f);


            Assert.AreEqual(
                MovementState.Moving,
                simulation.State);
        }


        [Test]
        public void Snapshot_ReturnsControllerSnapshot()
        {
            DefaultMovementSimulation simulation =
                CreateSimulation(out _);


            simulation.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            MovementSnapshot snapshot =
                simulation.GetSnapshot();


            Assert.AreEqual(
                new TileCoordinate(1,0),
                snapshot.CurrentTile);
        }

        [Test]
        public void Listener_ReceivesEvents()
        {
            DefaultMovementSimulation simulation =
                CreateSimulation(out TestListener listener);


            simulation.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            Assert.Contains(
                MovementEvent.Started,
                listener.Events);


            simulation.Tick(0f);


            Assert.Contains(
                MovementEvent.Completed,
                listener.Events);
        }
    }
}