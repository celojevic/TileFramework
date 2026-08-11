using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Movement;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Unity.Tests
{
    public class TileWorldMovementPlayModeTests
    {
        private GameObject _worldObject;
        private GameObject _agentObject;


        private TileWorld _world;
        private TileAgent _agent;


        [UnitySetUp]
        public IEnumerator Setup()
        {
            _worldObject =
                new GameObject(
                    "TestWorld");


            _world =
                _worldObject.AddComponent<TileWorld>();


            SquareGrid grid =
                new SquareGrid(
                    new GridBounds(10, 10));


            IPathfinder<GridNode> pathfinder =
                new AStarPathfinder<GridNode>();


            IOccupancyMap occupancy =
                new OccupancyMap();


            IPathService pathService =
                new AStarPathService<GridNode>(
                    grid,
                    pathfinder,
                    HeuristicType.Manhattan,
                    new DefaultMovementRule<GridNode>(),
                    occupancy);


            _world.Initialize(
                grid,
                pathService,
                null,
                occupancy,
                new TraversalMap());


            _agentObject =
                new GameObject(
                    "TestAgent");


            _agent =
                _agentObject.AddComponent<TileAgent>();


            TileMovementController controller =
                new TileMovementController(
                    new TileInterpolationDriver(5f));


            _agent.Initialize(
                new DefaultMovementSimulation(controller),
                _world.PathService);


            yield return null;
        }


        [UnityTearDown]
        public IEnumerator Cleanup()
        {
            Object.Destroy(
                _worldObject);

            Object.Destroy(
                _agentObject);


            yield return null;
        }


        [UnityTest]
        public IEnumerator MoveTo_FindsPathAndCompletes()
        {
            MovementResult result =
                _agent.MoveTo(
                    new TileCoordinate(3,0));


            Assert.IsTrue(
                result.Success);


            float timeout = 2f;


            while (
                _agent.State == MovementState.Moving &&
                timeout > 0f)
            {
                _agent.Tick(
                    Time.deltaTime);


                timeout -= Time.deltaTime;


                yield return null;
            }


            Assert.AreEqual(
                MovementState.Completed,
                _agent.State);
        }


        [UnityTest]
        public IEnumerator MoveTo_ReachesDestination()
        {
            _agent.MoveTo(
                new TileCoordinate(4,0));


            float timeout = 2f;


            while (
                _agent.State == MovementState.Moving &&
                timeout > 0f)
            {
                _agent.Tick(
                    0.1f);


                timeout -= 0.1f;


                yield return null;
            }


            MovementSnapshot snapshot =
                _agent.GetSnapshot();


            Assert.AreEqual(
                new TileCoordinate(4,0),
                snapshot.CurrentTile);
        }
    }
}