using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class StepElevationMovementRuleTests
    {
        [Test]
        public void SameHeight_IsAllowed()
        {
            ElevationMap elevation =
                new ElevationMap();

            StepElevationMovementRule rule =
                new StepElevationMovementRule();


            bool result =
                rule.CanTraverse(
                    elevation,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));


            Assert.IsTrue(result);
        }


        [Test]
        public void OneLevelUp_IsAllowed()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                1);

            StepElevationMovementRule rule =
                new StepElevationMovementRule();


            bool result =
                rule.CanTraverse(
                    elevation,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));


            Assert.IsTrue(result);
        }


        [Test]
        public void OneLevelDown_IsAllowed()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(0, 0),
                1);

            StepElevationMovementRule rule =
                new StepElevationMovementRule();


            bool result =
                rule.CanTraverse(
                    elevation,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));


            Assert.IsTrue(result);
        }


        [Test]
        public void TwoLevelStep_IsBlocked()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                2);

            StepElevationMovementRule rule =
                new StepElevationMovementRule();


            bool result =
                rule.CanTraverse(
                    elevation,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));


            Assert.IsFalse(result);
        }


        [Test]
        public void CustomMaxStep_IsRespected()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                2);

            StepElevationMovementRule rule =
                new StepElevationMovementRule(
                    2);


            bool result =
                rule.CanTraverse(
                    elevation,
                    new TileCoordinate(0, 0),
                    new TileCoordinate(1, 0));


            Assert.IsTrue(result);
        }
    }
}