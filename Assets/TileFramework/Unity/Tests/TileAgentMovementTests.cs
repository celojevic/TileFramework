using System.Collections.Generic;
using NUnit.Framework;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity;

namespace TileFramework.Tests.Movement
{
    public class TileAgentMovementTests
    {
        
        private sealed class FakePathService :
            IPathService
        {
            public Path PathToReturn;

            public TileCoordinate ReceivedStart;

            public TileCoordinate ReceivedDestination;
            
            public GridFootprint ReceivedFootprint;

            public Path FindPath(
                TileCoordinate start,
                TileCoordinate destination)
            {
                ReceivedStart = start;
                ReceivedDestination = destination;

                return PathToReturn;
            }

            public Path FindPath(
                TileCoordinate start,
                TileCoordinate destination,
                GridFootprint footprint)
            {
                ReceivedStart = start;
                ReceivedDestination = destination;
                ReceivedFootprint = footprint;

                return PathToReturn;
            }
        }


        private TileAgent CreateAgent(
            IPathService pathService)
        {
            TileMovementController controller =
                new TileMovementController(
                    new InstantMovementDriver());


            IMovementSimulation simulation =
                new DefaultMovementSimulation(
                    controller);


            TileAgent agent =
                new TileAgent();


            agent.Initialize(
                simulation,
                pathService);


            return agent;
        }


        private Path CreateValidPath()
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


        [Test]
        public void MoveTo_UsesPathService()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn =
                        CreateValidPath()
                };


            TileAgent agent =
                CreateAgent(pathService);


            MovementResult result =
                agent.MoveTo(
                    new TileCoordinate(1,0));


            Assert.IsTrue(
                result.Success);


            Assert.AreEqual(
                new TileCoordinate(0,0),
                pathService.ReceivedStart);


            Assert.AreEqual(
                new TileCoordinate(1,0),
                pathService.ReceivedDestination);
        }


        [Test]
        public void MoveTo_FailsWhenPathMissing()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn = null
                };


            TileAgent agent =
                CreateAgent(pathService);


            MovementResult result =
                agent.MoveTo(
                    new TileCoordinate(5,5));


            Assert.IsFalse(
                result.Success);


            Assert.AreEqual(
                MovementState.Failed,
                result.State);
        }


        [Test]
        public void MoveTo_FailsWhenPathInvalid()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn =
                        new Path(
                            new List<TileCoordinate>(),
                            false,
                            0)
                };


            TileAgent agent =
                CreateAgent(pathService);


            MovementResult result =
                agent.MoveTo(
                    new TileCoordinate(3,3));


            Assert.IsFalse(
                result.Success);


            Assert.AreEqual(
                MovementState.Failed,
                result.State);
        }

        [Test]
        public void MoveTo_StartsMovement()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn =
                        CreateValidPath()
                };


            TileAgent agent =
                CreateAgent(pathService);


            agent.MoveTo(
                new TileCoordinate(1,0));


            Assert.AreEqual(
                MovementState.Moving,
                agent.State);


            agent.Tick(0f);


            Assert.AreEqual(
                MovementState.Completed,
                agent.State);
        }
        
        [Test]
        public void MoveTo_DefaultsToOneByOneFootprint()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn = CreateValidPath()
                };

            TileAgent agent =
                CreateAgent(pathService);

            agent.MoveTo(
                new TileCoordinate(1, 0));

            Assert.AreEqual(
                GridFootprint.OneByOne,
                pathService.ReceivedFootprint);
        }


        [Test]
        public void MoveTo_TwoByTwo_PassesFootprintToPathService()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn = CreateValidPath()
                };

            TileAgent agent =
                CreateAgent(pathService);

            agent.MoveTo(
                new TileCoordinate(1, 0),
                GridFootprint.TwoByTwo);

            Assert.AreEqual(
                GridFootprint.TwoByTwo,
                pathService.ReceivedFootprint);
        }
        
        [Test]
        public void Footprint_DefaultsToOneByOne()
        {
            TileAgent agent =
                new TileAgent();

            Assert.AreEqual(
                GridFootprint.OneByOne,
                agent.Footprint);
        }
        
        [Test]
        public void MoveTo_ExplicitFootprint_OverridesAgentFootprint()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn = CreateValidPath()
                };

            TileAgent agent =
                CreateAgent(pathService);

            agent.MoveTo(
                new TileCoordinate(1, 0),
                GridFootprint.TwoByTwo);

            Assert.AreEqual(
                GridFootprint.TwoByTwo,
                pathService.ReceivedFootprint);
        }

        [Test]
        public void MoveTo_WhileBetweenTiles_PlansFromTileBeingEntered()
        {
            FakePathService pathService =
                new FakePathService
                {
                    PathToReturn =
                        new Path(
                            new List<TileCoordinate>
                            {
                                new TileCoordinate(0, 0),
                                new TileCoordinate(1, 0),
                                new TileCoordinate(2, 0)
                            },
                            true,
                            2)
                };

            TileInterpolationDriver driver =
                new TileInterpolationDriver(1f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileAgent agent =
                new TileAgent();

            agent.Initialize(
                new DefaultMovementSimulation(
                    new TileMovementController(driver)),
                pathService);

            agent.MoveTo(
                new TileCoordinate(2, 0));

            agent.Tick(0.5f);

            pathService.PathToReturn =
                new Path(
                    new List<TileCoordinate>
                    {
                        new TileCoordinate(1, 0),
                        new TileCoordinate(1, 1)
                    },
                    true,
                    1);

            MovementResult result =
                agent.MoveTo(
                    new TileCoordinate(1, 1));

            Assert.IsTrue(
                result.Success);

            Assert.AreEqual(
                new TileCoordinate(1, 0),
                pathService.ReceivedStart);

            Assert.AreEqual(
                0.5f,
                agent.Progress,
                0.001f);
        }

        [Test]
        public void MoveTo_WithoutPathService_ThrowsDescriptiveError()
        {
            TileAgent agent =
                new TileAgent();

            agent.Initialize(
                new DefaultMovementSimulation(
                    new TileMovementController(
                        new InstantMovementDriver())));

            Assert.Throws<System.InvalidOperationException>(
                () => agent.MoveTo(
                    new TileCoordinate(1, 0)));
        }
    }
}