using NUnit.Framework;

using TileFramework.Core.Grid;
using TileFramework.Core.Math;
using TileFramework.Core.Pathfinding;

namespace TileFramework.Core.Tests.Pathfinding
{
    public sealed class ElevationMovementRuleTests
    {
        private sealed class TestNode :
            IGridNode
        {
            public TileCoordinate Coordinate { get; set; }

            public bool Walkable { get; set; } = true;

            public float Cost { get; set; } = 1f;
        }


        [Test]
        public void CanTraverse_SameHeight_DelegatesAndAllows()
        {
            ElevationMap elevation =
                new ElevationMap();

            IMovementRule<TestNode> rule =
                new ElevationMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    elevation,
                    new StepElevationMovementRule());

            TestNode from =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(0, 0)
                };

            TestNode to =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(1, 0)
                };


            Assert.IsTrue(
                rule.CanTraverse(
                    from,
                    to,
                    null));
        }


        [Test]
        public void CanTraverse_AllowedStep_Allows()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                1);

            IMovementRule<TestNode> rule =
                new ElevationMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    elevation,
                    new StepElevationMovementRule());

            TestNode from =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(0, 0)
                };

            TestNode to =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(1, 0)
                };


            Assert.IsTrue(
                rule.CanTraverse(
                    from,
                    to,
                    null));
        }


        [Test]
        public void CanTraverse_TooLargeStep_Blocks()
        {
            ElevationMap elevation =
                new ElevationMap();

            elevation.SetHeight(
                new TileCoordinate(1, 0),
                2);

            IMovementRule<TestNode> rule =
                new ElevationMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    elevation,
                    new StepElevationMovementRule());

            TestNode from =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(0, 0)
                };

            TestNode to =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(1, 0)
                };


            Assert.IsFalse(
                rule.CanTraverse(
                    from,
                    to,
                    null));
        }


        [Test]
        public void CanTraverse_UnwalkableTile_StillBlocks()
        {
            ElevationMap elevation =
                new ElevationMap();

            IMovementRule<TestNode> rule =
                new ElevationMovementRule<TestNode>(
                    new DefaultMovementRule<TestNode>(),
                    elevation,
                    new StepElevationMovementRule());

            TestNode from =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(0, 0)
                };

            TestNode to =
                new TestNode
                {
                    Coordinate =
                        new TileCoordinate(1, 0),
                    Walkable = false
                };


            Assert.IsFalse(
                rule.CanTraverse(
                    from,
                    to,
                    null));
        }
    }
}