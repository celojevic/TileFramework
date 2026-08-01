using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;
using TileFramework.Unity;

namespace TileFramework.Unity.Tests
{
    public class TileAgentPlayModeTests
    {
        private GameObject _object;
        private TileAgent _agent;


        [UnitySetUp]
        public IEnumerator Setup()
        {
            _object =
                new GameObject(
                    "TestTileAgent");


            _agent =
                _object.AddComponent<TileAgent>();


            TileMovementController controller =
                new TileMovementController(
                    new TileInterpolationDriver(2f));


            IMovementSimulation simulation =
                new DefaultMovementSimulation(
                    controller);


            _agent.Initialize(
                simulation);


            yield return null;
        }


        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Object.Destroy(
                _object);


            yield return null;
        }


        private Path CreatePath()
        {
            return new Path(
                new System.Collections.Generic.List<TileCoordinate>
                {
                    new TileCoordinate(0,0),
                    new TileCoordinate(1,0)
                },
                true,
                1);
        }


        [UnityTest]
        public IEnumerator Move_ChangesState()
        {
            _agent.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            Assert.AreEqual(
                MovementState.Moving,
                _agent.State);


            yield return null;
        }


        [UnityTest]
        public IEnumerator Tick_CompletesMovement()
        {
            _agent.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            float timer = 0f;


            while (_agent.IsMoving &&
                   timer < 2f)
            {
                _agent.Tick(0.1f);

                timer += 0.1f;

                yield return null;
            }


            Assert.AreEqual(
                MovementState.Completed,
                _agent.State);
        }


        [UnityTest]
        public IEnumerator Snapshot_ReturnsCurrentMovement()
        {
            _agent.Move(
                new MovementRequest
                {
                    Path = CreatePath()
                });


            MovementSnapshot snapshot =
                _agent.GetSnapshot();


            Assert.AreEqual(
                new TileCoordinate(0,0),
                snapshot.FromTile);


            Assert.AreEqual(
                new TileCoordinate(1,0),
                snapshot.ToTile);


            yield return null;
        }
    }
}