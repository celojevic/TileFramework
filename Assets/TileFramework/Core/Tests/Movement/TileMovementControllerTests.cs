using NUnit.Framework;
using System.Collections.Generic;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Tests.Movement
{
    public class TileMovementControllerTests
    {
        private Path CreatePath()
        {
            return new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(0,0),
                    new TileCoordinate(1,0),
                    new TileCoordinate(2,0)
                },
                true,
                2);
        }

        [Test]
        public void Move_CompletesInstantPath()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));


            TileMovementController controller =
                new TileMovementController(driver);


            controller.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            Assert.AreEqual(
                MovementState.Moving,
                controller.State);


            controller.Tick(1f);

            Assert.AreEqual(
                MovementState.Completed,
                controller.State);


            Assert.AreEqual(
                new TileCoordinate(2, 0),
                driver.CurrentTile);
        }


        [Test]
        public void Cancel_SetsCancelledState()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            TileMovementController controller =
                new TileMovementController(driver);


            controller.Cancel();


            Assert.AreEqual(
                MovementState.Cancelled,
                controller.State);
        }
        
        [Test]
        public void InstantDriver_CompletesSegmentOnTick()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));


            TileMovementController controller =
                new TileMovementController(driver);


            controller.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            Assert.AreEqual(
                MovementState.Moving,
                controller.State);


            controller.Tick(0f);


            Assert.AreEqual(
                MovementState.Completed,
                controller.State);
        }
        
        [Test]
        public void Move_ExposesActivePath()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(
                    1f);

            driver.Initialize(
                new TileCoordinate(0, 0));


            TileMovementController controller =
                new TileMovementController(
                    driver);


            Path path =
                CreatePath();


            controller.Move(
                new MovementRequest
                {
                    Path = path
                });


            Assert.AreSame(
                path,
                controller.ActivePath);


            Assert.AreEqual(
                1,
                controller.ActivePathIndex);
        }
        
        [Test]
        public void Move_EndsAtFinalTile()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));


            TileMovementController controller =
                new TileMovementController(driver);


            Path path =
                new Path(
                    new List<TileCoordinate>
                    {
                        new TileCoordinate(0, 0),
                        new TileCoordinate(1, 0),
                        new TileCoordinate(2, 0),
                        new TileCoordinate(3, 0)
                    },
                    true,
                    3);


            MovementResult result =
                controller.Move(
                    new MovementRequest
                    {
                        Path = path
                    });


            Assert.IsTrue(result.Success);


            controller.Tick(0f);


            Assert.AreEqual(
                MovementState.Completed,
                controller.State);


            Assert.AreEqual(
                new TileCoordinate(3, 0),
                driver.CurrentTile);
        }
        
        [Test]
        public void Move_SendsCompletionEvent()
        {
            InstantMovementDriver driver =
                new InstantMovementDriver();

            driver.Initialize(
                new TileCoordinate(0, 0));


            TileMovementController controller =
                new TileMovementController(driver);


            TestMovementListener listener =
                new TestMovementListener();


            controller.AddListener(listener);


            controller.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            Assert.Contains(
                MovementEvent.Started,
                listener.Events);


            Assert.IsFalse(
                listener.Events.Contains(
                    MovementEvent.Completed));


            controller.Tick(0f);


            Assert.Contains(
                MovementEvent.Completed,
                listener.Events);
        }
        
        [Test]
        public void InterpolatedDriver_CompletesOverTicks()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);


            TileMovementController controller =
                new TileMovementController(driver);


            Path path = new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(0,0),
                    new TileCoordinate(1,0)
                },
                true,
                1);


            controller.Move(
                new MovementRequest
                {
                    Path = path
                });


            Assert.AreEqual(
                MovementState.Moving,
                controller.State);


            controller.Tick(0.25f);

            Assert.AreEqual(
                MovementState.Moving,
                controller.State);


            controller.Tick(0.1f);

            Assert.AreEqual(
                MovementState.Moving,
                controller.State);


            controller.Tick(0.15f);


            Assert.AreEqual(
                MovementState.Completed,
                controller.State);


            Assert.AreEqual(
                new TileCoordinate(1,0),
                driver.CurrentTile);
        }
        

        [Test]
        public void InterpolatedDriver_DoesNotLoseTimeBetweenTiles()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            TileMovementController controller =
                new TileMovementController(driver);

            Path path = new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    new TileCoordinate(2, 0)
                },
                true,
                2);

            controller.Move(
                new MovementRequest
                {
                    Path = path
                });

            controller.Tick(0.75f);

            Assert.AreEqual(
                0.5f,
                driver.Progress,
                0.001f);

            controller.Tick(0.25f);

            Assert.AreEqual(
                MovementState.Completed,
                controller.State);

            Assert.AreEqual(
                new TileCoordinate(2, 0),
                driver.CurrentTile);
        }


        [Test]
        public void InterpolatedDriver_LargeTick_CompletesWholePath()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            TileMovementController controller =
                new TileMovementController(driver);

            Path path = new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0),
                    new TileCoordinate(2, 0),
                    new TileCoordinate(3, 0)
                },
                true,
                3);

            controller.Move(
                new MovementRequest
                {
                    Path = path
                });

            controller.Tick(10f);

            Assert.AreEqual(
                MovementState.Completed,
                controller.State);

            Assert.AreEqual(
                new TileCoordinate(3, 0),
                driver.CurrentTile);
        }


        [Test]
        public void Move_FromRest_StartsWithoutLeftoverProgress()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(2f);

            TileMovementController controller =
                new TileMovementController(driver);

            controller.Move(
                new MovementRequest
                {
                    Path = new Path(
                        new List<TileCoordinate>
                        {
                            new TileCoordinate(0, 0),
                            new TileCoordinate(1, 0)
                        },
                        true,
                        1)
                });

            // Overshoots the single step by half a tile.
            controller.Tick(0.75f);

            Assert.AreEqual(
                MovementState.Completed,
                controller.State);

            controller.Move(
                new MovementRequest
                {
                    Path = new Path(
                        new List<TileCoordinate>
                        {
                            new TileCoordinate(1, 0),
                            new TileCoordinate(2, 0)
                        },
                        true,
                        1)
                });

            Assert.AreEqual(
                0f,
                driver.Progress);
        }

        [Test]
        public void Move_PathNotAtCurrentTile_ThrowsAndKeepsActivePath()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(1f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileMovementController controller =
                new TileMovementController(driver);

            Path original =
                CreatePath();

            controller.Move(
                new MovementRequest
                {
                    Path = original
                });

            Path elsewhere = new Path(
                new List<TileCoordinate>
                {
                    new TileCoordinate(5, 5),
                    new TileCoordinate(6, 5)
                },
                true,
                1);

            Assert.Throws<System.InvalidOperationException>(
                () => controller.Move(
                    new MovementRequest
                    {
                        Path = elsewhere
                    }));

            Assert.AreSame(
                original,
                controller.ActivePath);

            Assert.AreEqual(
                1,
                controller.ActivePathIndex);
        }

        [Test]
        public void Move_MidStep_FinishesCurrentStepWithoutSnappingBack()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(1f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileMovementController controller =
                new TileMovementController(driver);

            controller.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });

            controller.Tick(0.5f);

            // Repath while halfway between (0,0) and (1,0).
            controller.Move(
                new MovementRequest
                {
                    Path = new Path(
                        new List<TileCoordinate>
                        {
                            new TileCoordinate(1, 0),
                            new TileCoordinate(1, 1)
                        },
                        true,
                        1)
                });

            Assert.AreEqual(
                0.5f,
                driver.Progress,
                0.001f);

            Assert.AreEqual(
                new TileCoordinate(0, 0),
                driver.FromTile);

            Assert.AreEqual(
                new TileCoordinate(1, 0),
                driver.ToTile);

            controller.Tick(0.5f);

            Assert.AreEqual(
                new TileCoordinate(1, 0),
                driver.FromTile);

            Assert.AreEqual(
                new TileCoordinate(1, 1),
                driver.ToTile);

            controller.Tick(1f);

            Assert.AreEqual(
                MovementState.Completed,
                controller.State);

            Assert.AreEqual(
                new TileCoordinate(1, 1),
                driver.CurrentTile);
        }


        [Test]
        public void Move_MidStep_PathFromTileBeingLeft_Throws()
        {
            TileInterpolationDriver driver =
                new TileInterpolationDriver(1f);

            driver.Initialize(
                new TileCoordinate(0, 0));

            TileMovementController controller =
                new TileMovementController(driver);

            controller.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });

            controller.Tick(0.5f);

            Assert.Throws<System.InvalidOperationException>(
                () => controller.Move(
                    new MovementRequest
                    {
                        Path = CreatePath()
                    }));
        }
    }
}